using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Seeded value noise. The same seed gives the same canyon on every machine, which the stale check and the tests rely on.</summary>
    internal static class CourseNoise
    {
        private const int OctaveCount = 4;

        /// <summary>Smooth noise in 0..1 on a grid of unit cells.</summary>
        internal static float Value(float x, float z, int seed)
        {
            var ix = Mathf.FloorToInt(x);
            var iz = Mathf.FloorToInt(z);
            var fx = Smooth(x - ix);
            var fz = Smooth(z - iz);
            var a = Hash(ix, iz, seed);
            var b = Hash(ix + 1, iz, seed);
            var c = Hash(ix, iz + 1, seed);
            var d = Hash(ix + 1, iz + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fz);
        }

        /// <summary>Four octaves of <see cref="Value"/>, each twice as fine and half as strong; 0..1.</summary>
        internal static float Fbm(float x, float z, int seed)
        {
            var sum = 0f;
            var amplitude = 0.5f;
            for (var i = 0; i < OctaveCount; i++)
            {
                sum += Value(x, z, seed + i) * amplitude;
                x = x * 2.03f + 17.1f;
                z = z * 2.03f + 9.7f;
                amplitude *= 0.5f;
            }
            return sum / 0.9375f;
        }

        private static float Smooth(float t) => t * t * (3f - 2f * t);

        private static float Hash(int x, int z, int seed)
        {
            unchecked
            {
                var h = x * 374761393 + z * 668265263 + seed * 1442695041 + 1337;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / (float)0x1000000;
            }
        }
    }
}
