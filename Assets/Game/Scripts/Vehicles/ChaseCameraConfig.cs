using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>How the chase camera follows a vehicle. The distance and look height come from the vehicle's config.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Chase Camera", fileName = "ChaseCamera")]
    public sealed class ChaseCameraConfig : ScriptableObject
    {
        [SerializeField, Range(-10f, 60f), Tooltip("Pitch when the player is not looking around (degrees).")]
        private float _pitch = 14f;

        [SerializeField, Range(-30f, 0f), Tooltip("Lowest pitch when looking around (degrees).")]
        private float _minPitch = -10f;

        [SerializeField, Range(0f, 85f), Tooltip("Highest pitch when looking around (degrees).")]
        private float _maxPitch = 60f;

        [SerializeField, Min(0f), Tooltip("How quickly the camera turns behind the vehicle (1/s).")]
        private float _yawSharpness = 5f;

        [SerializeField, Min(0f), Tooltip("How quickly the camera catches up with its place (1/s).")]
        private float _followSharpness = 10f;

        [SerializeField, Min(0.01f), Tooltip("Degrees turned per pixel of mouse movement.")]
        private float _mouseDegreesPerPixel = 0.15f;

        [SerializeField, Min(1f), Tooltip("Degrees per second at full right stick.")]
        private float _stickDegreesPerSecond = 160f;

        [SerializeField, Min(0f), Tooltip("Looking around returns behind the vehicle after this long without input (s).")]
        private float _returnDelay = 1.5f;

        [SerializeField, Min(0f), Tooltip("How quickly it returns (1/s).")]
        private float _returnSharpness = 2.5f;

        [SerializeField, Min(0.05f), Tooltip("Radius kept clear between the camera and walls (m).")]
        private float _collisionRadius = 0.35f;

        [SerializeField, Min(0.5f), Tooltip("The camera never comes closer than this (m).")]
        private float _minDistance = 2f;

        public float Pitch => _pitch;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public float YawSharpness => _yawSharpness;
        public float FollowSharpness => _followSharpness;
        public float MouseDegreesPerPixel => _mouseDegreesPerPixel;
        public float StickDegreesPerSecond => _stickDegreesPerSecond;
        public float ReturnDelay => _returnDelay;
        public float ReturnSharpness => _returnSharpness;
        public float CollisionRadius => _collisionRadius;
        public float MinDistance => _minDistance;
    }
}
