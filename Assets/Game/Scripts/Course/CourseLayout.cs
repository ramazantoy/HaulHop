using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// What a <see cref="CourseSpec"/> turns into: every box of geometry, marker, cut and sample of the road, in world space.
    /// Pure computation: the same spec always gives the same layout, which is what the builder and the stale check rely on.
    /// </summary>
    public sealed class CourseLayout
    {
        /// <summary>Distance between two samples of the road's middle line (m).</summary>
        internal const float PathStep = 4f;

        private const int BoundSpan = 4;
        private const float BoundOffset = 1.5f;
        private const float BoundThickness = 1f;
        private const float BoundHeight = 40f;
        private const float BoundLift = 10f;
        private const float MinBoundLength = 0.5f;
        private const float WaterThickness = 0.1f;

        /// <summary>A side this open (of 1) has no invisible wall: there the drop is the way down.</summary>
        internal const float OpenFromShare = 0.5f;

        private readonly List<CoursePiece> _pieces = new List<CoursePiece>();
        private readonly List<CourseMarkerData> _markers = new List<CourseMarkerData>();
        private readonly List<CourseCut> _cuts = new List<CourseCut>();
        private readonly List<PathSample> _path = new List<PathSample>();
        private readonly List<StationFrame> _stations = new List<StationFrame>();

        private readonly List<CourseRise> _rises = new List<CourseRise>();
        private readonly CourseStrips _strips;

        private CourseLayout(CourseSpec spec)
        {
            _strips = new CourseStrips(spec.LedgeHeight);
            LedgeHeight = spec.LedgeHeight;
            BasinFloor = spec.BasinFloor;
            WallHeightMin = spec.WallHeightMin;
            WallHeightMax = spec.WallHeightMax;
            Seed = spec.Seed;
        }

        public IReadOnlyList<CoursePiece> Pieces => _pieces;
        public IReadOnlyList<CourseMarkerData> Markers => _markers;
        public IReadOnlyList<CourseCut> Cuts => _cuts;
        public IReadOnlyList<PathSample> Path => _path;
        public IReadOnlyList<StationFrame> Stations => _stations;
        public IReadOnlyList<CourseRise> Rises => _rises;
        public IReadOnlyList<CourseStrip> Strips => _strips.Strips;
        public float LedgeHeight { get; }
        public float BasinFloor { get; }
        public float WallHeightMin { get; }
        public float WallHeightMax { get; }
        public int Seed { get; }

        /// <summary>The basin the course curls around, or null if it has none.</summary>
        public CourseBasin Basin { get; private set; }

        /// <summary>Changes whenever anything the builder would build changes.</summary>
        public int Hash { get; private set; }

        public static CourseLayout Compute(CourseSpec spec)
        {
            var layout = new CourseLayout(spec);
            var position = Vector3.zero;
            var yaw = 0f;
            for (var i = 0; i < spec.Stations.Count; i++)
            {
                var settings = spec.Stations[i];
                var profile = settings.Profile;
                if (i > 0) layout.AddConnector(spec, i, ref position, ref yaw);

                var builder = new StationBuilder(i, position, yaw, profile.HalfWidth, profile.Edge(RoadSide.Left), profile.Edge(RoadSide.Right),
                    spec.Solved);
                StationShapes.Build(settings, builder);
                var first = layout._path.Count;
                builder.AddPath(layout._path, settings.Length, PathStep);
                // Where a connector's ledge ends against this station, the ledge reaches its first or last sample.
                if (i > 0) layout.CarryLedge(first, settings.Connector.Profile);
                if (i + 1 < spec.Stations.Count) layout.CarryLedge(layout._path.Count - 1, spec.Stations[i + 1].Connector.Profile);
                for (var k = first; k < layout._path.Count; k++) layout._strips.Add(layout._path[k]);

                layout._stations.Add(new StationFrame(i, settings.Kind, settings.NameKey, position, yaw, settings.Length));
                layout._pieces.AddRange(builder.Pieces);
                layout._markers.AddRange(builder.Markers);
                layout._cuts.AddRange(builder.Cuts);
                layout._rises.AddRange(builder.Rises);
                (position, yaw) = builder.FrameAt(settings.Length);
            }
            if (spec.HasBasin) layout.AddBasin(spec);
            layout.AddBounds();
            layout.Hash = layout.ComputeHash();
            return layout;
        }

        /// <summary>The basin inside the road, and its water: one sheet that shows wherever the ground lies below it.</summary>
        private void AddBasin(CourseSpec spec)
        {
            Basin = new CourseBasin(_path, spec.BasinFloor, spec.BasinWater, spec.BasinRelief, spec.BasinRim);
            var area = Basin.Bounds;
            var center = new Vector3(area.center.x, Basin.Water - WaterThickness * 0.5f, area.center.y);
            var size = new Vector3(area.width, WaterThickness, area.height);
            _pieces.Add(new CoursePiece(PieceKind.Water, CourseSurface.Water, center, size, Quaternion.identity, -1));
        }

        /// <summary>The road from the station before <paramref name="next"/> up to it; its ends are the stations' own samples.</summary>
        private void AddConnector(CourseSpec spec, int next, ref Vector3 position, ref float yaw)
        {
            var connector = spec.Stations[next].Connector;
            var from = spec.Stations[next - 1].Profile;
            var own = connector.Profile;
            var to = spec.Stations[next].Profile;
            var count = Mathf.Max(1, Mathf.CeilToInt(connector.Length / PathStep));
            var step = connector.Length / count;
            var blend = Mathf.Max(0.01f, Mathf.Min(spec.WidthBlend, connector.Length * 0.5f));
            var startYaw = yaw;
            var startY = position.y;
            for (var k = 1; k <= count; k++)
            {
                var t = Mathf.SmoothStep(0f, 1f, (float)k / count);
                var heading = startYaw + connector.TurnDegrees * t;
                position += Quaternion.Euler(0f, heading, 0f) * Vector3.forward * step;
                position.y = startY + connector.Climb * t;
                if (k == count) continue;

                var along = k * step;
                var entering = Mathf.SmoothStep(0f, 1f, along / blend);
                var leaving = Mathf.SmoothStep(0f, 1f, (along - (connector.Length - blend)) / blend);
                var halfWidth = Mathf.Lerp(Mathf.Lerp(from.HalfWidth, own.HalfWidth, entering), to.HalfWidth, leaving);
                var sample = new PathSample(position, heading, -1, 0f, halfWidth,
                    Blend(from, own, to, RoadSide.Left, entering, leaving), Blend(from, own, to, RoadSide.Right, entering, leaving));
                _path.Add(sample);
                _strips.Add(sample);
            }
            yaw = startYaw + connector.TurnDegrees;
        }

        /// <summary>An open edge comes gradually; a ledge does not, it runs the whole length of its own stretch.</summary>
        private static RoadEdge Blend(RoadProfile from, RoadProfile own, RoadProfile to, RoadSide side, float entering, float leaving)
        {
            var edge = own.Edge(side);
            var open = Mathf.Lerp(Mathf.Lerp(from.Edge(side).Open, edge.Open, entering), to.Edge(side).Open, leaving);
            return new RoadEdge(edge.Ledge, open);
        }

        private void CarryLedge(int index, RoadProfile neighbour)
        {
            var sample = _path[index];
            _path[index] = sample.With(Carried(sample.Left, neighbour.Edge(RoadSide.Left)), Carried(sample.Right, neighbour.Edge(RoadSide.Right)));
        }

        private static RoadEdge Carried(RoadEdge own, RoadEdge neighbour) => new RoadEdge(Mathf.Max(own.Ledge, neighbour.Ledge), own.Open);

        /// <summary>Invisible walls along the road's closed sides, a few samples long each; beyond the ledge where there is one.</summary>
        private void AddBounds()
        {
            for (var i = 0; i < _path.Count - 1; i += BoundSpan)
            {
                var last = Mathf.Min(i + BoundSpan, _path.Count - 1);
                var from = _path[i].Position;
                var to = _path[last].Position;
                var along = new Vector3(to.x - from.x, 0f, to.z - from.z);
                if (along.magnitude < MinBoundLength) continue;

                var rotation = Quaternion.LookRotation(along.normalized);
                var middle = (from + to) * 0.5f + Vector3.up * BoundLift;
                var size = new Vector3(BoundThickness, BoundHeight, along.magnitude + BoundThickness);
                AddBound(RoadSide.Left, i, last, middle, size, rotation);
                AddBound(RoadSide.Right, i, last, middle, size, rotation);
            }
        }

        private void AddBound(RoadSide side, int first, int last, Vector3 middle, Vector3 size, Quaternion rotation)
        {
            if ((EdgeOf(_path[first], side).Open + EdgeOf(_path[last], side).Open) * 0.5f >= OpenFromShare) return;
            var reach = 0f;
            for (var i = first; i <= last; i++) reach = Mathf.Max(reach, _path[i].HalfWidth + EdgeOf(_path[i], side).Ledge);

            var sign = side == RoadSide.Left ? -1f : 1f;
            var center = middle + rotation * Vector3.right * (sign * (reach + BoundOffset));
            _pieces.Add(new CoursePiece(PieceKind.Bound, CourseSurface.RockDark, center, size, rotation, -1));
        }

        private static RoadEdge EdgeOf(PathSample sample, RoadSide side) => side == RoadSide.Left ? sample.Left : sample.Right;

        private int ComputeHash()
        {
            unchecked
            {
                var h = (int)2166136261;
                h = Mix(h, LedgeHeight);
                h = Mix(h, BasinFloor);
                h = Mix(h, WallHeightMin);
                h = Mix(h, WallHeightMax);
                h = (h ^ Seed) * 16777619;
                if (Basin != null) h = Mix(Mix(Mix(h, Basin.Water), Basin.Relief), Basin.Rim);
                foreach (var piece in _pieces)
                {
                    h = (h ^ (int)piece.Kind) * 16777619;
                    h = (h ^ (int)piece.Surface) * 16777619;
                    h = Mix(h, piece.Center);
                    h = Mix(h, piece.Size);
                    h = Mix(h, piece.Rotation.eulerAngles);
                }
                foreach (var marker in _markers)
                {
                    h = (h ^ (int)marker.Kind) * 16777619;
                    h = Mix(h, marker.Position);
                    h = Mix(h, marker.Radius);
                    h = Mix(h, marker.Size);
                }
                foreach (var cut in _cuts)
                {
                    h = Mix(h, cut.Center);
                    h = Mix(h, cut.HalfWidth);
                    h = Mix(h, cut.HalfLength);
                    h = Mix(h, cut.Depth);
                    h = Mix(h, cut.WaterDepth);
                }
                foreach (var sample in _path)
                {
                    h = Mix(h, sample.Position);
                    h = Mix(h, sample.Carve);
                    h = Mix(h, sample.HalfWidth);
                    h = Mix(Mix(h, sample.Left.Ledge), sample.Left.Open);
                    h = Mix(Mix(h, sample.Right.Ledge), sample.Right.Open);
                }
                foreach (var strip in Strips)
                {
                    h = (h ^ (int)strip.Side) * 16777619;
                    foreach (var point in strip.Points)
                    {
                        h = Mix(h, point.Road);
                        h = Mix(Mix(Mix(h, point.Inner), point.Outer), point.Top);
                    }
                }
                foreach (var rise in _rises)
                {
                    h = Mix(Mix(h, rise.Position), rise.Delta);
                    h = (h ^ (int)rise.Climbers) * 16777619;
                }
                return h;
            }
        }

        private static int Mix(int hash, float value) => unchecked((hash ^ Mathf.RoundToInt(value * 100f)) * 16777619);

        private static int Mix(int hash, Vector3 value) => Mix(Mix(Mix(hash, value.x), value.y), value.z);
    }
}
