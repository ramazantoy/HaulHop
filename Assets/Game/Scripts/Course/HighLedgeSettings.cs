using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// High ledge: the truck lifts the buggy onto a ledge along the wall (lower than the cliff, so that the crane reaches it);
    /// while the buggy holds the plate up there the gate on the road below is open. Past it the truck takes the elevator up the cliff that the buggy calls from the end of the ledge.
    /// </summary>
    [Serializable]
    public sealed class HighLedgeSettings : StationSettings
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
        private float _ledgeZ = 24f;

        [SerializeField, Tooltip("Where the buggy's plate lies on the ledge, along the station (m).")]
        private float _plateZ = 31f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the plate (m).")]
        private float _plateRadius = 2.2f;

        [SerializeField, Min(8f), Tooltip("Where the cliff face is along the station (m).")]
        private float _cliffZ = 49f;

        [SerializeField, Range(2f, 12f), Tooltip("Height of the cliff (m). The rest of the station is this much higher.")]
        private float _cliffHeight = 5f;

        [SerializeField, Range(1f, 12f), Tooltip("Height of the flat of the ledge, where the crane sets the buggy down (m). Between what the buggy jumps and the crane reaches.")]
        private float _ledgeHeight = 3f;

        [SerializeField, Min(0f), Tooltip("Where the ledge starts to climb to the height of the cliff, along the station (m).")]
        private float _ledgeRampZ = 34f;

        [SerializeField, Tooltip("The gate works: the buggy's plate opens it. Off, it is a leaf that stands shut or a gap, as the course is solved or not.")]
        private bool _working = true;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the elevator platform (m).")]
        private float _elevatorWidth = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Length of the elevator platform (m).")]
        private float _elevatorLength = 7.8f;

        [SerializeField, Tooltip("Where the lever plate lies on top, in line with the ledge (m).")]
        private float _leverZ = 55f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [Header("Solved state")]
        [SerializeField, Range(4f, 14f), Tooltip("Width of the ramp that stands in for the elevator (m).")]
        private float _truckRampWidth = 8f;

        [SerializeField, Min(0f), Tooltip("Where the ramp that stands in for the crane starts; it reaches the ledge (m).")]
        private float _buggyRampZ = 4f;

        public override StationKind Kind => StationKind.HighLedge;
        public float GateZ => _gateZ;
        public float GateThickness => _gateThickness;
        public float GateWidth => _gateWidth;
        public float GateHeight => _gateHeight;
        public float WallHeight => _wallHeight;
        public float LedgeWidth => _ledgeWidth;
        public float LedgeZ => _ledgeZ;
        public float PlateZ => _plateZ;
        public float PlateRadius => _plateRadius;
        public float CliffZ => _cliffZ;
        public float CliffHeight => _cliffHeight;
        public float LedgeHeight => _ledgeHeight;
        public float LedgeRampZ => _ledgeRampZ;
        public bool Working => _working;
        public float ElevatorWidth => _elevatorWidth;
        public float ElevatorLength => _elevatorLength;
        public float LeverZ => _leverZ;
        public float LeverRadius => _leverRadius;
        public float TruckRampWidth => _truckRampWidth;
        public float BuggyRampZ => _buggyRampZ;

        /// <summary>Back face of the gate wall, where the truck's stand-in ramp starts.</summary>
        internal float GateBack => _gateZ + _gateThickness;
    }
}
