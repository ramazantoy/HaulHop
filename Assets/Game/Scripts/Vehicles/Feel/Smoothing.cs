using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>Moves a sound's volume or pitch towards its target without steps: quickly one way, slowly the other.</summary>
    public static class Smoothing
    {
        /// <summary>
        /// One step of <paramref name="deltaTime"/>. The rates are per second (about the share of the gap closed per second);
        /// a rate of 0 or less jumps to the target.
        /// </summary>
        public static float Step(float current, float target, float riseRate, float fallRate, float deltaTime)
        {
            var rate = target > current ? riseRate : fallRate;
            if (rate <= 0f) return target;
            return current + (target - current) * (1f - Mathf.Exp(-rate * deltaTime));
        }
    }
}
