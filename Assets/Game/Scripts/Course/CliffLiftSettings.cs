using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// High rock: a cliff the buggy gets lifted over by the truck. The buggy pulls the lever on top and the elevator lifts the truck.
    /// </summary>
    [Serializable]
    public sealed class CliffLiftSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 30f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [SerializeField, Tooltip("Sideways position of the elevator's middle (m).")]
        private float _elevatorX = -8f;

        [SerializeField, Tooltip("Sideways position of the lever plate on top (m).")]
        private float _leverX = 8f;

        [SerializeField, Min(2f), Tooltip("Distance of the lever plate behind the cliff face (m).")]
        private float _leverDistance = 13f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        public override StationKind Kind => StationKind.CliffLift;
        public float CliffZ => _cliffZ;
        public float CliffHeight => _cliffHeight;
        public float ElevatorWidth => _elevatorWidth;
        public float ElevatorLength => _elevatorLength;
        public float ElevatorX => _elevatorX;
        public float LeverX => _leverX;
        public float LeverDistance => _leverDistance;
        public float LeverRadius => _leverRadius;
    }
}
