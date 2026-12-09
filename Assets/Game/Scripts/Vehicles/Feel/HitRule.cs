using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>How hard a landing or a hit was, for its sound and dust.</summary>
    public static class HitRule
    {
        /// <summary>No hit.</summary>
        public const float None = -1f;

        /// <summary>
        /// 0 (just enough to be heard) to 1 (as hard as it gets) for a landing or hit at <paramref name="speed"/>; <see cref="None"/>
        /// below <paramref name="minSpeed"/>, which is too soft to make a sound.
        /// </summary>
        public static float Intensity(float speed, float minSpeed, float hardSpeed)
        {
            if (speed < minSpeed) return None;
            return Mathf.InverseLerp(minSpeed, hardSpeed, speed);
        }
    }
}
