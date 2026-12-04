using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Where and how densely one kind of decoration is strewn along the road. Distances are measured from the road's edge.</summary>
    [Serializable]
    public struct DecorRule
    {
        [Tooltip("Average distance between two along one side of the road (m).")]
        public float Spacing;

        [Tooltip("Nearest the middle of one may sit, from the road edge (m); negative is on the road.")]
        public float OffsetMin;

        [Tooltip("Furthest the middle of one may sit, from the road edge (m).")]
        public float OffsetMax;

        [Tooltip("Smallest size (m).")]
        public float SizeMin;

        [Tooltip("Largest size (m); small ones are more common.")]
        public float SizeMax;

        [Tooltip("How far into the road one may reach (m). The decoration has no colliders.")]
        public float Intrusion;

        [Tooltip("How deep it is buried, as a share of its size.")]
        public float Sink;

        public DecorRule(float spacing, float offsetMin, float offsetMax, float sizeMin, float sizeMax, float intrusion, float sink)
        {
            Spacing = spacing;
            OffsetMin = offsetMin;
            OffsetMax = offsetMax;
            SizeMin = sizeMin;
            SizeMax = sizeMax;
            Intrusion = intrusion;
            Sink = sink;
        }
    }
}
