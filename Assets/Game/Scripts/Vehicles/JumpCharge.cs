using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>The buggy's jump: only with enough wheels on the ground, then not again until the cooldown ends.</summary>
    public sealed class JumpCharge
    {
        private readonly float _cooldown;
        private readonly int _minGroundedWheels;
        private float _remaining;

        public JumpCharge(float cooldown, int minGroundedWheels)
        {
            _cooldown = cooldown;
            _minGroundedWheels = minGroundedWheels;
        }

        /// <summary>Seconds until the next jump is allowed.</summary>
        public float Remaining => _remaining;

        public void Tick(float deltaTime) => _remaining = Mathf.Max(0f, _remaining - deltaTime);

        /// <summary>True when the jump happens; starts the cooldown.</summary>
        public bool TryJump(int groundedWheels)
        {
            if (_remaining > 0f || groundedWheels < _minGroundedWheels) return false;
            _remaining = _cooldown;
            return true;
        }
    }
}
