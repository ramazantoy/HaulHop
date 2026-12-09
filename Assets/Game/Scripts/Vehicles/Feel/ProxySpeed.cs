using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>A vehicle that only follows another machine's has no velocity of its own: its speed is how far it moved along itself.</summary>
    public static class ProxySpeed
    {
        /// <summary>
        /// The next speed (m/s, along the vehicle). <paramref name="travelled"/> is the distance moved along the vehicle's forward since
        /// the last frame; a move of <paramref name="teleport"/> or more was a placement, not driving, and stops the speed. The result
        /// follows the measured speed at <paramref name="rate"/> per second, so the stepwise network updates do not make it stutter.
        /// </summary>
        public static float Next(float current, float travelled, float deltaTime, float rate, float teleport)
        {
            if (deltaTime <= 0f) return current;
            if (Mathf.Abs(travelled) >= teleport) return 0f;
            return Smoothing.Step(current, travelled / deltaTime, rate, rate, deltaTime);
        }
    }
}
