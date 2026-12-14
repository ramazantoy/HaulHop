using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>The numbers of the things the crane carries from place to place.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Cargo")]
    public sealed class CargoConfig : ScriptableObject
    {
        [SerializeField, Range(20f, 2000f), Tooltip("Mass of a plank (kg).")]
        private float _plankMass = 250f;

        [SerializeField, Range(0f, 2f), Tooltip("Slows a plank's turning.")]
        private float _plankAngularDamping = 0.5f;

        [SerializeField, Range(1f, 30f), Tooltip("Cargo this far below its home has fallen off and goes back (m).")]
        private float _fallDepth = 8f;

        public float PlankMass => _plankMass;
        public float PlankAngularDamping => _plankAngularDamping;
        public float FallDepth => _fallDepth;
    }
}
