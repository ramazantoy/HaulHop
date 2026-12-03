using System;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>One of a WheelCollider's two friction curves, kept in the config so the WheelCollider backend can be tuned too.</summary>
    [Serializable]
    public struct WheelFriction
    {
        [Min(0.001f)] public float ExtremumSlip;
        [Min(0f)] public float ExtremumValue;
        [Min(0.001f)] public float AsymptoteSlip;
        [Min(0f)] public float AsymptoteValue;
        [Min(0f)] public float Stiffness;

        public WheelFriction(float extremumSlip, float extremumValue, float asymptoteSlip, float asymptoteValue, float stiffness)
        {
            ExtremumSlip = extremumSlip;
            ExtremumValue = extremumValue;
            AsymptoteSlip = asymptoteSlip;
            AsymptoteValue = asymptoteValue;
            Stiffness = stiffness;
        }

        public WheelFrictionCurve ToCurve() => new WheelFrictionCurve
        {
            extremumSlip = ExtremumSlip,
            extremumValue = ExtremumValue,
            asymptoteSlip = AsymptoteSlip,
            asymptoteValue = AsymptoteValue,
            stiffness = Stiffness,
        };
    }
}
