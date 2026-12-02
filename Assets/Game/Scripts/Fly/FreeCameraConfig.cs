using UnityEngine;

namespace HaulHop.Fly
{
    /// <summary>How the free camera moves and turns.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Free Camera", fileName = "FreeCameraConfig")]
    public sealed class FreeCameraConfig : ScriptableObject
    {
        [SerializeField, Min(1f), Tooltip("Flying speed (m/s).")]
        private float _moveSpeed = 30f;

        [SerializeField, Min(0.01f), Tooltip("Degrees turned per pixel of mouse movement.")]
        private float _mouseDegreesPerPixel = 0.1f;

        [SerializeField, Min(1f), Tooltip("Degrees per second at full right stick.")]
        private float _stickDegreesPerSecond = 140f;

        [SerializeField, Range(10f, 89f), Tooltip("How far the camera may look up or down (degrees).")]
        private float _pitchLimit = 85f;

        public float MoveSpeed => _moveSpeed;
        public float MouseDegreesPerPixel => _mouseDegreesPerPixel;
        public float StickDegreesPerSecond => _stickDegreesPerSecond;
        public float PitchLimit => _pitchLimit;
    }
}
