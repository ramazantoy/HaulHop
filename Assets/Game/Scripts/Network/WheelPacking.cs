using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>Up to eight wheels' suspension compression in one number, a byte each.</summary>
    public static class WheelPacking
    {
        public const int MaxWheels = 8;

        private const float Scale = 255f;

        /// <summary><paramref name="packed"/> with one wheel's compression (0 to 1) set.</summary>
        public static ulong Set(ulong packed, int wheel, float compression)
        {
            var shift = wheel * 8;
            var value = (ulong)Mathf.RoundToInt(Mathf.Clamp01(compression) * Scale);
            return (packed & ~(0xFFUL << shift)) | (value << shift);
        }

        public static float Get(ulong packed, int wheel) => ((packed >> (wheel * 8)) & 0xFFUL) / Scale;
    }
}
