using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>Where to draw a wheel that no WheelCollider is turning: on a vehicle shown from another machine's physics.</summary>
    public static class ProxyWheel
    {
        /// <summary>The wheel's centre in body space; <paramref name="compression"/> is 0 (hanging) to 1 (fully up).</summary>
        public static Vector3 Centre(Vector3 spot, float travel, float compression) =>
            spot + Vector3.down * (travel * (1f - Mathf.Clamp01(compression)));

        /// <summary>The wheel's turn after rolling <paramref name="travelled"/> metres (degrees, 0 to 360).</summary>
        public static float Roll(float degrees, float travelled, float radius) =>
            Mathf.Repeat(degrees + travelled / radius * Mathf.Rad2Deg, 360f);

        /// <summary>The wheel's rotation in body space.</summary>
        public static Quaternion Rotation(float steer, float roll) =>
            Quaternion.Euler(0f, steer, 0f) * Quaternion.Euler(roll, 0f, 0f);
    }
}
