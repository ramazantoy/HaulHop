using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The cross section of one stretch of the course: how wide the road is and what stands beside it.</summary>
    [Serializable]
    public sealed class RoadProfile
    {
        [SerializeField, Range(6f, 80f), Tooltip("Width of the road (m): narrow in a passage, wide in a square.")]
        private float _width = 26f;

        [SerializeField, Tooltip("The side without a canyon wall, where the ground drops to the basin.")]
        private RoadSide _openSide = RoadSide.None;

        [SerializeField, Tooltip("The side with a raised ledge between the road and the wall.")]
        private RoadSide _ledgeSide = RoadSide.None;

        [SerializeField, Range(2f, 20f), Tooltip("Width of the ledge (m).")]
        private float _ledgeWidth = 8f;

        public float Width => _width;
        public float HalfWidth => _width * 0.5f;
        public RoadSide OpenSide => _openSide;
        public RoadSide LedgeSide => _ledgeSide;
        public float LedgeWidth => _ledgeWidth;

        public RoadProfile() { }

        public RoadProfile(float width, RoadSide openSide = RoadSide.None, RoadSide ledgeSide = RoadSide.None, float ledgeWidth = 8f)
        {
            _width = width;
            _openSide = openSide;
            _ledgeSide = ledgeSide;
            _ledgeWidth = ledgeWidth;
        }

        /// <summary>What stands beside the road on this side.</summary>
        internal RoadEdge Edge(RoadSide side) => new RoadEdge(_ledgeSide == side ? _ledgeWidth : 0f, _openSide == side ? 1f : 0f);
    }
}
