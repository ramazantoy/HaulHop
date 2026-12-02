using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A point of the road's middle line: where the floor is and which way the road runs.</summary>
    public readonly struct PathSample
    {
        public PathSample(Vector3 position, float yaw, int station, float carve)
        {
            Position = position;
            Yaw = yaw;
            Station = station;
            Carve = carve;
        }

        /// <summary>World position of the floor's top.</summary>
        public Vector3 Position { get; }

        /// <summary>Heading in degrees around Y (0 = +Z, positive turns right).</summary>
        public float Yaw { get; }

        /// <summary>Station index, or -1 on the road between stations.</summary>
        public int Station { get; }

        /// <summary>How far the terrain sits below the floor's top here. Stations put a floor slab on it; the road drives on it.</summary>
        public float Carve { get; }
    }
}
