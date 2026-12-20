using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Seesaw: the truck drops a crate on the seesaw's high end, which throws the buggy waiting on its low end onto the cliff across
    /// the road. The buggy pulls the lever up there for the elevator that lifts the truck.
    /// </summary>
    [Serializable]
    public sealed class SeesawSettings : StationSettings
    {
        [SerializeField, Tooltip("The seesaw, the launch and the elevator work. Off: a solved station has two ramps in their place.")]
        private bool _working = true;

        [SerializeField, Min(10f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 36f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Tooltip("The buggy's side: middle of the seesaw and the ramp that stands in for the launch.")]
        private float _buggyX = -16f;

        [SerializeField, Tooltip("Middle of the seesaw along the station (m).")]
        private float _seesawZ = 22f;

        [SerializeField, Range(6f, 16f), Tooltip("Length of the seesaw (m).")]
        private float _seesawLength = 10f;

        [SerializeField, Range(3f, 6f), Tooltip("Width of the seesaw (m).")]
        private float _seesawWidth = 3.8f;

        [SerializeField, Range(8f, 25f), Tooltip("How far the seesaw leans at rest, low end towards the entry (degrees). The same each way when tipped.")]
        private float _restAngle = 15f;

        [SerializeField, Tooltip("Where the crate waits across the road (m).")]
        private float _crateX = -6f;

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

        [SerializeField, Tooltip("The truck's side: middle of the elevator and of the ramp that stands in for it.")]
        private float _truckX = 12f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [Header("Solved state")]
        [SerializeField, Range(4f, 14f), Tooltip("Width of both stand-in ramps (m).")]
        private float _rampWidth = 8f;

        [SerializeField, Min(0f), Tooltip("Where the buggy's ramp starts; it reaches the cliff (m).")]
        private float _buggyRampZ = 16f;

        [SerializeField, Min(0f), Tooltip("Where the truck's ramp starts; it reaches the cliff (m).")]
        private float _truckRampZ = 2f;

        public override StationKind Kind => StationKind.Seesaw;
        public bool Working => _working;
        public float CliffZ => _cliffZ;
        public float CliffHeight => _cliffHeight;
        public float BuggyX => _buggyX;
        public float SeesawZ => _seesawZ;
        public float SeesawLength => _seesawLength;
        public float SeesawWidth => _seesawWidth;
        public float RestAngle => _restAngle;
        public float CrateX => _crateX;
        public float CrateZ => _crateZ;
        public float TargetZ => _targetZ;
        public float LeverX => _leverX;
        public float LeverZ => _leverZ;
        public float LeverRadius => _leverRadius;
        public float TruckX => _truckX;
        public float ElevatorWidth => _elevatorWidth;
        public float ElevatorLength => _elevatorLength;
        public float RampWidth => _rampWidth;
        public float BuggyRampZ => _buggyRampZ;
        public float TruckRampZ => _truckRampZ;
    }
}
