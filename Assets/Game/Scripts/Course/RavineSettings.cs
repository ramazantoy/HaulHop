using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Ravine: the buggy jumps it from a lip with nitro and pulls the lever on the far side, which lets the plank stack down to
    /// the truck; the truck lays planks between two piers and crosses.
    /// </summary>
    [Serializable]
    public sealed class RavineSettings : StationSettings
    {
        [SerializeField, Min(5f), Tooltip("Where the ravine starts along the station (m).")]
        private float _gapZ = 20f;

        [SerializeField, Range(8f, 24f), Tooltip("Width of the ravine (m).")]
        private float _gapWidth = 18f;

        [SerializeField, Range(6f, 40f), Tooltip("Depth of the ravine (m).")]
        private float _gapDepth = 20f;

        [SerializeField, Tooltip("Middle of the buggy's launch lip.")]
        private float _jumpX = -6f;

        [SerializeField, Range(3f, 10f), Tooltip("Width of the launch lip (m).")]
        private float _lipWidth = 6f;

        [SerializeField, Range(4f, 20f), Tooltip("Length of the launch lip; it ends at the ravine (m).")]
        private float _lipLength = 10f;

        [SerializeField, Range(0f, 30f), Tooltip("Slope of the launch lip (degrees).")]
        private float _lipAngle = 12f;

        [SerializeField, Tooltip("Middle of the truck's two piers.")]
        private float _pierX = 8f;

        [SerializeField, Range(4f, 14f), Tooltip("Width of the piers (m).")]
        private float _pierWidth = 10f;

        [SerializeField, Range(1f, 10f), Tooltip("How far each pier reaches into the ravine (m).")]
        private float _pierLength = 5f;

        [SerializeField, Tooltip("Where the plank stack waits, across the road.")]
        private float _stackX = 19f;

        [SerializeField, Tooltip("Where the plank stack waits, along the station (m).")]
        private float _stackZ = 12f;

        [SerializeField, Range(1, 4), Tooltip("How many planks wait in the stack.")]
        private int _plankCount = 2;

        [SerializeField, Tooltip("One plank: width, thickness, length (m).")]
        private Vector3 _plankSize = new Vector3(2.3f, 0.36f, 11f);

        [SerializeField, Tooltip("Middle of the lever plate past the ravine.")]
        private float _leverX = -16f;

        [SerializeField, Tooltip("Where the lever plate lies along the station (m).")]
        private float _leverZ = 44f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [Header("Depot")]
        [SerializeField, Tooltip("The planks wait behind a gate that the lever opens, and are laid into seats on the piers. Off: the stand-in bridge.")]
        private bool _working = true;

        [SerializeField, Tooltip("The depot's middle across the road, from the stack (m): the truck's lane beside the planks.")]
        private float _depotShift = -2f;

        [SerializeField, Range(6f, 16f), Tooltip("Inner width of the depot (m).")]
        private float _depotWidth = 10f;

        [SerializeField, Range(12f, 20f), Tooltip("Inner length of the depot, centred on the stack (m).")]
        private float _depotLength = 14f;

        [SerializeField, Range(0.5f, 2f), Tooltip("Thickness of the depot's walls (m).")]
        private float _depotWall = 1f;

        [SerializeField, Range(7.5f, 12f), Tooltip("Height of the depot's walls (m): over the boom's tip, or the magnet reaches in.")]
        private float _depotHeight = 8f;

        [SerializeField, Range(4f, 10f), Tooltip("Width of the depot's gate, in the wall towards the entry (m).")]
        private float _gateWidth = 8f;

        [SerializeField, Range(3f, 7f), Tooltip("Height of the depot's gate (m).")]
        private float _gateHeight = 6.2f;

        public override StationKind Kind => StationKind.Ravine;
        public bool Working => _working;
        public float DepotX => _stackX + _depotShift;
        public float DepotWidth => _depotWidth;
        public float DepotLength => _depotLength;
        public float DepotWall => _depotWall;
        public float DepotHeight => _depotHeight;
        public float GateWidth => _gateWidth;
        public float GateHeight => _gateHeight;
        public float GapZ => _gapZ;
        public float GapWidth => _gapWidth;
        public float GapDepth => _gapDepth;
        public float JumpX => _jumpX;
        public float LipWidth => _lipWidth;
        public float LipLength => _lipLength;
        public float LipAngle => _lipAngle;
        public float PierX => _pierX;
        public float PierWidth => _pierWidth;
        public float PierLength => _pierLength;
        public float StackX => _stackX;
        public float StackZ => _stackZ;
        public int PlankCount => _plankCount;
        public Vector3 PlankSize => _plankSize;
        public float LeverX => _leverX;
        public float LeverZ => _leverZ;
        public float LeverRadius => _leverRadius;

        internal float GapEnd => _gapZ + _gapWidth;
    }
}
