using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Mine, the last station: the crane puts the buggy on a ledge, it jumps a gap in it and holds the gate open from the plate
    /// beyond; the truck passes, lays two planks from the stack over the trench across its road and crosses; the buggy climbs the
    /// ledge to the cliff and works the elevator with the lever up there; the course ends with both vehicles on their plates on top.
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

        [SerializeField, Min(8f), Tooltip("Where the ledge starts along the station (m): where the gate wall ends, or the truck drives round it.")]
        private float _ledgeZ = 15f;

        [SerializeField, Range(1f, 12f), Tooltip("Height of the flat of the ledge, where the crane sets the buggy down (m). Between what the buggy jumps and the crane reaches.")]
        private float _ledgeHeight = 3f;

        [SerializeField, Min(0f), Tooltip("Where the ledge starts to climb to the height of the cliff, along the station (m).")]
        private float _ledgeRampZ = 70f;

        [SerializeField, Tooltip("Where the gap in the ledge starts; the launch lip ends here (m).")]
        private float _jumpZ = 44f;

        [SerializeField, Range(3f, 20f), Tooltip("Width of the gap in the ledge that the buggy jumps (m).")]
        private float _jumpGap = 10f;

        [SerializeField, Range(3f, 12f), Tooltip("Length of the launch lip (m).")]
        private float _lipLength = 6f;

        [SerializeField, Range(0f, 30f), Tooltip("Slope of the launch lip (degrees).")]
        private float _lipAngle = 12f;

        [SerializeField, Tooltip("Where the buggy's plate lies on the ledge, along the station (m).")]
        private float _plateZ = 64f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the plate (m).")]
        private float _plateRadius = 2.2f;

        [Header("Trench")]
        [SerializeField, Tooltip("The gate opens from the plate, the planks are laid into seats over the trench and the lever works the elevator. Off: the stand-ins.")]
        private bool _working = true;

        [SerializeField, Tooltip("Where the trench across the road starts along the station (m).")]
        private float _trenchZ = 34f;

        [SerializeField, Range(4f, 12f), Tooltip("Width of the trench (m); the planks lie over it.")]
        private float _trenchWidth = 8f;

        [SerializeField, Range(12f, 30f), Tooltip("Depth of the trench (m): below where a fallen vehicle or plank is fetched back.")]
        private float _trenchDepth = 14f;

        [SerializeField, Tooltip("Middle of the two planks over the trench.")]
        private float _seatX = 8f;

        [SerializeField, Tooltip("Where the plank stack waits, across the road.")]
        private float _stackX = 19f;

        [SerializeField, Tooltip("Where the plank stack waits, along the station (m).")]
        private float _stackZ = 26f;

        [SerializeField, Range(1, 4), Tooltip("How many planks wait in the stack.")]
        private int _plankCount = 2;

        [SerializeField, Tooltip("One plank: width, thickness, length (m).")]
        private Vector3 _plankSize = new Vector3(2.3f, 0.36f, 11f);

        [Header("Cliff")]
        [SerializeField, Min(8f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 82f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff and of the ledge (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [SerializeField, Tooltip("Where the lever plate lies on top, in line with the ledge (m).")]
        private float _leverZ = 86f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [Header("Finish")]
        [SerializeField, Tooltip("Where the two finish plates lie along the station (m).")]
        private float _finishZ = 92f;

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
        public float LedgeHeight => _ledgeHeight;
        public float LedgeRampZ => _ledgeRampZ;
        public bool Working => _working;
        public float TrenchZ => _trenchZ;
        public float TrenchWidth => _trenchWidth;
        public float TrenchDepth => _trenchDepth;
        public float SeatX => _seatX;
        public float StackX => _stackX;
        public float StackZ => _stackZ;
        public int PlankCount => _plankCount;
        public Vector3 PlankSize => _plankSize;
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

        /// <summary>Back face of the gate wall, where the truck's stand-in ramp starts.</summary>
        internal float GateBack => _gateZ + _gateThickness;

        /// <summary>Where the trench ends.</summary>
        internal float TrenchEnd => _trenchZ + _trenchWidth;

        /// <summary>Where the ledge goes on past the jumped gap.</summary>
        internal float LandingZ => _jumpZ + _jumpGap;
    }
}
