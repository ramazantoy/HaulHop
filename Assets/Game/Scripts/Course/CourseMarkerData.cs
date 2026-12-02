using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A spot on the course the later milestones hook into: a checkpoint, a plate or a mechanism's anchor.</summary>
    public readonly struct CourseMarkerData
    {
        public CourseMarkerData(MarkerKind kind, Vector3 position, float yaw, float radius, Vector3 size, int station)
        {
            Kind = kind;
            Position = position;
            Yaw = yaw;
            Radius = radius;
            Size = size;
            Station = station;
        }

        public MarkerKind Kind { get; }

        /// <summary>World position, on the floor.</summary>
        public Vector3 Position { get; }

        /// <summary>Heading in degrees around Y; the way the station faces.</summary>
        public float Yaw { get; }

        /// <summary>Radius of a plate or checkpoint; zero for anchors that use <see cref="Size"/>.</summary>
        public float Radius { get; }

        /// <summary>Extent of the mechanism that goes here, along its own axes (width, height, length).</summary>
        public Vector3 Size { get; }

        public int Station { get; }
    }
}
