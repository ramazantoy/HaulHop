using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Strews decoration along both sides of the road. Pure computation: the same layout, rules and seed give the same places.
    /// Nothing reaches further into the road than its rule allows, also where the road bends back, and nothing hangs in a cut.
    /// </summary>
    public static class CourseScatter
    {
        private const float SpacingJitter = 0.5f;
        private const float MaxTilt = 12f;
        private const float MinSpacing = 0.5f;

        /// <summary>How far from its middle, as a share of its radius, the ground under a decoration is felt out.</summary>
        internal const float FootprintShare = 0.7f;

        public static List<DecorPlacement> Compute(CourseLayout layout, CanyonHeightField field, IReadOnlyList<DecorRule> rules, int seed)
        {
            var placements = new List<DecorPlacement>();
            for (var i = 0; i < rules.Count; i++)
            {
                var random = new System.Random(seed * 397 + i);
                Strew(layout, field, rules[i], i, -1f, random, placements);
                Strew(layout, field, rules[i], i, 1f, random, placements);
            }
            return placements;
        }

        private static void Strew(CourseLayout layout, CanyonHeightField field, DecorRule rule, int index, float side,
            System.Random random, List<DecorPlacement> into)
        {
            var spacing = Mathf.Max(MinSpacing, rule.Spacing);
            var path = layout.Path;
            var next = spacing * Next(random);
            var travelled = 0f;
            for (var i = 0; i < path.Count - 1; i++)
            {
                var from = path[i].Position;
                var along = path[i + 1].Position - from;
                var length = new Vector2(along.x, along.z).magnitude;
                while (next < travelled + length)
                {
                    var t = (next - travelled) / length;
                    var right = Quaternion.Euler(0f, path[i].Yaw, 0f) * Vector3.right;
                    var offset = layout.RoadHalfWidth + Mathf.Lerp(rule.OffsetMin, rule.OffsetMax, Next(random));
                    var small = Next(random);
                    var size = Mathf.Lerp(rule.SizeMin, rule.SizeMax, small * small);
                    var point = from + along * t + right * (side * offset);
                    var rotation = Quaternion.Euler((Next(random) - 0.5f) * 2f * MaxTilt, Next(random) * 360f, (Next(random) - 0.5f) * 2f * MaxTilt);
                    var variant = random.Next(1024);
                    next += spacing * (1f + (Next(random) - 0.5f) * 2f * SpacingJitter);

                    if (!Fits(layout, field, rule, point.x, point.z, size)) continue;
                    var position = new Vector3(point.x, Ground(field, point.x, point.z, size) - rule.Sink * size, point.z);
                    into.Add(new DecorPlacement(index, variant, position, rotation, size));
                }
                travelled += length;
            }
        }

        private static bool Fits(CourseLayout layout, CanyonHeightField field, DecorRule rule, float x, float z, float size)
        {
            var radius = size * 0.5f;
            if (field.DistanceToRoad(x, z) - radius < layout.RoadHalfWidth - rule.Intrusion) return false;
            foreach (var cut in layout.Cuts)
            {
                var local = cut.ToLocal(x, z);
                if (Mathf.Abs(local.x) <= cut.HalfWidth + radius && Mathf.Abs(local.y) <= cut.HalfLength + radius) return false;
            }
            return true;
        }

        /// <summary>The lowest ground under it: on a slope it digs into the high side instead of hanging over the low one.</summary>
        private static float Ground(CanyonHeightField field, float x, float z, float size)
        {
            var reach = size * 0.5f * FootprintShare;
            var low = field.Height(x, z);
            low = Mathf.Min(low, field.Height(x - reach, z));
            low = Mathf.Min(low, field.Height(x + reach, z));
            low = Mathf.Min(low, field.Height(x, z - reach));
            return Mathf.Min(low, field.Height(x, z + reach));
        }

        private static float Next(System.Random random) => (float)random.NextDouble();
    }
}
