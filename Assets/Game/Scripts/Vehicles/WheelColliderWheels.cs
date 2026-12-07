using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// The vehicle's wheels: a WheelCollider per wheel spot, made when the vehicle wakes, fed from the drivetrain, with an
    /// anti-roll bar per axle. Chosen over our own raycast wheels in the vehicle lab: its slip curves feel natural.
    /// A WheelCollider only casts a ray down, so it would pass through a wall or a step's face; a bumper sphere at the top of
    /// each suspension stops it and rolls it up steps lower than the wheel centre.
    /// </summary>
    public sealed class WheelColliderWheels
    {
        /// <summary>Below this speed (m/s) the colliders take more substeps.</summary>
        private const float SubstepSpeed = 5f;
        private const int SubstepsBelow = 12;
        private const int SubstepsAbove = 15;

        private readonly Rigidbody _body;
        private readonly VehicleConfig _config;
        private readonly Transform[] _visuals;
        private readonly WheelCollider[] _wheels;
        private readonly List<Vector2Int> _axles;
        private readonly int _drivenCount;
        private readonly float[] _traction;

        public WheelColliderWheels(Rigidbody body, VehicleConfig config, Transform[] visuals, PhysicsMaterial shell)
        {
            _body = body;
            _config = config;
            _visuals = visuals;
            _axles = AntiRoll.Axles(config.Wheels);
            _wheels = new WheelCollider[config.Wheels.Length];
            _traction = new float[_wheels.Length];
            _drivenCount = 0;
            for (var i = 0; i < _wheels.Length; i++)
            {
                var spot = config.Wheels[i];
                if (spot.Driven) _drivenCount++;
                _traction[i] = 1f;
                AddBumper(body.transform, spot.Position, config.WheelRadius * config.BumperShare, shell, i);
                var host = new GameObject("WheelCollider " + i);
                host.transform.SetParent(body.transform, false);
                // The collider's centre is the top of the suspension: it hangs the wheel the travel below.
                host.transform.localPosition = spot.Position;
                var wheel = host.AddComponent<WheelCollider>();
                wheel.radius = config.WheelRadius;
                wheel.suspensionDistance = config.Travel;
                wheel.mass = config.WheelMass;
                wheel.wheelDampingRate = 0.25f;
                wheel.forceAppPointDistance = config.ForceAppPointDistance;
                wheel.suspensionSpring = new JointSpring
                {
                    spring = config.Spring,
                    damper = config.Damper,
                    targetPosition = config.TargetPosition,
                };
                wheel.forwardFriction = config.ForwardFriction.ToCurve();
                wheel.sidewaysFriction = config.SidewaysFriction.ToCurve();
                _wheels[i] = wheel;
            }
            _wheels[0].ConfigureVehicleSubsteps(SubstepSpeed, SubstepsBelow, SubstepsAbove);
        }

        public int GroundedCount { get; private set; }

        public WheelState State(int wheel)
        {
            var collider = _wheels[wheel];
            if (!collider.GetGroundHit(out var hit)) return new WheelState(false, 0f, 0f, 0f, 0f);
            return new WheelState(true, Compression(collider, hit), hit.forwardSlip, hit.sidewaysSlip, hit.force);
        }

        public void Step(in WheelCommand command, float deltaTime)
        {
            var spots = _config.Wheels;
            var count = _wheels.Length;
            var radius = _config.WheelRadius;
            var sideways = _config.SidewaysFriction.ToCurve();
            var handbrakeSideways = sideways;
            handbrakeSideways.stiffness *= _config.HandbrakeSideGrip;

            GroundedCount = 0;
            for (var i = 0; i < count; i++)
            {
                var wheel = _wheels[i];
                var spot = spots[i];
                var locked = command.Park || (command.Handbrake && spot.Handbrake);
                wheel.steerAngle = spot.Steers ? command.SteerAngle : 0f;
                wheel.motorTorque = spot.Driven && _drivenCount > 0 ? command.Drive / _drivenCount * radius * Traction(i, wheel, command.Drive, deltaTime) : 0f;
                var brake = locked ? _config.BrakeForce : command.Brake / count + command.Rolling / count;
                wheel.brakeTorque = brake * radius;
                wheel.sidewaysFriction = command.Handbrake && spot.Handbrake ? handbrakeSideways : sideways;
                if (wheel.isGrounded) GroundedCount++;
            }

            var up = _body.transform.up;
            foreach (var axle in _axles)
            {
                var left = _wheels[axle.x];
                var right = _wheels[axle.y];
                var leftGrounded = left.GetGroundHit(out var leftHit);
                var rightGrounded = right.GetGroundHit(out var rightHit);
                var leftCompression = leftGrounded ? Compression(left, leftHit) * _config.Travel : 0f;
                var rightCompression = rightGrounded ? Compression(right, rightHit) * _config.Travel : 0f;
                var force = AntiRoll.Force(leftCompression, rightCompression, _config.AntiRoll);
                if (leftGrounded) _body.AddForceAtPosition(up * force, left.transform.position);
                if (rightGrounded) _body.AddForceAtPosition(-up * force, right.transform.position);
            }
        }

        /// <summary>Takes the WheelColliders out of the simulation.</summary>
        public void Disable()
        {
            foreach (var wheel in _wheels) wheel.enabled = false;
            GroundedCount = 0;
        }

        public void UpdateVisuals()
        {
            if (_visuals == null) return;
            for (var i = 0; i < _wheels.Length && i < _visuals.Length; i++)
            {
                _wheels[i].GetWorldPose(out var position, out var rotation);
                _visuals[i].SetPositionAndRotation(position, rotation);
            }
        }

        /// <summary>
        /// The bumper sphere sits at the top of the suspension, inside the wheel: it stays clear of flat ground even fully
        /// compressed, and the wheel's own ray ignores it (same rigidbody).
        /// </summary>
        private static void AddBumper(Transform body, Vector3 position, float radius, PhysicsMaterial shell, int index)
        {
            if (radius <= 0f) return;
            var host = new GameObject("Bumper " + index);
            host.transform.SetParent(body, false);
            host.transform.localPosition = position;
            var sphere = host.AddComponent<SphereCollider>();
            sphere.radius = radius;
            sphere.sharedMaterial = shell;
        }

        /// <summary>This driven wheel's share of the engine after traction control.</summary>
        private float Traction(int index, WheelCollider wheel, float drive, float deltaTime)
        {
            var slip = 0f;
            var overrun = 0f;
            if (wheel.GetGroundHit(out var hit))
            {
                slip = hit.forwardSlip;
                var surface = wheel.rotationSpeed * Mathf.Deg2Rad * wheel.radius;
                overrun = surface - Vector3.Dot(_body.GetPointVelocity(hit.point), hit.forwardDir);
            }
            _traction[index] = TractionControl.Step(_traction[index], slip, overrun, drive, _config.TractionSlip,
                _config.TractionMinOverrun, _config.TractionCut, _config.TractionRecover, deltaTime);
            return _traction[index];
        }

        /// <summary>0 (fully extended) to 1 (fully compressed), from where the wheel touches.</summary>
        private static float Compression(WheelCollider wheel, WheelHit hit)
        {
            var drop = -wheel.transform.InverseTransformPoint(hit.point).y - wheel.radius;
            return 1f - Mathf.Clamp01(drop / wheel.suspensionDistance);
        }
    }
}
