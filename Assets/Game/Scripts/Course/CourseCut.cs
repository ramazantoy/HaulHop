using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A chasm or river bed: the terrain is cut this deep inside a rectangle across the road.</summary>
    public readonly struct CourseCut
    {
        private readonly float _sin;
        private readonly float _cos;

        public CourseCut(Vector3 center, float yaw, float halfWidth, float halfLength, float depth, float waterDepth, int station)
        {
            Center = center;
            Yaw = yaw;
            HalfWidth = halfWidth;
            HalfLength = halfLength;
            Depth = depth;
            WaterDepth = waterDepth;
            Station = station;
            _sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
            _cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
        }

        /// <summary>World position of the middle of the cut, at floor level.</summary>
        public Vector3 Center { get; }

        public float Yaw { get; }

        /// <summary>Half the extent across the road.</summary>
        public float HalfWidth { get; }

        /// <summary>Half the extent along the road.</summary>
        public float HalfLength { get; }

        public float Depth { get; }

        /// <summary>How far below the floor the water surface is; zero when there is no water.</summary>
        public float WaterDepth { get; }

        public int Station { get; }

        /// <summary>Position in the cut's own frame (x across, z along); the point is inside when both are within the half extents.</summary>
        public Vector2 ToLocal(float x, float z)
        {
            var dx = x - Center.x;
            var dz = z - Center.z;
            return new Vector2(dx * _cos - dz * _sin, dx * _sin + dz * _cos);
        }

        public bool Contains(float x, float z)
        {
            var local = ToLocal(x, z);
            return Mathf.Abs(local.x) <= HalfWidth && Mathf.Abs(local.y) <= HalfLength;
        }
    }
}
