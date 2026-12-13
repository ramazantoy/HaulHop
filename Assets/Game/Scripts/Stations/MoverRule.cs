using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>One step of a part that opens and closes, from 0 (shut) to 1 (open).</summary>
    public static class MoverRule
    {
        /// <summary>
        /// Moves toward open or shut at the speed that takes <paramref name="travelSeconds"/> from end to end. Something in the way
        /// stops it shutting, where it is; it never stops it opening.
        /// </summary>
        public static float Step(float open, bool wanted, bool blocked, float deltaTime, float travelSeconds)
        {
            if (!wanted && blocked) return open;
            var step = travelSeconds > 0f ? deltaTime / travelSeconds : 1f;
            return Mathf.MoveTowards(open, wanted ? 1f : 0f, step);
        }
    }
}
