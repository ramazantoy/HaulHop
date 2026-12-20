using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// The two places on a seesaw's board that matter, in the board's own frame (middle at the origin, length along z): the low
    /// end where the buggy waits to be thrown and the high end where the crate is dropped. A little over the edges counts.
    /// </summary>
    public static class SeesawZones
    {
        /// <summary>How far past the board's edges and below it still counts (m).</summary>
        private const float Margin = 0.3f;

        private const float BelowSurface = 0.5f;

        /// <summary>Whether a point of the board's frame is over the low end, within <paramref name="length"/> of its tip.</summary>
        public static bool OnLowEnd(Vector3 local, Vector3 size, float length, float height) =>
            Over(local, size, height) && local.z <= -size.z * 0.5f + length;

        /// <summary>Whether a point of the board's frame is over the high end, within <paramref name="length"/> of its tip.</summary>
        public static bool OnHighEnd(Vector3 local, Vector3 size, float length, float height) =>
            Over(local, size, height) && local.z >= size.z * 0.5f - length;

        private static bool Over(Vector3 local, Vector3 size, float height) =>
            Mathf.Abs(local.x) <= size.x * 0.5f + Margin
            && Mathf.Abs(local.z) <= size.z * 0.5f + Margin
            && local.y >= -BelowSurface
            && local.y <= size.y * 0.5f + height;
    }
}
