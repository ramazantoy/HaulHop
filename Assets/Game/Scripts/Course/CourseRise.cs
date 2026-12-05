using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A sharp step across the road, as a station declared it.</summary>
    public readonly struct CourseRise
    {
        public CourseRise(int station, Vector3 position, float delta, Climbers climbers)
        {
            Station = station;
            Position = position;
            Delta = delta;
            Climbers = climbers;
        }

        public int Station { get; }

        /// <summary>World position of the step on the road's middle line, at the height it leads to.</summary>
        public Vector3 Position { get; }

        /// <summary>Height of the step (m; negative goes down).</summary>
        public float Delta { get; }

        /// <summary>Who is meant to drive up it.</summary>
        public Climbers Climbers { get; }
    }
}
