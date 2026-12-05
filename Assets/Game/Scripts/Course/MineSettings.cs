using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Mine, the last station: the crane puts the buggy on a ledge, it jumps a gap in it and holds the gate open from the plate
    /// beyond; the truck passes and lays a plank over the second gap; the buggy crosses it and calls the elevator from the cliff;
    /// the course ends with both vehicles on their plates on top.
    /// </summary>
    [Serializable]
    public sealed class MineSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the gate wall starts along the station (m).")]
        private float _gateZ = 13f;

        [SerializeField, Range(1f, 8f), Tooltip("Thickness of the gate wall (m).")]
        private float _gateThickness = 2f;

        [SerializeField, Range(3f, 12f), Tooltip("Width of the gate (m).")]
        private float _gateWidth = 7f;

        [SerializeField, Range(3f, 10f), Tooltip("Height of the gate (m).")]
        private float _gateHeight = 6.2f;

        [SerializeField, Range(6f, 20f), Tooltip("Height of the gate wall (m).")]
        private float _wallHeight = 12f;

        [SerializeField, Range(2f, 20f), Tooltip("Width of the ledge along the left edge of the road (m).")]
        private float _ledgeWidth = 8f;

        [SerializeField, Min(8f), Tooltip("Where the ledge starts along the station (m).")]
        private float _ledgeZ = 22f;

        [SerializeField, Tooltip("Where the gap in the ledge starts; the launch lip ends here (m).")]
        private float _jumpZ = 44f;

        [SerializeField, Range(3f, 20f), Tooltip("Width of the gap in the ledge that the buggy jumps (m).")]
        private float _jumpGap = 10f;

        [SerializeField, Range(3f, 12f), Tooltip("Length of the launch lip (m).")]
        private float _lipLength = 6f;

        [SerializeField, Range(0f, 30f), Tooltip("Slope of the launch lip (degrees).")]
        private float _lipAngle = 12f;

        [SerializeField, Tooltip("Where the buggy's plate lies on the ledge, along the station (m).")]
        private float _plateZ = 58f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the plate (m).")]
        private float _plateRadius = 2.2f;

        [SerializeField, Tooltip("Where the ledge ends before the gap the truck bridges with a plank (m).")]
        private float _plankZ = 62f;

        [SerializeField, Min(8f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 70f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff and of the ledge (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [SerializeField, Tooltip("Where the lever plate lies on top, in line with the ledge (m).")]
        private float _leverZ = 74f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [Header("Finish")]
        [SerializeField, Tooltip("Where the two finish plates lie along the station (m).")]
        private float _finishZ = 80f;

        [SerializeField, Tooltip("Middle of the truck's finish plate.")]
        private float _truckPlateX;

        [SerializeField, Range(2f, 6f), Tooltip("Radius of the truck's finish plate (m).")]
        private float _truckPlateRadius = 3.6f;

        [SerializeField, Tooltip("Middle of the buggy's finish plate.")]
        private float _buggyPlateX = -16f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the buggy's finish plate (m).")]
        private float _buggyPlateRadius = 2.4f;

        [SerializeField, Range(6f, 24f), Tooltip("Height of the wall that closes the road (m).")]
        private float _endWallHeight = 14f;

        [Header("Solved state")]
        [SerializeField, Range(4f, 14f), Tooltip("Width of the ramp that stands in for the elevator (m).")]
        private float _truckRampWidth = 8f;

        [SerializeField, Min(0f), Tooltip("Where the ramp that stands in for the crane starts; it reaches the ledge (m).")]
        private float _buggyRampZ = 2f;

        [SerializeField, Range(2f, 8f), Tooltip("Width of the plank over the second gap (m).")]
        private float _plankWidth = 3.2f;

        public override StationKind Kind => StationKind.Mine;
        public override bool Finishes => true;
        public float GateZ => _gateZ;
        public float GateThickness => _gateThickness;
        public float GateWidth => _gateWidth;
        public float GateHeight => _gateHeight;
        public float WallHeight => _wallHeight;
        public float LedgeWidth => _ledgeWidth;
        public float LedgeZ => _ledgeZ;
        public float JumpZ => _jumpZ;
        public float JumpGap => _jumpGap;
        public float LipLength => _lipLength;
        public float LipAngle => _lipAngle;
        public float PlateZ => _plateZ;
        public float PlateRadius => _plateRadius;
        public float PlankZ => _plankZ;
        public float CliffZ => _cliffZ;
        public float CliffHeight => _cliffHeight;
        public float ElevatorWidth => _elevatorWidth;
        public float ElevatorLength => _elevatorLength;
        public float LeverZ => _leverZ;
        public float LeverRadius => _leverRadius;
        public float FinishZ => _finishZ;
        public float TruckPlateX => _truckPlateX;
        public float TruckPlateRadius => _truckPlateRadius;
        public float BuggyPlateX => _buggyPlateX;
        public float BuggyPlateRadius => _buggyPlateRadius;
        public float EndWallHeight => _endWallHeight;
        public float TruckRampWidth => _truckRampWidth;
        public float BuggyRampZ => _buggyRampZ;
        public float PlankWidth => _plankWidth;

        /// <summary>Back face of the gate wall, where the truck's stand-in ramp starts.</summary>
        internal float GateBack => _gateZ + _gateThickness;

        /// <summary>Where the ledge goes on past the jumped gap.</summary>
        internal float LandingZ => _jumpZ + _jumpGap;
    }
}
