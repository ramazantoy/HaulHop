using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// River crossing: too wide to jump. The truck's crane carries the buggy across; the buggy pulls the lever on the far bank
    /// to bring the raft that carries the truck.
    /// </summary>
    [Serializable]
    public sealed class RiverCrossingSettings : StationSettings
    {
        [SerializeField, Min(8f), Tooltip("Where the river starts along the station (m).")]
        private float _riverZ = 20f;

        [SerializeField, Range(8f, 30f), Tooltip("Width of the river (m).")]
        private float _riverWidth = 16f;

        [SerializeField, Range(6f, 30f), Tooltip("Depth of the river bed below the banks (m).")]
        private float _riverDepth = 12f;

        [SerializeField, Range(1f, 20f), Tooltip("Depth of the water surface below the banks (m).")]
        private float _waterDepth = 8f;

        [SerializeField, Tooltip("Sideways position of the lever plate on the far bank (m).")]
        private float _leverX = 6f;

        [SerializeField, Min(2f), Tooltip("Distance of the lever plate behind the far bank's edge (m).")]
        private float _leverDistance = 10f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2f;

        public override StationKind Kind => StationKind.RiverCrossing;
        public float RiverZ => _riverZ;
        public float RiverWidth => _riverWidth;
        public float RiverDepth => _riverDepth;
        public float WaterDepth => _waterDepth;
        public float LeverX => _leverX;
        public float LeverDistance => _leverDistance;
        public float LeverRadius => _leverRadius;
    }
}
