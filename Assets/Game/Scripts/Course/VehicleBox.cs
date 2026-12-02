using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The outer size of a vehicle; the course measures its tunnels, gates and plates against it.</summary>
    [Serializable]
    public struct VehicleBox
    {
        [Min(0.5f), Tooltip("Width including the wheels (m).")]
        public float width;

        [Min(0.5f), Tooltip("Height including the cab (m).")]
        public float height;

        [Min(0.5f), Tooltip("Length (m).")]
        public float length;

        public VehicleBox(float width, float height, float length)
        {
            this.width = width;
            this.height = height;
            this.length = length;
        }
    }
}
