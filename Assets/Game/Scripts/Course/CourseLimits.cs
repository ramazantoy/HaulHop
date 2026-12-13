using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>What the vehicles can drive, as measured: the course rules hold the road against these.</summary>
    [Serializable]
    public sealed class CourseLimits
    {
        [SerializeField, Range(0.05f, 0.3f), Tooltip("Steepest the road may climb or fall (height per metre).")]
        private float _maxGrade = 0.15f;

        [SerializeField, Range(0.1f, 1.5f), Tooltip("Highest step a vehicle drives up, as a share of its wheel radius.")]
        private float _stepPerWheelRadius = 0.9f;

        [SerializeField, Min(0f), Tooltip("Narrowest the road may be (m).")]
        private float _minRoadWidth = 10f;

        [SerializeField, Min(0f), Tooltip("Narrowest a ledge may be (m).")]
        private float _minLedgeWidth = 7f;

        [SerializeField, Min(0f), Tooltip("Lowest drop from the road to the basin beside an open edge (m).")]
        private float _minOpenDrop = 3f;

        [SerializeField, Min(0f), Tooltip("Widest gap the buggy jumps with nitro (m).")]
        private float _maxJumpGap = 18f;

        [SerializeField, Min(0f), Tooltip("Shortest road past a jumped gap to land and brake on (m).")]
        private float _minJumpLanding = 20f;

        [SerializeField, Min(0f), Tooltip("Highest ledge the crane sets the buggy on (m); measured, the crane reaches 3 m.")]
        private float _maxCraneLift = 3f;

        [SerializeField, Min(0f), Tooltip("Lowest ledge the buggy cannot jump onto (m): its jump lifts it 2.5 m, and half a metre to spare.")]
        private float _minUnjumpable = 3f;

        public float MaxGrade => _maxGrade;
        public float MaxCraneLift => _maxCraneLift;
        public float MinUnjumpable => _minUnjumpable;
        public float MaxJumpGap => _maxJumpGap;
        public float MinJumpLanding => _minJumpLanding;
        public float MinRoadWidth => _minRoadWidth;
        public float MinLedgeWidth => _minLedgeWidth;
        public float MinOpenDrop => _minOpenDrop;

        /// <summary>The highest step this vehicle drives up (m).</summary>
        public float MaxStep(VehicleBox vehicle) => _stepPerWheelRadius * vehicle.wheelRadius;
    }
}
