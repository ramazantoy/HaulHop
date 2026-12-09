using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>How loud the tyres squeal, 0 to 1: from the slip of the wheels on the ground, and not at all parked or too slow to tell slip from noise.</summary>
    public static class SkidRule
    {
        public static float Amount(in VehicleFeel feel, VehicleFxConfig config)
        {
            if (feel.Parked || !feel.AnyGrounded || Mathf.Abs(feel.Speed) < config.SkidMinSpeed) return 0f;
            return Mathf.InverseLerp(config.SkidThreshold, config.SkidFull, feel.Skid);
        }
    }
}
