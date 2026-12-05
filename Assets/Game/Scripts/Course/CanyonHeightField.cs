using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The canyon's terrain as a function of position: flat where the road is, terraced rock walls beside it, deep cuts at the
    /// chasms and rivers. Pure computation from a <see cref="CourseLayout"/>; the terrain builder samples it into a heightmap.
    /// </summary>
    public sealed class CanyonHeightField
    {
        /// <summary>How far beyond the road the terrain extends on every side (m).</summary>
        internal const float Margin = 100f;

        private const float TerraceStep = 4f;
        private const float TerraceSoftness = 0.1f;
        private const float WallRoughness = 0.6f;
        private const float WallNoiseScale = 0.04f;
        private const float DetailNoiseScale = 0.25f;
        private const float CutNoise = 1.5f;
        private const float EdgeBlend = 3f;
        private const float DarkDepth = 3f;
        private const float DarkNoise = 0.62f;
        private const float RoadEdgeSand = 1f;
        private const float CragDepth = 0.4f;
        private const float CragScale = 0.23f;
        private const float CragFadeIn = 1.5f;
        private const float TrackHalfWidth = 5f;
        private const float TrackFade = 3f;
        private const float TrackWander = 2f;
        private const float TrackNoiseScale = 0.09f;
        private const float BasinDark = 0.5f;
        private const float BasinNoiseScale = 0.03f;
        private const float OpenReliefFade = 8f;
        private const float RimEnd = 9f;
        private const float RimWander = 5f;
        private const float RimFall = 16f;
        private const float RimNoiseScale = 0.06f;
        private const float SlopeBelowRoad = 1f;
        private const float MouthNoiseScale = 0.045f;
        private const float MouthWander = 11f;

        /// <summary>Within this distance of the mouth the ground on both sides meets in a ridge (m).</summary>
        internal const float MouthBlend = 25f;

        /// <summary>Behind a ledge's face the terrain stays at road height this far, so the coarse grid does not poke through (m).</summary>
        internal const float LedgeFront = 1.5f;

        private readonly CourseLayout _layout;
        private readonly CanyonWall _wall;
        private readonly OpenEdge _open;
        private readonly int _seed;

        public CanyonHeightField(CourseLayout layout)
        {
            _layout = layout;
            _wall = new CanyonWall(layout);
            _open = new OpenEdge(layout.Seed, layout.BasinFloor);
            _seed = layout.Seed;

            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            MinHeight = float.MaxValue;
            MaxHeight = float.MinValue;
            var reach = 0f;
            var open = false;
            foreach (var sample in layout.Path)
            {
                reach = Mathf.Max(reach, sample.Reach);
                open |= sample.Left.Open > 0f || sample.Right.Open > 0f;
                min = Vector2.Min(min, new Vector2(sample.Position.x, sample.Position.z));
                max = Vector2.Max(max, new Vector2(sample.Position.x, sample.Position.z));
                MinHeight = Mathf.Min(MinHeight, sample.Position.y - sample.Carve);
                MaxHeight = Mathf.Max(MaxHeight, sample.Position.y);
            }
            foreach (var cut in layout.Cuts) MinHeight = Mathf.Min(MinHeight, cut.Center.y - cut.Depth - CutNoise);
            if (open) MinHeight = Mathf.Min(MinHeight, layout.BasinFloor);
            if (layout.Basin != null) MinHeight = Mathf.Min(MinHeight, layout.Basin.Floor - layout.Basin.Relief);
            if (layout.Strips.Count > 0) MaxHeight += layout.LedgeHeight;
            MaxHeight += layout.WallHeightMax + TerraceStep + WallRoughness;

            var pad = Vector2.one * (reach + Margin);
            Area = Rect.MinMaxRect(min.x - pad.x, min.y - pad.y, max.x + pad.x, max.y + pad.y);
        }

        /// <summary>The ground the terrain covers (x, z).</summary>
        public Rect Area { get; }

        /// <summary>Lowest height the terrain reaches.</summary>
        public float MinHeight { get; }

        /// <summary>Highest height the terrain can reach.</summary>
        public float MaxHeight { get; }

        public float Height(float x, float z) => Sample(x, z).Height;

        /// <summary>Distance from a point to the road's middle line, seen from above.</summary>
        public float DistanceToRoad(float x, float z) => Nearest(x, z).Distance;

        /// <summary>The ground as it is seen: on the road and on a ledge their own tops, not the terrain sunk under them.</summary>
        internal float SurfaceHeight(float x, float z)
        {
            var spot = Nearest(x, z);
            if (spot.Distance > spot.Reach) return Height(x, z);
            foreach (var cut in _layout.Cuts)
            {
                if (cut.Contains(x, z)) return Height(x, z);
            }
            return spot.Distance > spot.HalfWidth ? spot.Floor + _layout.LedgeHeight : spot.Floor;
        }

        /// <summary>The road's floor height at the nearest point of its middle line.</summary>
        internal float RoadFloor(float x, float z) => Nearest(x, z).Floor;

        /// <summary>The height the side beside a point starts from: the road's floor, or the top of the ledge there.</summary>
        internal float SideFloor(float x, float z) => SideFloor(Nearest(x, z));

        private float SideFloor(RoadSpot spot) => spot.Edge.Ledge > 0f ? spot.Floor + _layout.LedgeHeight : spot.Floor;

        public TerrainSample Sample(float x, float z)
        {
            var spot = Nearest(x, z);
            var open = spot.Edge.Open;

            float height;
            var recess = 0f;
            var intoBasin = false;
            if (spot.Distance <= spot.HalfWidth)
            {
                var fade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(spot.HalfWidth - EdgeBlend, spot.HalfWidth, spot.Distance));
                height = spot.Floor - spot.Carve * fade;
            }
            else if (spot.Distance <= spot.Reach)
            {
                // Under a ledge: its mesh is what is seen and driven.
                height = spot.Distance <= spot.HalfWidth + LedgeFront ? spot.Floor : SideFloor(spot) - StationBuilder.StationCarve;
            }
            else
            {
                var beyond = spot.Distance - spot.Reach;
                var foot = SideFloor(spot);
                var basin = _layout.Basin;
                var inside = basin != null && basin.Contains(x, z);
                // A basin is only ever dropped into: a side facing away from it is walled.
                if (basin != null && !inside) open = 0f;
                height = foot;
                if (open < 1f) height = Wall(x, z, beyond, foot, out recess);
                if (inside && open < 1f) height = Ridge(x, z, beyond, foot, height);
                if (open > 0f)
                {
                    var drop = _open.Height(x, z, beyond, foot);
                    if (inside) drop += Relief(x, z) * Mathf.Clamp01((beyond - OpenEdge.FullDrop) / OpenReliefFade);
                    height = Mathf.Lerp(height, drop, open);
                    recess *= 1f - open;
                }
                if (basin != null) height = Mouth(x, z, height);
                intoBasin = inside && height < foot - SlopeBelowRoad;
            }

            var inCut = false;
            foreach (var cut in _layout.Cuts)
            {
                if (!cut.Contains(x, z)) continue;
                var bottom = cut.Center.y - cut.Depth + CourseNoise.Value(x * 0.3f, z * 0.3f, _seed + 23) * CutNoise;
                if (bottom < height) height = bottom;
                inCut = true;
            }

            var overDrop = intoBasin || (open >= CourseLayout.OpenFromShare && spot.Distance > spot.Reach);
            var beside = spot.Distance - recess - spot.Edge.Ledge - spot.HalfWidth;
            var layers = Surface(x, z, beside, height - spot.Floor, inCut, overDrop, overDrop && height <= _layout.BasinFloor + BasinDark);
            var road = layers.x * Track(x, z, spot.Distance);
            return new TerrainSample(height, layers.x - road, layers.y, layers.z, layers.w, road);
        }

        /// <summary>Between a walled stretch of road and the basin the wall is only a ridge: it stops rising and falls to the floor.</summary>
        private float Ridge(float x, float z, float beyond, float foot, float wall)
        {
            var basin = _layout.Basin;
            var rough = (CourseNoise.Fbm(x * DetailNoiseScale, z * DetailNoiseScale, _seed + 131) - 0.5f) * 2f * WallRoughness;
            var top = Mathf.Min(wall, foot + basin.Rim + rough);
            var end = RimEnd + (CourseNoise.Fbm(x * RimNoiseScale, z * RimNoiseScale, _seed + 137) - 0.5f) * 2f * RimWander;
            var fall = Mathf.SmoothStep(0f, 1f, (beyond - end) / RimFall);
            return Mathf.Lerp(top, basin.Floor + Relief(x, z), fall);
        }

        /// <summary>How far the basin floor stands above or below its height here.</summary>
        private float Relief(float x, float z) =>
            (CourseNoise.Fbm(x * BasinNoiseScale, z * BasinNoiseScale, _seed + 139) - 0.5f) * 2f * _layout.Basin.Relief;

        /// <summary>Closes the basin between the road's two ends: the ground on both sides of the mouth meets in a ridge.</summary>
        private float Mouth(float x, float z, float height)
        {
            var distance = _layout.Basin.MouthDistance(x, z, out var floor);
            // The ridge wanders around the straight chord, so it does not stand there like a dam.
            distance = Mathf.Abs(distance + (CourseNoise.Fbm(x * MouthNoiseScale, z * MouthNoiseScale, _seed + 151) - 0.5f) * 2f * MouthWander);
            if (distance >= MouthBlend) return height;
            var rough = (CourseNoise.Fbm(x * DetailNoiseScale, z * DetailNoiseScale, _seed + 149) - 0.5f) * 2f * WallRoughness;
            var ridge = floor + _layout.Basin.Rim + rough;
            return Mathf.Lerp(ridge, height, Mathf.SmoothStep(0f, 1f, distance / MouthBlend));
        }

        private float Wall(float x, float z, float beyond, float foot, out float recess)
        {
            // The foot of the wall wanders in and out, so it is craggy instead of one smooth face.
            var crag = (CourseNoise.Value(x * CragScale, z * CragScale, _seed + 53) - 0.5f) * 2f * CragDepth * Mathf.Clamp01(beyond / CragFadeIn);
            var openness = _wall.Openness(x, z);
            recess = _wall.Recess(x, z, openness);
            var rise = _wall.Rise(x, z, beyond + crag - recess, openness);
            var cliff = Mathf.Lerp(_layout.WallHeightMin, _layout.WallHeightMax, CourseNoise.Fbm(x * WallNoiseScale, z * WallNoiseScale, _seed));
            var rough = (CourseNoise.Fbm(x * DetailNoiseScale, z * DetailNoiseScale, _seed + 11) - 0.5f) * 2f * WallRoughness;
            return foot + Terrace(rise * cliff) + rough * rise;
        }

        /// <summary>Layer weights (sand, light rock, mid rock, dark rock): sand on the road, rock in bands up the wall, dark in the cuts.</summary>
        private Vector4 Surface(float x, float z, float beside, float above, bool inCut, bool overDrop, bool onBasin)
        {
            var deep = onBasin || (inCut && above < -DarkDepth);
            var sand = deep ? 0f : 1f - Mathf.SmoothStep(0f, 1f, beside / RoadEdgeSand);
            var rock = 1f - sand;
            var dark = deep || CourseNoise.Fbm(x * 0.08f, z * 0.08f, _seed + 31) > DarkNoise ? 1f : 0f;
            // Down a drop the bands count from the road downwards, as they count upwards on a wall.
            var banded = overDrop ? Mathf.Abs(above) : Mathf.Max(0f, above);
            var lightBand = Mathf.FloorToInt(banded / TerraceStep) % 2 == 0;
            var plain = rock * (1f - dark);
            return new Vector4(sand, lightBand ? plain : 0f, lightBand ? 0f : plain, rock * dark);
        }

        /// <summary>How much of the sand here is the driven track: all of it down the middle, with a ragged edge.</summary>
        private float Track(float x, float z, float distance)
        {
            var wander = (CourseNoise.Fbm(x * TrackNoiseScale, z * TrackNoiseScale, _seed + 43) - 0.5f) * 2f * TrackWander;
            return 1f - Mathf.SmoothStep(0f, 1f, (distance + wander - TrackHalfWidth) / TrackFade);
        }

        private static float Terrace(float raw)
        {
            var step = Mathf.Floor(raw / TerraceStep);
            var frac = raw / TerraceStep - step;
            return (step + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f - TerraceSoftness, 1f, frac))) * TerraceStep;
        }

        /// <summary>The nearest point of the road's middle line, and what the road is like there on this point's side.</summary>
        internal RoadSpot Nearest(float x, float z)
        {
            var path = _layout.Path;
            var best = float.MaxValue;
            var nearest = 0;
            var share = 0f;
            var right = true;
            for (var i = 0; i < path.Count - 1; i++)
            {
                var a = path[i].Position;
                var b = path[i + 1].Position;
                var abx = b.x - a.x;
                var abz = b.z - a.z;
                var length = abx * abx + abz * abz;
                var t = length < 1e-6f ? 0f : Mathf.Clamp01(((x - a.x) * abx + (z - a.z) * abz) / length);
                var dx = x - (a.x + abx * t);
                var dz = z - (a.z + abz * t);
                var squared = dx * dx + dz * dz;
                if (squared >= best) continue;
                best = squared;
                nearest = i;
                share = t;
                right = dx * abz - dz * abx >= 0f;
            }

            var from = path[nearest];
            var to = path[nearest + 1];
            var near = right ? from.Right : from.Left;
            var far = right ? to.Right : to.Left;
            // A ledge is there along a whole piece of road or not at all.
            var ledge = near.Ledge > 0f && far.Ledge > 0f ? Mathf.Lerp(near.Ledge, far.Ledge, share) : 0f;
            return new RoadSpot(Mathf.Sqrt(best), Mathf.Lerp(from.Position.y, to.Position.y, share),
                Mathf.Lerp(from.Carve, to.Carve, share), Mathf.Lerp(from.HalfWidth, to.HalfWidth, share),
                new RoadEdge(ledge, Mathf.Lerp(near.Open, far.Open, share)));
        }
    }
}
