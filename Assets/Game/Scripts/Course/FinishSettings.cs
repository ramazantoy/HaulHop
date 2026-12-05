using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Summit: each vehicle parks on its own plate at the same time, the heavy one for the truck, the light one for the buggy.</summary>
    [Serializable]
    public sealed class FinishSettings : StationSettings
    {
        [SerializeField, Min(6f), Tooltip("Where the plates are along the station (m).")]
        private float _plateZ = 24f;

        [SerializeField, Tooltip("Sideways position of the truck's plate (m).")]
        private float _truckPlateX = -6f;

        [SerializeField, Range(1f, 6f), Tooltip("Radius of the truck's plate (m).")]
        private float _truckPlateRadius = 3.6f;

        [SerializeField, Tooltip("Sideways position of the buggy's plate (m).")]
        private float _buggyPlateX = 6f;

        [SerializeField, Range(1f, 6f), Tooltip("Radius of the buggy's plate (m).")]
        private float _buggyPlateRadius = 2.4f;

        [SerializeField, Range(6f, 20f), Tooltip("Height of the wall that closes the road (m).")]
        private float _endWallHeight = 14f;

        public FinishSettings() { }

        internal FinishSettings(float plateZ) => _plateZ = plateZ;

        public override StationKind Kind => StationKind.Finish;
        public override bool Finishes => true;
        public float PlateZ => _plateZ;
        public float TruckPlateX => _truckPlateX;
        public float TruckPlateRadius => _truckPlateRadius;
        public float BuggyPlateX => _buggyPlateX;
        public float BuggyPlateRadius => _buggyPlateRadius;
        public float EndWallHeight => _endWallHeight;
    }
}
