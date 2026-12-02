using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Chasm: the buggy jumps it from a launch ramp with nitro; the truck lays planks across as a bridge. The planks wait on
    /// both sides before the ramp.
    /// </summary>
    [Serializable]
    public sealed class ChasmSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the chasm starts along the station (m).")]
        private float _gapZ = 30f;

        [SerializeField, Range(3f, 20f), Tooltip("Width of the chasm (m).")]
        private float _gapWidth = 8f;

        [SerializeField, Range(6f, 40f), Tooltip("Depth of the chasm (m).")]
        private float _gapDepth = 20f;

        [SerializeField, Range(4f, 20f), Tooltip("Length of the launch ramp (m).")]
        private float _rampLength = 10f;

        [SerializeField, Range(0f, 30f), Tooltip("Slope of the launch ramp (degrees).")]
        private float _rampAngle = 12f;

        [SerializeField, Range(3f, 10f), Tooltip("Width of the launch ramp (m).")]
        private float _rampWidth = 6f;

        [SerializeField, Min(1f), Tooltip("Sideways distance of the two planks from the middle (m).")]
        private float _plankX = 9.5f;

        [SerializeField, Min(2f), Tooltip("Distance of the planks before the chasm (m).")]
        private float _plankDistance = 8f;

        public override StationKind Kind => StationKind.Chasm;
        public float GapZ => _gapZ;
        public float GapWidth => _gapWidth;
        public float GapDepth => _gapDepth;
        public float RampLength => _rampLength;
        public float RampAngle => _rampAngle;
        public float RampWidth => _rampWidth;
        public float PlankX => _plankX;
        public float PlankDistance => _plankDistance;
    }
}
