using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A point of the road's middle line: where the floor is and which way the road runs.</summary>
    public readonly struct PathSample
    {
        public PathSample(Vector3 position, float yaw, int station, float carve, float halfWidth, RoadEdge left, RoadEdge right)
        {
            HalfWidth = halfWidth;
            Left = left;
            Right = right;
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

        /// <summary>Half the width of the road here.</summary>
        public float HalfWidth { get; }

        public RoadEdge Left { get; }
        public RoadEdge Right { get; }

        /// <summary>From the middle line to the far side of the road and its ledge, on the wider side.</summary>
        public float Reach => HalfWidth + Mathf.Max(Left.Ledge, Right.Ledge);

        internal PathSample With(float carve) => new PathSample(Position, Yaw, Station, carve, HalfWidth, Left, Right);

        internal PathSample With(RoadEdge left, RoadEdge right) => new PathSample(Position, Yaw, Station, Carve, HalfWidth, left, right);
    }
}
