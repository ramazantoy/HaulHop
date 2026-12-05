using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Seesaw: the truck drops a crate on it and the buggy is flung onto the cliff across the road, pulls the lever up there for
    /// the elevator, and the truck carries the crate from the elevator to its plate on top.
    /// </summary>
    [Serializable]
    public sealed class SeesawSettings : StationSettings
    {
        [SerializeField, Min(10f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 36f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Tooltip("The buggy's side: middle of the seesaw, the crate and the ramp that stands in for the launch.")]
        private float _buggyX = -18f;

        [SerializeField, Tooltip("Middle of the seesaw along the station (m).")]
        private float _seesawZ = 22f;

        [SerializeField, Range(6f, 16f), Tooltip("Length of the seesaw (m).")]
        private float _seesawLength = 10f;

        [SerializeField, Range(3f, 6f), Tooltip("Width of the seesaw (m).")]
        private float _seesawWidth = 3.8f;

        [SerializeField, Tooltip("Where the crate waits along the station (m).")]
        private float _crateZ = 17f;

        [SerializeField, Tooltip("Where the flung buggy is meant to land, along the station (m).")]
        private float _targetZ = 44f;

        [SerializeField, Tooltip("Middle of the lever plate on top.")]
        private float _leverX = -22f;

        [SerializeField, Tooltip("Where the lever plate lies along the station (m).")]
        private float _leverZ = 50f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [SerializeField, Tooltip("The truck's side: middle of the elevator, the crate plate and the ramp that stands in for the elevator.")]
        private float _truckX = 12f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [SerializeField, Tooltip("Where the crate's plate lies on top, along the station (m).")]
        private float _plateZ = 52f;

        [SerializeField, Range(2f, 6f), Tooltip("Radius of the crate's plate (m).")]
        private float _plateRadius = 3.6f;

        [Header("Solved state")]
        [SerializeField, Range(4f, 14f), Tooltip("Width of both stand-in ramps (m).")]
        private float _rampWidth = 8f;

        [SerializeField, Min(0f), Tooltip("Where the buggy's ramp starts; it reaches the cliff (m).")]
        private float _buggyRampZ = 16f;

        [SerializeField, Min(0f), Tooltip("Where the truck's ramp starts; it reaches the cliff (m).")]
        private float _truckRampZ = 2f;

        public override StationKind Kind => StationKind.Seesaw;
        public float CliffZ => _cliffZ;
        public float CliffHeight => _cliffHeight;
        public float BuggyX => _buggyX;
        public float SeesawZ => _seesawZ;
        public float SeesawLength => _seesawLength;
        public float SeesawWidth => _seesawWidth;
        public float CrateZ => _crateZ;
        public float TargetZ => _targetZ;
        public float LeverX => _leverX;
        public float LeverZ => _leverZ;
        public float LeverRadius => _leverRadius;
        public float TruckX => _truckX;
        public float ElevatorWidth => _elevatorWidth;
        public float ElevatorLength => _elevatorLength;
        public float PlateZ => _plateZ;
        public float PlateRadius => _plateRadius;
        public float RampWidth => _rampWidth;
        public float BuggyRampZ => _buggyRampZ;
        public float TruckRampZ => _truckRampZ;
    }
}
