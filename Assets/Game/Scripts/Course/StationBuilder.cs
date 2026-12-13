using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// What a station shape draws on. Shapes think in the station's own frame (x right, z forward from the entry, y up from the
    /// floor at the entry); the builder turns that into world pieces, markers, cuts and road samples.
    /// </summary>
    internal sealed class StationBuilder
    {
        /// <summary>Thickness of a floor slab (m).</summary>
        internal const float FloorThickness = 1f;

        /// <summary>How far past the road the terrain is cut at a chasm, so the cut's ends lie inside the canyon wall (m).</summary>
        internal const float CutMargin = 4f;

        /// <summary>How far under the floor the terrain sits in a station (m): the slab is the road there.</summary>
        internal const float StationCarve = 0.6f;

        /// <summary>How far under the floor the terrain sits where a station meets the road: a deeper carve would leave a step there.</summary>
        internal const float SeamCarve = 0.015f;

        /// <summary>
        /// How far into a station the terrain keeps to the seam's depth (m). The heightmap is coarse: a carve starting at the seam
        /// reaches back past it and opens a groove that shows the slab's side as a line across the road.
        /// </summary>
        private const float SeamHold = 2.5f;

        /// <summary>How far into a step's upper floor the terrain stays as deep as the lower one, or its teeth show out of the face.</summary>
        private const float RiseHold = 2f;

        /// <summary>A ledge reaches this far past the road into the canyon wall, which only starts to rise there (m).</summary>
        private const float WallBite = 2.5f;

        private const float LipFill = 0.3f;
        private const float ClimbFill = 1f;
        private const float EndWallThickness = 2f;

        private readonly int _station;
        private readonly Vector3 _origin;
        private readonly float _yaw;
        private readonly Quaternion _rotation;
        private readonly float _halfWidth;
        private readonly RoadEdge _left;
        private readonly RoadEdge _right;
        private readonly List<CoursePiece> _pieces = new List<CoursePiece>();
        private readonly List<CourseMarkerData> _markers = new List<CourseMarkerData>();
        private readonly List<CourseCut> _cuts = new List<CourseCut>();
        private readonly List<Vector2> _rises = new List<Vector2>();
        private readonly List<Vector3> _ramps = new List<Vector3>();
        private readonly List<CourseRise> _declared = new List<CourseRise>();

        internal StationBuilder(int station, Vector3 origin, float yaw, float roadHalfWidth, RoadEdge left = default, RoadEdge right = default,
            bool solved = true)
        {
            Solved = solved;
            _left = left;
            _right = right;
            _station = station;
            _origin = origin;
            _yaw = yaw;
            _rotation = Quaternion.Euler(0f, yaw, 0f);
            _halfWidth = roadHalfWidth;
        }

        internal float HalfWidth => _halfWidth;

        /// <summary>
        /// The shape draws its puzzle as solved: doors gone, ramps where mechanisms will be. Otherwise as the players find it.
        /// Only geometry differs; the road is the same either way.
        /// </summary>
        internal bool Solved { get; }

        internal IReadOnlyList<CoursePiece> Pieces => _pieces;
        internal IReadOnlyList<CourseMarkerData> Markers => _markers;
        internal IReadOnlyList<CourseCut> Cuts => _cuts;
        internal IReadOnlyList<CourseRise> Rises => _declared;

        internal Vector3 ToWorld(Vector3 local) => _origin + _rotation * local;

        /// <summary>The floor's height at this point along the station (relative to the entry).</summary>
        internal float ElevationAt(float z)
        {
            var y = 0f;
            foreach (var rise in _rises)
            {
                if (z >= rise.x) y += rise.y;
            }
            foreach (var ramp in _ramps) y += ramp.z * Mathf.Clamp01((z - ramp.x) / (ramp.y - ramp.x));
            return y;
        }

        /// <summary>The floor steps by this much from this point on; say who is meant to drive up it.</summary>
        internal void Rise(float z, float delta, Climbers climbers = Climbers.None)
        {
            _rises.Add(new Vector2(z, delta));
            _declared.Add(new CourseRise(_station, ToWorld(new Vector3(0f, ElevationAt(z), z)), delta, climbers));
        }

        /// <summary>
        /// The floor climbs by this much, evenly, from z0 to z1. It is road like any other and held to the grade limit; the shape
        /// draws the slab.
        /// </summary>
        internal void Ramp(float z0, float z1, float delta) => _ramps.Add(new Vector3(z0, z1, delta));

        /// <summary>A box in station space. A pitch tilts it around its own x axis (positive tips the far end down).</summary>
        internal void Box(PieceKind kind, CourseSurface surface, Vector3 center, Vector3 size, float pitch = 0f) =>
            _pieces.Add(new CoursePiece(kind, surface, ToWorld(center), size, _rotation * Quaternion.Euler(pitch, 0f, 0f), _station));

        /// <summary>A box between two corners in station space.</summary>
        internal void Block(PieceKind kind, CourseSurface surface, Vector3 min, Vector3 max) =>
            Box(kind, surface, (min + max) * 0.5f, max - min);

        /// <summary>A floor slab over the whole road width at the floor's height of the middle of the span.</summary>
        internal void Floor(float z0, float z1) => Floor(z0, z1, -_halfWidth, _halfWidth, ElevationAt((z0 + z1) * 0.5f));

        /// <summary>A floor slab whose top is at y.</summary>
        internal void Floor(float z0, float z1, float xMin, float xMax, float y) =>
            Block(PieceKind.Ground, CourseSurface.Sand, new Vector3(xMin, y - FloorThickness, z0), new Vector3(xMax, y, z1));

        /// <summary>A solid rock block under a raised floor or ledge.</summary>
        internal void Fill(float z0, float z1, float xMin, float xMax, float yBottom, float yTop) =>
            Block(PieceKind.Block, CourseSurface.RockMid, new Vector3(xMin, yBottom, z0), new Vector3(xMax, yTop, z1));

        /// <summary>
        /// From z to the end the whole road is this much higher, with rock under it: a face neither vehicle drives up. The floor
        /// before it is the caller's.
        /// </summary>
        internal void Cliff(float z, float end, float height)
        {
            Rise(z, height);
            Floor(z, end);
            Fill(z, end, -_halfWidth, _halfWidth, -FloorThickness, height - FloorThickness);
        }

        /// <summary>The outer edge of a ledge along the left of the road: past the road, inside the canyon wall.</summary>
        internal float LedgeOuter => -_halfWidth - WallBite;

        /// <summary>A solid ledge along the left of the road, up to x = <paramref name="inner"/>.</summary>
        internal void Ledge(float z0, float z1, float inner, float height)
        {
            Floor(z0, z1, LedgeOuter, inner, height);
            Fill(z0, z1, LedgeOuter, inner, -FloorThickness, height - FloorThickness);
        }

        /// <summary>The part of a ledge that climbs from one height to another, as a slope with rock under it.</summary>
        internal void LedgeClimb(float z0, float z1, float inner, float from, float to)
        {
            Fill(z0, z1, LedgeOuter, inner, -FloorThickness, from - FloorThickness);
            Slope(z0, from, z1, to, LedgeOuter, inner, to - from + ClimbFill, CourseSurface.Sand);
        }

        /// <summary>A wooden launch lip on top of the floor at y: it rises towards z = <paramref name="end"/> and stops there.</summary>
        internal void Lip(float end, float length, float degrees, float xMin, float xMax, float y)
        {
            var height = length * Mathf.Tan(degrees * Mathf.Deg2Rad);
            Slope(end - length, y, end, y + height, xMin, xMax, height + LipFill, CourseSurface.Wood);
        }

        /// <summary>The wall that closes the road at the end of the course.</summary>
        internal void EndWall(float z, float height) =>
            Block(PieceKind.Wall, CourseSurface.RockMid, new Vector3(-_halfWidth, 0f, z),
                new Vector3(_halfWidth, ElevationAt(z) + height, z + EndWallThickness));

        /// <summary>A slab whose top runs from (z0, y0) to (z1, y1).</summary>
        internal void Slope(float z0, float y0, float z1, float y1, float xMin, float xMax, float thickness, CourseSurface surface)
        {
            var run = z1 - z0;
            var rise = y1 - y0;
            var length = Mathf.Sqrt(run * run + rise * rise);
            var pitch = -Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            var normal = Quaternion.Euler(pitch, 0f, 0f) * Vector3.up;
            var middle = new Vector3((xMin + xMax) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f);
            Box(PieceKind.Slope, surface, middle - normal * (thickness * 0.5f), new Vector3(xMax - xMin, thickness, length), pitch);
        }

        /// <summary>A wall across the whole road with openings in it. Above an opening a lintel closes the wall again.</summary>
        internal void Wall(float z, float thickness, float height, IReadOnlyList<WallOpening> openings, CourseSurface surface) =>
            Wall(z, thickness, height, -_halfWidth, _halfWidth, openings, surface);

        /// <summary>A wall from xMin to xMax with openings in it.</summary>
        internal void Wall(float z, float thickness, float height, float xMin, float xMax, IReadOnlyList<WallOpening> openings,
            CourseSurface surface)
        {
            var sorted = new List<WallOpening>(openings);
            sorted.Sort((a, b) => a.Left.CompareTo(b.Left));
            var floor = ElevationAt(z);
            var edge = xMin;
            foreach (var opening in sorted)
            {
                AddSolid(edge, opening.Left, floor, floor + height, z, thickness, surface);
                AddSolid(opening.Left, opening.Right, floor + opening.Height, floor + height, z, thickness, surface);
                edge = opening.Right;
            }
            AddSolid(edge, xMax, floor, floor + height, z, thickness, surface);
        }

        /// <summary>The leaf that shuts an opening of a wall.</summary>
        internal void Door(float z, float thickness, WallOpening opening)
        {
            var floor = ElevationAt(z);
            AddSolid(opening.Left, opening.Right, floor, floor + opening.Height, z, thickness, CourseSurface.Wood);
        }

        private void AddSolid(float x0, float x1, float y0, float y1, float z, float thickness, CourseSurface surface)
        {
            if (x1 - x0 < 0.01f || y1 - y0 < 0.01f) return;
            Block(PieceKind.Wall, surface, new Vector3(x0, y0, z), new Vector3(x1, y1, z + thickness));
        }

        /// <summary>A marker on the floor at (x, z), or at a given height; a mechanism's markers share a link.</summary>
        internal void Marker(MarkerKind kind, float x, float z, float radius = 0f, Vector3 size = default, float? y = null,
            int link = CourseMarkerData.NoLink)
        {
            var height = y ?? ElevationAt(z);
            _markers.Add(new CourseMarkerData(kind, ToWorld(new Vector3(x, height, z)), _yaw, radius, size, _station, link));
        }

        /// <summary>The two checkpoint spawn points of the station, a little behind the entry's far end.</summary>
        internal void Checkpoints(float z = 5f)
        {
            Marker(MarkerKind.CheckpointTruck, -4f, z, 3f);
            Marker(MarkerKind.CheckpointBuggy, 4f, z, 2f);
        }

        /// <summary>Cuts the terrain away across the road from z0 to z1 (a ravine). The caller leaves the floor out of this span.</summary>
        internal void Cut(float z0, float z1, float depth)
        {
            var floor = ElevationAt(z0);
            var middle = (z0 + z1) * 0.5f;
            _cuts.Add(new CourseCut(ToWorld(new Vector3(0f, floor, middle)), _yaw, _halfWidth + CutMargin, (z1 - z0) * 0.5f, depth, _station));
        }

        /// <summary>Adds the station's samples of the road's middle line, one every <paramref name="step"/> metres and one at the end.</summary>
        internal void AddPath(List<PathSample> path, float length, float step)
        {
            var count = Mathf.CeilToInt(length / step);
            var stops = new List<float> { SeamHold, length - SeamHold };
            for (var i = 0; i <= count; i++) stops.Add(Mathf.Min(i * step, length));
            foreach (var rise in _rises) stops.Add(Mathf.Clamp(rise.x + Mathf.Sign(rise.y) * RiseHold, 0f, length));
            stops.Sort();
            for (var i = stops.Count - 1; i > 0; i--)
            {
                if (stops[i] - stops[i - 1] < 0.05f) stops.RemoveAt(i);
            }
            for (var i = 0; i < stops.Count; i++)
            {
                var z = stops[i];
                var sample = Sample(z, step);
                if (z <= SeamHold || z >= length - SeamHold) sample = sample.With(SeamCarve + CarveNearRise(z, step));
                path.Add(sample);
                if (i < stops.Count - 1) AddRiseSamples(path, z, stops[i + 1], step);
            }
        }

        private PathSample Sample(float z, float step) =>
            new PathSample(ToWorld(new Vector3(0f, ElevationAt(z), z)), _yaw, _station, StationCarve + CarveNearRise(z, step),
                _halfWidth, _left, _right);

        /// <summary>
        /// Both sides of a step need the terrain deeper, or the coarse terrain grid pokes through the lower floor and out of the
        /// step's face: the lower side by the step's height under its own carve, the upper side down to the lower floor.
        /// </summary>
        private float CarveNearRise(float z, float step)
        {
            var extra = 0f;
            foreach (var rise in _rises)
            {
                var upward = (z - rise.x) * Mathf.Sign(rise.y);
                var below = rise.y > 0f ? z >= rise.x - step && z < rise.x : z >= rise.x && z < rise.x + step;
                var above = rise.y > 0f ? z >= rise.x && upward <= RiseHold : z < rise.x && upward <= RiseHold;
                if (below || above) extra = Mathf.Max(extra, Mathf.Abs(rise.y));
            }
            return extra;
        }

        /// <summary>Puts a sharp step into the path where a rise falls between two samples: one sample just before it, one on it.</summary>
        private void AddRiseSamples(List<PathSample> path, float from, float to, float step)
        {
            foreach (var rise in _rises)
            {
                if (rise.x <= from || rise.x > to) continue;
                path.Add(Sample(rise.x - 0.01f, step));
                path.Add(Sample(rise.x, step));
            }
        }

        /// <summary>The world frame at a point along the station: where the next connector starts.</summary>
        internal (Vector3 position, float yaw) FrameAt(float z) => (ToWorld(new Vector3(0f, ElevationAt(z), z)), _yaw);
    }
}
