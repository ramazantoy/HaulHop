using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>How many dust puffs a wheel kicks up per second: with speed while it is on the ground, and more while it slips.</summary>
    public static class DustRule
    {
        public static float Rate(in VehicleFeel feel, int wheel, VehicleFxConfig config)
        {
            if (!feel.IsGrounded(wheel)) return 0f;
            var running = Mathf.InverseLerp(config.DustMinSpeed, config.DustFullSpeed, Mathf.Abs(feel.Speed));
            var slip = feel.Parked ? 0f : Mathf.InverseLerp(config.SkidThreshold, config.SkidFull, feel.Skid);
            return running * config.DustRate + slip * config.DustSkidRate;
        }
    }
}
