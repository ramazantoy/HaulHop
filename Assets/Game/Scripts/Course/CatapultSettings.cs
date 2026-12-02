using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Catapult: the truck drops a crate on the high end of the seesaw and the buggy, waiting on the low end, is flung onto the
    /// ledge. From there it lowers the drawbridge over the second chasm.
    /// </summary>
    [Serializable]
    public sealed class CatapultSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the seesaw's middle is along the station (m).")]
        private float _seesawZ = 27f;

        [SerializeField, Range(6f, 16f), Tooltip("Length of the seesaw (m).")]
        private float _seesawLength = 10f;

        [SerializeField, Range(2f, 8f), Tooltip("Width of the seesaw (m).")]
        private float _seesawWidth = 3.8f;

        [SerializeField, Min(0f), Tooltip("Where the ledge starts along the station (m).")]
        private float _ledgeZ0 = 37f;

        [SerializeField, Min(0f), Tooltip("Where the ledge ends along the station (m).")]
        private float _ledgeZ1 = 50f;

        [SerializeField, Tooltip("Sideways position of the ledge's inner edge (m).")]
        private float _ledgeInnerX = -4f;

        [SerializeField, Range(3f, 15f), Tooltip("Height of the ledge (m).")]
        private float _ledgeHeight = 8f;

        [SerializeField, Tooltip("Sideways position of the lever plate on the ledge (m).")]
        private float _leverX = -8.5f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 1.9f;

        [SerializeField, Min(8f), Tooltip("Where the second chasm starts along the station (m).")]
        private float _gapZ = 54f;

        [SerializeField, Range(4f, 20f), Tooltip("Width of the second chasm (m).")]
        private float _gapWidth = 10f;

        [SerializeField, Range(6f, 40f), Tooltip("Depth of the second chasm (m).")]
        private float _gapDepth = 20f;

        public override StationKind Kind => StationKind.Catapult;
        public float SeesawZ => _seesawZ;
        public float SeesawLength => _seesawLength;
        public float SeesawWidth => _seesawWidth;
        public float LedgeZ0 => _ledgeZ0;
        public float LedgeZ1 => _ledgeZ1;
        public float LedgeInnerX => _ledgeInnerX;
        public float LedgeHeight => _ledgeHeight;
        public float LeverX => _leverX;
        public float LeverRadius => _leverRadius;
        public float GapZ => _gapZ;
        public float GapWidth => _gapWidth;
        public float GapDepth => _gapDepth;
    }
}
