using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>One cross section of a ledge.</summary>
    public readonly struct StripPoint
    {
        public StripPoint(Vector3 road, float yaw, float inner, float outer, float top)
        {
            Road = road;
            Yaw = yaw;
            Inner = inner;
            Outer = outer;
            Top = top;
        }

        /// <summary>World position of the road's middle line beside it.</summary>
        public Vector3 Road { get; }

        public float Yaw { get; }

        /// <summary>Distance of its face towards the road from the middle line (m).</summary>
        public float Inner { get; }

        /// <summary>Distance of its far edge from the middle line (m).</summary>
        public float Outer { get; }

        /// <summary>World height of its top.</summary>
        public float Top { get; }
    }
}
