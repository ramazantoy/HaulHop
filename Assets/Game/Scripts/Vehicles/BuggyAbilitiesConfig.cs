using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>The buggy's jump, nitro and air control.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Buggy Abilities", fileName = "BuggyAbilities")]
    public sealed class BuggyAbilitiesConfig : ScriptableObject
    {
        [Header("Jump")]
        [SerializeField, Min(0f), Tooltip("Upward speed the jump adds (m/s).")]
        private float _jumpSpeed = 7f;

        [SerializeField, Min(0f), Tooltip("Time before the next jump (s).")]
        private float _jumpCooldown = 1f;

        [SerializeField, Range(1, 8), Tooltip("Wheels that must touch the ground to jump.")]
        private int _jumpMinGroundedWheels = 2;

        [Header("Nitro")]
        [SerializeField, Min(0f), Tooltip("Extra forward force while boosting (N).")]
        private float _nitroForce = 7000f;

        [SerializeField, Min(0f), Tooltip("How much the top speed rises while boosting (m/s).")]
        private float _nitroExtraSpeed = 8f;

        [SerializeField, Min(0.01f), Tooltip("A full tank lasts this long (s).")]
        private float _nitroDuration = 2.5f;

        [SerializeField, Min(0.01f), Tooltip("An empty tank refills in this long (s).")]
        private float _nitroRefill = 5f;

        [SerializeField, Min(0f), Tooltip("Refilling starts this long after the last boost (s).")]
        private float _nitroRefillDelay = 0.8f;

        [SerializeField, Range(0f, 1f), Tooltip("A boost can only start with at least this much in the tank.")]
        private float _nitroMinToStart = 0.2f;

        [Header("Air control")]
        [SerializeField, Min(0f), Tooltip("Pitch rate at full throttle input in the air (degrees/s).")]
        private float _airPitchRate = 150f;

        [SerializeField, Min(0f), Tooltip("Yaw rate at full steer input in the air (degrees/s).")]
        private float _airYawRate = 120f;

        [SerializeField, Min(0f), Tooltip("How quickly the spin follows the input (1/s).")]
        private float _airResponse = 6f;

        [SerializeField, Min(0f), Tooltip("Air control starts after this long off the ground (s).")]
        private float _airDelay = 0.1f;

        public float JumpSpeed => _jumpSpeed;
        public float JumpCooldown => _jumpCooldown;
        public int JumpMinGroundedWheels => _jumpMinGroundedWheels;
        public float NitroForce => _nitroForce;
        public float NitroExtraSpeed => _nitroExtraSpeed;
        public float NitroDuration => _nitroDuration;
        public float NitroRefill => _nitroRefill;
        public float NitroRefillDelay => _nitroRefillDelay;
        public float NitroMinToStart => _nitroMinToStart;
        public float AirPitchRate => _airPitchRate;
        public float AirYawRate => _airYawRate;
        public float AirResponse => _airResponse;
        public float AirDelay => _airDelay;
    }
}
