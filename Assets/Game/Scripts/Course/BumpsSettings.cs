using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Warm-up: a bumpy road where the players feel the weight and speed difference of the two vehicles.</summary>
    [Serializable]
    public sealed class BumpsSettings : StationSettings
    {
        [SerializeField, Range(1, 12), Tooltip("Number of bumps.")]
        private int _bumpCount = 5;

        [SerializeField, Range(0.1f, 2f), Tooltip("Height of a bump (m).")]
        private float _bumpHeight = 0.7f;

        [SerializeField, Range(4f, 20f), Tooltip("Distance between two bumps (m).")]
        private float _bumpSpacing = 9f;

        [SerializeField, Range(1.5f, 8f), Tooltip("Run of one side of a bump (m).")]
        private float _bumpRun = 3f;

        public override StationKind Kind => StationKind.Bumps;
        public int BumpCount => _bumpCount;
        public float BumpHeight => _bumpHeight;
        public float BumpSpacing => _bumpSpacing;
        public float BumpRun => _bumpRun;
    }
}
