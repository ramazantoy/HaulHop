using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Crate steps: a ledge only the buggy can reach, and only off crates the truck stacks into steps. The buggy pulls the
    /// lever on top to lower the ramp the truck drives up.
    /// </summary>
    [Serializable]
    public sealed class CrateStepSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the ledge is along the station (m).")]
        private float _ledgeZ = 22f;

        [SerializeField, Range(1.5f, 6f), Tooltip("Height of the ledge (m). The rest of the station is this much higher.")]
        private float _ledgeHeight = 3f;

        [SerializeField, Range(1, 6), Tooltip("Number of crates waiting before the ledge.")]
        private int _crateCount = 3;

        [SerializeField, Range(0.8f, 3f), Tooltip("Edge of a crate (m).")]
        private float _crateSize = 1.6f;

        [SerializeField, Range(4f, 20f), Tooltip("Length of the truck ramp once lowered (m).")]
        private float _rampLength = 10f;

        [SerializeField, Range(3f, 12f), Tooltip("Width of the truck ramp (m).")]
        private float _rampWidth = 6f;

        [SerializeField, Tooltip("Sideways position of the lever plate on top (m).")]
        private float _leverX = 6f;

        [SerializeField, Min(2f), Tooltip("Distance of the lever plate behind the ledge (m).")]
        private float _leverDistance = 8f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2f;

        public override StationKind Kind => StationKind.CrateStep;
        public float LedgeZ => _ledgeZ;
        public float LedgeHeight => _ledgeHeight;
        public int CrateCount => _crateCount;
        public float CrateSize => _crateSize;
        public float RampLength => _rampLength;
        public float RampWidth => _rampWidth;
        public float LeverX => _leverX;
        public float LeverDistance => _leverDistance;
        public float LeverRadius => _leverRadius;
    }
}
