using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>One step of the crane: the same state and controls always give the same result.</summary>
    public static class CraneRules
    {
        public static CraneState Step(in CraneState state, in CraneControls controls, in CraneLimits limits, float deltaTime)
        {
            var yaw = Wrap(state.Yaw + Axis(controls.Yaw) * limits.YawRate * deltaTime);
            var pitch = Mathf.Clamp(state.Pitch + Axis(controls.Boom) * limits.BoomRate * deltaTime, limits.MinPitch, limits.MaxPitch);
            var cable = Mathf.Clamp(state.CableLength - Axis(controls.Winch) * limits.WinchRate * deltaTime, limits.MinCable,
                limits.MaxCable);
            return new CraneState(yaw, pitch, cable, state.MagnetOn != controls.ToggleMagnet);
        }

        private static float Axis(float value) => Mathf.Clamp(value, -1f, 1f);

        /// <summary>The same angle within -180 (included) to 180.</summary>
        private static float Wrap(float degrees) => Mathf.Repeat(degrees + 180f, 360f) - 180f;
    }
}
