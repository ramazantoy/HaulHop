using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>One decoration in world space.</summary>
    public readonly struct DecorPlacement
    {
        public DecorPlacement(int rule, int variant, Vector3 position, Quaternion rotation, float size)
        {
            Rule = rule;
            Variant = variant;
            Position = position;
            Rotation = rotation;
            Size = size;
        }

        /// <summary>Index of the rule that placed it.</summary>
        public int Rule { get; }

        /// <summary>A non-negative number choosing between the rule's shapes.</summary>
        public int Variant { get; }

        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
        public float Size { get; }
    }
}
