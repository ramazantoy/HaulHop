using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Traction control for one driven wheel: while the wheel spins past the target slip the engine's share is cut in proportion
    /// to the excess; once it grips again the share comes back at a steady rate. Keeps a WheelCollider near the peak of its
    /// friction curve instead of spinning down to the asymptote. At a crawl the slip ratio is noise, so a wheel only counts as
    /// spinning when its surface also outruns the ground by a real speed.
    /// </summary>
    public static class TractionControl
    {
        /// <summary>The next share of engine torque (0..1) this wheel gets.</summary>
        /// <param name="factor">The current share.</param>
        /// <param name="slip">The wheel's forward slip; its sign must match the drive direction to count as spin.</param>
        /// <param name="overrun">The wheel surface's speed minus the ground's under it (m/s, positive = faster forwards).</param>
        /// <param name="drive">The asked drive force; only its sign is used.</param>
        /// <param name="targetSlip">Slip allowed before cutting.</param>
        /// <param name="minOverrun">Speed the wheel must outrun the ground by (m/s) before its slip counts.</param>
        /// <param name="cut">Share cut per second per unit of slip over the target. 0 turns traction control off.</param>
        /// <param name="recover">Share given back per second while the wheel grips.</param>
        public static float Step(float factor, float slip, float overrun, float drive, float targetSlip, float minOverrun, float cut,
            float recover, float deltaTime)
        {
            if (cut <= 0f) return 1f;
            var direction = drive >= 0f ? 1f : -1f;
            var excess = slip * direction - targetSlip;
            return excess > 0f && overrun * direction > minOverrun
                ? Mathf.Max(0f, factor - excess * cut * deltaTime)
                : Mathf.Min(1f, factor + recover * deltaTime);
        }
    }
}
