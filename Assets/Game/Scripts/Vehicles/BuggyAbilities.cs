using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>Applies the buggy's jump, nitro and air control to its body. Works the same with either wheel backend.</summary>
    public sealed class BuggyAbilities
    {
        private readonly BuggyAbilitiesConfig _config;
        private readonly JumpCharge _jump;
        private readonly NitroTank _nitro;
        private float _airTime;

        public BuggyAbilities(BuggyAbilitiesConfig config)
        {
            _config = config;
            _jump = new JumpCharge(config.JumpCooldown, config.JumpMinGroundedWheels);
            _nitro = new NitroTank(config.NitroDuration, config.NitroRefill, config.NitroRefillDelay, config.NitroMinToStart);
        }

        public float Nitro => _nitro.Amount;
        public bool Boosting => _nitro.Boosting;

        /// <summary>Jumps made, counted with <see cref="FeelCounter"/>.</summary>
        public int JumpCount { get; private set; }

        public void Step(Rigidbody body, in VehicleControls controls, bool jumpPressed, int groundedWheels, float forwardSpeed, float maxSpeed,
            bool carried, float deltaTime)
        {
            var transform = body.transform;
            _jump.Tick(deltaTime);
            if (carried)
            {
                // Hanging from the crane: no jump, boost or air control to fight it with. The tank still refills.
                _nitro.Tick(false, deltaTime);
                _airTime = 0f;
                return;
            }
            if (jumpPressed && _jump.TryJump(groundedWheels))
            {
                body.AddForce(transform.up * _config.JumpSpeed, ForceMode.VelocityChange);
                JumpCount = FeelCounter.Next(JumpCount);
            }

            if (_nitro.Tick(controls.Nitro, deltaTime) && forwardSpeed < maxSpeed + _config.NitroExtraSpeed)
                body.AddForce(transform.forward * _config.NitroForce);

            _airTime = groundedWheels == 0 ? _airTime + deltaTime : 0f;
            if (_airTime < _config.AirDelay) return;
            var spin = transform.InverseTransformDirection(body.angularVelocity);
            var acceleration = AirControl.Acceleration(controls.Throttle, controls.Steer, spin, _config.AirPitchRate, _config.AirYawRate,
                _config.AirResponse);
            body.AddRelativeTorque(acceleration, ForceMode.Acceleration);
        }
    }
}
