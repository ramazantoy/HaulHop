using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Mine gate: a wall with a gate the truck needs and a low tunnel only the buggy fits through. The buggy presses the lever
    /// behind the wall to open the gate.
    /// </summary>
    [Serializable]
    public sealed class GateTunnelSettings : StationSettings
    {
        [SerializeField, Min(4f), Tooltip("Where the wall starts along the station (m).")]
        private float _wallZ = 14f;

        [SerializeField, Range(2f, 12f), Tooltip("Thickness of the wall (m).")]
        private float _wallThickness = 6f;

        [SerializeField, Range(6f, 20f), Tooltip("Height of the wall (m).")]
        private float _wallHeight = 12f;

        [SerializeField, Range(3f, 12f), Tooltip("Width of the gate (m).")]
        private float _gateWidth = 7f;

        [SerializeField, Range(3f, 10f), Tooltip("Height of the gate (m).")]
        private float _gateHeight = 6.2f;

        [SerializeField, Tooltip("Sideways position of the tunnel's middle (m).")]
        private float _tunnelX = 9f;

        [SerializeField, Range(2f, 8f), Tooltip("Width of the tunnel (m).")]
        private float _tunnelWidth = 4f;

        [SerializeField, Range(1.5f, 6f), Tooltip("Height of the tunnel (m). The truck must not fit, the buggy must.")]
        private float _tunnelHeight = 2.6f;

        [SerializeField, Tooltip("Sideways position of the lever plate (m).")]
        private float _leverX = 9f;

        [SerializeField, Min(0f), Tooltip("Distance of the lever plate behind the wall's back face (m).")]
        private float _leverDistance = 6f;

        [SerializeField, Range(1f, 5f), Tooltip("Radius of the lever plate (m).")]
        private float _leverRadius = 2.2f;

        [SerializeField, Tooltip("The gate works: the buggy's lever opens it. Off, it is a leaf that stands shut or a gap, as the course is solved or not.")]
        private bool _working = true;

        public bool Working => _working;
        public override StationKind Kind => StationKind.GateTunnel;
        public float WallZ => _wallZ;
        public float WallThickness => _wallThickness;
        public float WallHeight => _wallHeight;
        public float GateWidth => _gateWidth;
        public float GateHeight => _gateHeight;
        public float TunnelX => _tunnelX;
        public float TunnelWidth => _tunnelWidth;
        public float TunnelHeight => _tunnelHeight;
        public float LeverX => _leverX;
        public float LeverDistance => _leverDistance;
        public float LeverRadius => _leverRadius;
    }
}
