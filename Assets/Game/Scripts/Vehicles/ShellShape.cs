using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// The body collider: a box whose bottom edges are bevelled, so the vehicle slides over a step's edge instead of catching on
    /// it. Twelve corner points; a convex mesh collider wraps them.
    /// </summary>
    public static class ShellShape
    {
        /// <summary>The bevel never takes more than this share of the box's half width, half length or height.</summary>
        public const float MaxChamferShare = 0.9f;

        public static Vector3[] Corners(Vector3 center, Vector3 size, float chamfer)
        {
            var half = size * 0.5f;
            chamfer = Mathf.Clamp(chamfer, 0f, MaxChamferShare * Mathf.Min(half.x, half.z, size.y));
            var bottom = center.y - half.y;
            var top = center.y + half.y;
            var corners = new Vector3[12];
            var i = 0;
            foreach (var (x, z) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) })
            {
                corners[i] = new Vector3(center.x + x * (half.x - chamfer), bottom, center.z + z * (half.z - chamfer));
                corners[i + 4] = new Vector3(center.x + x * half.x, bottom + chamfer, center.z + z * half.z);
                corners[i + 8] = new Vector3(center.x + x * half.x, top, center.z + z * half.z);
                i++;
            }
            return corners;
        }

        /// <summary>A mesh of the corners for a convex MeshCollider: the collider wraps the points, so the triangles only need to be valid.</summary>
        public static Mesh Mesh(Vector3 center, Vector3 size, float chamfer)
        {
            var mesh = new Mesh { name = "Vehicle Shell" };
            mesh.vertices = Corners(center, size, chamfer);
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 8, 10, 9, 8, 11, 10, 4, 5, 9, 6, 7, 11 };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
