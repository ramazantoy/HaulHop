using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// A vehicle's <see cref="VehicleFeel"/> in one number for the network. Speed and engine speed are not in it: the receiver gets
    /// the speed from how the vehicle moves and works the engine speed out from speed and throttle, as the vehicle itself does.
    /// </summary>
    public static class FeelPacking
    {
        /// <summary>Landing and hit speeds go in as a byte of this many steps per m/s, so they top out at about 32 m/s.</summary>
        private const float SpeedScale = 8f;

        private const float Byte = 255f;
        private const float ThrottleScale = 127f;

        private const int SkidShift = 8;
        private const int GroundedShift = 16;
        private const int NitroShift = 24;
        private const int BoostingBit = 32;
        private const int ParkedBit = 33;
        private const int HasNitroBit = 34;
        private const int JumpShift = 35;
        private const int LandingShift = 38;
        private const int ImpactShift = 41;
        private const int LandingSpeedShift = 44;
        private const int ImpactSpeedShift = 52;

        public static ulong Pack(in VehicleFeel feel)
        {
            var packed = (ulong)(byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(feel.Throttle, -1f, 1f) * ThrottleScale);
            packed |= Unit(feel.Skid) << SkidShift;
            packed |= ((ulong)feel.GroundedMask & 0xFFUL) << GroundedShift;
            if (feel.Nitro >= 0f)
            {
                packed |= 1UL << HasNitroBit;
                packed |= Unit(feel.Nitro) << NitroShift;
            }
            if (feel.Boosting) packed |= 1UL << BoostingBit;
            if (feel.Parked) packed |= 1UL << ParkedBit;
            packed |= (ulong)(feel.JumpCount & FeelCounter.Mask) << JumpShift;
            packed |= (ulong)(feel.LandingCount & FeelCounter.Mask) << LandingShift;
            packed |= (ulong)(feel.ImpactCount & FeelCounter.Mask) << ImpactShift;
            packed |= Speed(feel.LandingSpeed) << LandingSpeedShift;
            packed |= Speed(feel.ImpactSpeed) << ImpactSpeedShift;
            return packed;
        }

        /// <summary>The feel in <paramref name="packed"/>, with the speed and engine speed the receiver worked out.</summary>
        public static VehicleFeel Unpack(ulong packed, float speed, float rpm)
        {
            var throttle = (sbyte)(byte)(packed & 0xFFUL) / ThrottleScale;
            var hasNitro = (packed & (1UL << HasNitroBit)) != 0;
            return new VehicleFeel(
                speed, Mathf.Clamp(throttle, -1f, 1f), rpm, Field(packed, SkidShift) / Byte,
                (uint)Field(packed, GroundedShift), (packed & (1UL << BoostingBit)) != 0,
                hasNitro ? Field(packed, NitroShift) / Byte : -1f, (packed & (1UL << ParkedBit)) != 0,
                (int)((packed >> JumpShift) & FeelCounter.Mask), (int)((packed >> LandingShift) & FeelCounter.Mask),
                Field(packed, LandingSpeedShift) / SpeedScale, (int)((packed >> ImpactShift) & FeelCounter.Mask),
                Field(packed, ImpactSpeedShift) / SpeedScale);
        }

        private static ulong Field(ulong packed, int shift) => (packed >> shift) & 0xFFUL;

        private static ulong Unit(float value) => (ulong)Mathf.RoundToInt(Mathf.Clamp01(value) * Byte);

        private static ulong Speed(float metresPerSecond) => (ulong)Mathf.Clamp(Mathf.RoundToInt(metresPerSecond * SpeedScale), 0, 255);
    }
}
