using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>An empty square: a wide piece of road, optionally with a ramp that takes it to another height.</summary>
    [Serializable]
    public sealed class SquareSettings : StationSettings
    {
        [SerializeField, Tooltip("Height gained inside the square (m); zero for a level one.")]
        private float _rise;

        [SerializeField, Min(8f), Tooltip("Where the ramp starts along the square (m).")]
        private float _rampStart = 12f;

        [SerializeField, Min(1f), Tooltip("Length of the ramp along the road (m).")]
        private float _rampLength = 34f;

        public SquareSettings() { }

        internal SquareSettings(float rise) => _rise = rise;

        public override StationKind Kind => StationKind.Square;
        public float Rise => _rise;
        public float RampStart => _rampStart;
        public float RampLength => _rampLength;
    }
}
