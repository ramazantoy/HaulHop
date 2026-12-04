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

        private readonly CourseLayout _layout;
        private readonly CanyonWall _wall;
        private readonly float _halfWidth;
        private readonly int _seed;

        public CanyonHeightField(CourseLayout layout)
        {
            _layout = layout;
            _wall = new CanyonWall(layout);
            _halfWidth = layout.RoadHalfWidth;
            _seed = layout.Seed;

            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            MinHeight = float.MaxValue;
            MaxHeight = float.MinValue;
            foreach (var sample in layout.Path)
            {
                min = Vector2.Min(min, new Vector2(sample.Position.x, sample.Position.z));
                max = Vector2.Max(max, new Vector2(sample.Position.x, sample.Position.z));
                MinHeight = Mathf.Min(MinHeight, sample.Position.y - sample.Carve);
                MaxHeight = Mathf.Max(MaxHeight, sample.Position.y);
            }
            foreach (var cut in layout.Cuts) MinHeight = Mathf.Min(MinHeight, cut.Center.y - cut.Depth - CutNoise);
            MaxHeight += layout.WallHeightMax + TerraceStep + WallRoughness;

            var pad = Vector2.one * (_halfWidth + Margin);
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
        public float DistanceToRoad(float x, float z)
        {
            Nearest(x, z, out var distance, out _, out _);
            return distance;
        }

        /// <summary>The ground as it is seen: on the road the floor itself, not the terrain sunk under a station's slabs.</summary>
        internal float SurfaceHeight(float x, float z)
        {
            Nearest(x, z, out var distance, out var floor, out _);
            if (distance > _halfWidth) return Height(x, z);
            foreach (var cut in _layout.Cuts)
            {
                if (cut.Contains(x, z)) return Height(x, z);
            }
            return floor;
        }

        /// <summary>The road's floor height at the nearest point of its middle line.</summary>
        internal float RoadFloor(float x, float z)
        {
            Nearest(x, z, out _, out var floor, out _);
            return floor;
        }

        public TerrainSample Sample(float x, float z)
        {
            Nearest(x, z, out var distance, out var floor, out var carve);

            float height;
            var recess = 0f;
            if (distance <= _halfWidth)
            {
                var fade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(_halfWidth - EdgeBlend, _halfWidth, distance));
                height = floor - carve * fade;
            }
            else
            {
                // The foot of the wall wanders in and out, so it is craggy instead of one smooth face.
                var beyond = distance - _halfWidth;
                var crag = (CourseNoise.Value(x * CragScale, z * CragScale, _seed + 53) - 0.5f) * 2f * CragDepth * Mathf.Clamp01(beyond / CragFadeIn);
                var openness = _wall.Openness(x, z);
                recess = _wall.Recess(x, z, openness);
                var rise = _wall.Rise(x, z, beyond + crag - recess, openness);
                var cliff = Mathf.Lerp(_layout.WallHeightMin, _layout.WallHeightMax, CourseNoise.Fbm(x * WallNoiseScale, z * WallNoiseScale, _seed));
                var rough = (CourseNoise.Fbm(x * DetailNoiseScale, z * DetailNoiseScale, _seed + 11) - 0.5f) * 2f * WallRoughness;
                height = floor + Terrace(rise * cliff) + rough * rise;
            }

            var inCut = false;
            foreach (var cut in _layout.Cuts)
            {
                if (!cut.Contains(x, z)) continue;
                var bottom = cut.Center.y - cut.Depth + CourseNoise.Value(x * 0.3f, z * 0.3f, _seed + 23) * CutNoise;
                if (bottom < height) height = bottom;
                inCut = true;
            }

            var layers = Surface(x, z, distance - recess, height - floor, inCut);
            var road = layers.x * Track(x, z, distance);
            return new TerrainSample(height, layers.x - road, layers.y, layers.z, layers.w, road);
        }

        /// <summary>Layer weights (sand, light rock, mid rock, dark rock): sand on the road, rock in bands up the wall, dark in the cuts.</summary>
        private Vector4 Surface(float x, float z, float distance, float above, bool inCut)
        {
            var deep = inCut && above < -DarkDepth;
            var sand = deep ? 0f : 1f - Mathf.SmoothStep(0f, 1f, (distance - _halfWidth) / RoadEdgeSand);
            var rock = 1f - sand;
            var dark = deep || CourseNoise.Fbm(x * 0.08f, z * 0.08f, _seed + 31) > DarkNoise ? 1f : 0f;
            var lightBand = Mathf.FloorToInt(Mathf.Max(0f, above) / TerraceStep) % 2 == 0;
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

        /// <summary>Distance to the road's middle line, and the floor height and terrain carve at the nearest point of it.</summary>
        private void Nearest(float x, float z, out float distance, out float floor, out float carve)
        {
            var path = _layout.Path;
            var best = float.MaxValue;
            floor = 0f;
            carve = 0f;
            for (var i = 0; i < path.Count - 1; i++)
            {
                var a = path[i];
                var b = path[i + 1];
                var abx = b.Position.x - a.Position.x;
                var abz = b.Position.z - a.Position.z;
                var length = abx * abx + abz * abz;
                var t = length < 1e-6f ? 0f : Mathf.Clamp01(((x - a.Position.x) * abx + (z - a.Position.z) * abz) / length);
                var dx = x - (a.Position.x + abx * t);
                var dz = z - (a.Position.z + abz * t);
                var squared = dx * dx + dz * dz;
                if (squared >= best) continue;
                best = squared;
                floor = Mathf.Lerp(a.Position.y, b.Position.y, t);
                carve = Mathf.Lerp(a.Carve, b.Carve, t);
            }
            distance = Mathf.Sqrt(best);
        }
    }
}
