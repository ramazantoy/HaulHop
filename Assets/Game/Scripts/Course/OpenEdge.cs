using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The shape of a side without a wall going outwards from the road: a short lip at road height, then a craggy cliff in
    /// two tiers down to the basin.
    /// </summary>
    internal sealed class OpenEdge
    {
        /// <summary>How far past the road's edge the ground stays level (m).</summary>
        internal const float LipWidth = 1f;

        private const float UpperShare = 0.55f;
        private const float UpperRun = 2.5f;
        private const float LowerRun = 3f;
        private const float MaxShelf = 3f;
        private const float Crag = 0.8f;
        private const float CragFadeIn = 1.5f;
        private const float CragScale = 0.23f;
        private const float ShelfScale = 0.055f;

        /// <summary>This far beyond the road's edge the basin is reached wherever one looks (m).</summary>
        internal const float FullDrop = LipWidth + Crag + UpperRun + MaxShelf + LowerRun;

        private readonly int _seed;
        private readonly float _basin;

        internal OpenEdge(int seed, float basinFloor)
        {
            _seed = seed;
            _basin = basinFloor;
        }

        /// <summary>The ground this far beyond the road's edge, where the road beside it is at <paramref name="floor"/>.</summary>
        internal float Height(float x, float z, float beyond, float floor)
        {
            var past = beyond - LipWidth;
            if (past <= 0f) return floor;
            var crag = (CourseNoise.Value(x * CragScale, z * CragScale, _seed + 113) - 0.5f) * 2f * Crag * Mathf.Clamp01(past / CragFadeIn);
            var run = past + crag;
            var shelf = MaxShelf * Mathf.InverseLerp(0.3f, 0.7f, CourseNoise.Fbm(x * ShelfScale, z * ShelfScale, _seed + 127));
            var drop = UpperShare * Mathf.SmoothStep(0f, 1f, run / UpperRun)
                     + (1f - UpperShare) * Mathf.SmoothStep(0f, 1f, (run - UpperRun - shelf) / LowerRun);
            return Mathf.Lerp(floor, Mathf.Min(floor, _basin), drop);
        }
    }
}
