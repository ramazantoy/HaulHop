using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Weight gate: a wall with a wide gate for the truck and a narrow one for the buggy. The truck leaves a crate on the heavy
    /// plate while the buggy stands on the light plate; both together open the gates.
    /// </summary>
    [Serializable]
    public sealed class WeightGateSettings : StationSettings
    {
        [SerializeField, Min(14f), Tooltip("Where the wall starts along the station (m).")]
        private float _wallZ = 22f;

        [SerializeField, Range(1f, 6f), Tooltip("Thickness of the wall (m).")]
        private float _wallThickness = 3f;

        [SerializeField, Range(6f, 20f), Tooltip("Height of the wall (m).")]
        private float _wallHeight = 10f;

        [SerializeField, Tooltip("Sideways position of the truck gate's middle (m).")]
        private float _truckGateX = -6f;

        [SerializeField, Range(4f, 10f), Tooltip("Width of the truck gate (m).")]
        private float _truckGateWidth = 6f;

        [SerializeField, Range(3f, 10f), Tooltip("Height of the truck gate (m).")]
        private float _truckGateHeight = 5.5f;

        [SerializeField, Tooltip("Sideways position of the buggy gate's middle (m).")]
        private float _buggyGateX = 8f;

        [SerializeField, Range(2f, 6f), Tooltip("Width of the buggy gate (m).")]
        private float _buggyGateWidth = 3.5f;

        [SerializeField, Range(1.5f, 6f), Tooltip("Height of the buggy gate (m).")]
        private float _buggyGateHeight = 3f;

        [SerializeField, Min(4f), Tooltip("Where the two plates are along the station (m).")]
        private float _plateZ = 10f;

        [SerializeField, Tooltip("Sideways position of the heavy plate (m).")]
        private float _heavyPlateX = -6f;

        [SerializeField, Range(1f, 6f), Tooltip("Radius of the heavy plate (m).")]
        private float _heavyPlateRadius = 3.6f;

        [SerializeField, Tooltip("Sideways position of the light plate (m).")]
        private float _lightPlateX = 8f;

        [SerializeField, Range(1f, 6f), Tooltip("Radius of the light plate (m).")]
        private float _lightPlateRadius = 2.4f;

        public override StationKind Kind => StationKind.WeightGate;
        public float WallZ => _wallZ;
        public float WallThickness => _wallThickness;
        public float WallHeight => _wallHeight;
        public float TruckGateX => _truckGateX;
        public float TruckGateWidth => _truckGateWidth;
        public float TruckGateHeight => _truckGateHeight;
        public float BuggyGateX => _buggyGateX;
        public float BuggyGateWidth => _buggyGateWidth;
        public float BuggyGateHeight => _buggyGateHeight;
        public float PlateZ => _plateZ;
        public float HeavyPlateX => _heavyPlateX;
        public float HeavyPlateRadius => _heavyPlateRadius;
        public float LightPlateX => _lightPlateX;
        public float LightPlateRadius => _lightPlateRadius;
    }
}
