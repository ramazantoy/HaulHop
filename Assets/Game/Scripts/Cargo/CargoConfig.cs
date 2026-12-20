using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>The numbers of the things the crane carries from place to place.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Cargo")]
    public sealed class CargoConfig : ScriptableObject
    {
        [SerializeField, Range(20f, 2000f), Tooltip("Mass of a plank (kg).")]
        private float _plankMass = 250f;

        [SerializeField, Range(20f, 2000f), Tooltip("Mass of the seesaw's crate (kg).")]
        private float _crateMass = 300f;

        [SerializeField, Range(0f, 2f), Tooltip("Slows a plank's turning.")]
        private float _plankAngularDamping = 0.5f;

        [SerializeField, Range(1f, 30f), Tooltip("Cargo this far below its home has fallen off and goes back (m).")]
        private float _fallDepth = 8f;

        [Header("Seating")]
        [SerializeField, Range(0.5f, 5f), Tooltip("A plank let go of this near its seat along its length is taken into it (m).")]
        private float _captureAlong = 5f;

        [SerializeField, Range(0.2f, 3f), Tooltip("The same across the plank (m).")]
        private float _captureAcross = 1.5f;

        [SerializeField, Range(5f, 60f), Tooltip("And off the seat's heading (degrees).")]
        private float _captureYaw = 30f;

        [SerializeField, Range(0.5f, 10f), Tooltip("How fast a taken plank slides into its seat (m/s).")]
        private float _slideSpeed = 3f;

        [SerializeField, Tooltip("The colour of an empty seat's frame.")]
        private Color _seatColor = new Color(0.95f, 0.92f, 0.85f);

        [SerializeField, Tooltip("The frame's colour while letting go would seat the plank.")]
        private Color _readyColor = new Color(0.35f, 0.95f, 0.35f);

        public SeatCapture Capture => new SeatCapture(_captureAlong, _captureAcross, _captureYaw);
        public float SlideSpeed => _slideSpeed;
        public Color SeatColor => _seatColor;
        public Color ReadyColor => _readyColor;
        public float PlankMass => _plankMass;
        public float CrateMass => _crateMass;
        public float PlankAngularDamping => _plankAngularDamping;
        public float FallDepth => _fallDepth;
    }
}
