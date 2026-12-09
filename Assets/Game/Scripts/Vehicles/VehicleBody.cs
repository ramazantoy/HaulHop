using System;
using AF.Core;
using HaulHop.Network;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// A drivable vehicle: takes the driver's controls, runs the drivetrain and steering, and hands the result to its
    /// WheelColliders. The buggy also gets its abilities. The body's mass and collider come from the config when it wakes.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleBody : MonoBehaviour
    {
        /// <summary>A proxy that moves this far in a frame was placed, not rolled (m).</summary>
        private const float Jump = 3f;

        /// <summary>A proxy's speed follows the measured one at this rate per second.</summary>
        private const float ProxySpeedRate = 8f;

        [SerializeField, Required, Tooltip("How this vehicle drives.")]
        private VehicleConfig _config;

        [SerializeField, Tooltip("Jump, nitro and air control. Empty for a vehicle without them.")]
        private BuggyAbilitiesConfig _abilities;

        [SerializeField, Required, Tooltip("The vehicle's rigidbody.")]
        private Rigidbody _body;

        [SerializeField, Required, Tooltip("The body's convex collider; its shape (a box with bevelled bottom edges) comes from the config.")]
        private MeshCollider _collider;

        [SerializeField, Tooltip("The wheel visuals, in the order of the config's wheels.")]
        private Transform[] _wheelVisuals;

        [SerializeField, Tooltip("Name shown in the debug display.")]
        private string _displayName = "Vehicle";

        private WheelColliderWheels _wheels;
        private BuggyAbilities _buggy;
        private VehicleControls _controls = VehicleControls.Parked;
        private bool _jumpPending;
        private float _steer;
        private float _rpm;
        private float _lastImpact;
        private float _lastLanding;
        private float _fallSpeed;
        private int _landingCount;
        private int _impactCount;
        private Pose _spawn;
        private float[] _shownCompression;
        private Vector3 _lastShown;
        private float _roll;
        private ulong _shownFeel;
        private float _proxySpeed;
        private float _localThrottle;
        private bool _hasLocalThrottle;

        public string DisplayName => _displayName;
        public VehicleConfig Config => _config;
        public Rigidbody Body => _body;
        public int WheelCount => _config.Wheels.Length;

        /// <summary>Held off the ground by something else: the buggy's abilities are off.</summary>
        public bool Carried { get; set; }

        /// <summary>Shown from another machine's physics: nothing here is simulated.</summary>
        public bool IsProxy => _shownCompression != null;

        /// <summary>The steered wheels' angle (degrees).</summary>
        public float SteerAngle => _steer;

        /// <summary>The vehicle was put somewhere else, at rest.</summary>
        public event Action Placed;

        public VehicleTelemetry Telemetry => new VehicleTelemetry(
            ForwardSpeed, _rpm, _controls.Throttle, _steer, _wheels?.GroundedCount ?? 0, _lastImpact, _lastLanding,
            _buggy?.Nitro ?? -1f, _buggy?.Boosting ?? false);

        /// <summary>What this vehicle's sounds and effects are driven by.</summary>
        public VehicleFeel Feel
        {
            get
            {
                if (IsProxy) return ProxyFeel();
                var grounded = 0u;
                var slip = 0f;
                for (var i = 0; i < WheelCount; i++)
                {
                    var wheel = _wheels.State(i);
                    if (!wheel.Grounded) continue;
                    grounded |= 1u << i;
                    slip = Mathf.Max(slip, Mathf.Abs(wheel.ForwardSlip), Mathf.Abs(wheel.SideSlip));
                }
                return new VehicleFeel(ForwardSpeed, _controls.Throttle, _rpm, Mathf.Clamp01(slip), grounded, _buggy?.Boosting ?? false,
                    _buggy?.Nitro ?? -1f, _controls.Park, _buggy?.JumpCount ?? 0, _landingCount, _lastLanding, _impactCount, _lastImpact);
            }
        }

        /// <summary>A proxy's feel: what the host sent, with the speed from how this body moves and the engine speed from both.</summary>
        private VehicleFeel ProxyFeel()
        {
            var sent = FeelPacking.Unpack(_shownFeel, _proxySpeed, 0f);
            // The driver of this vehicle is on this machine: its engine answers the local throttle at once, not after a round trip.
            var throttle = _hasLocalThrottle && !sent.Parked ? _localThrottle : sent.Throttle;
            var rpm = Drivetrain.Compute(throttle, _proxySpeed, _config.DriveForce, _config.MaxSpeed, _config.MaxReverseSpeed, _config.BrakeForce,
                _config.RollingResistance).Rpm;
            return sent.WithDrive(throttle, rpm);
        }

        private float ForwardSpeed => Vector3.Dot(_body.linearVelocity, transform.forward);

        public WheelState Wheel(int index) => _wheels.State(index);

        /// <summary>The driver's controls; they hold until the next call. A jump waits for the next physics step.</summary>
        public void Drive(in VehicleControls controls)
        {
            _controls = controls;
            if (controls.Jump) _jumpPending = true;
        }

        /// <summary>Puts the vehicle back where the scene started it, at rest.</summary>
        public void ResetToSpawn() => PlaceAt(_spawn);

        /// <summary>Puts the vehicle at this pose, at rest.</summary>
        public void PlaceAt(Pose pose)
        {
            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _body.position = pose.position;
            _body.rotation = pose.rotation;
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            _steer = 0f;
            Placed?.Invoke();
        }

        /// <summary>
        /// Stops simulating this vehicle for good: its body goes where its transform is put, and its wheels show what
        /// <see cref="ShowWheel"/> and <see cref="ShowSteer"/> say. Call once it is awake.
        /// </summary>
        public void BecomeProxy()
        {
            if (IsProxy) return;
            _shownCompression = new float[WheelCount];
            _lastShown = transform.position;
            _body.interpolation = RigidbodyInterpolation.None;
            _body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            _body.isKinematic = true;
            _wheels.Disable();
        }

        /// <summary>On a proxy: a wheel's suspension, 0 (hanging) to 1 (fully compressed).</summary>
        public void ShowWheel(int index, float compression) => _shownCompression[index] = compression;

        /// <summary>On a proxy: what the host's vehicle feels like (<see cref="FeelPacking"/>).</summary>
        public void ShowFeel(ulong packed) => _shownFeel = packed;

        /// <summary>On a proxy that this machine's player drives: the throttle just given, for the engine to follow without the round trip.</summary>
        public void ShowLocalThrottle(float throttle)
        {
            _localThrottle = throttle;
            _hasLocalThrottle = true;
        }

        /// <summary>On a proxy: nobody here drives it; its engine follows what the host sends.</summary>
        public void ClearLocalThrottle() => _hasLocalThrottle = false;

        /// <summary>On a proxy: the steered wheels' angle (degrees).</summary>
        public void ShowSteer(float angle) => _steer = angle;

        private void Awake()
        {
            _spawn = new Pose(transform.position, transform.rotation);
            _body.mass = _config.Mass;
            _body.automaticCenterOfMass = false;
            _body.centerOfMass = _config.CenterOfMass;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var shell = new PhysicsMaterial("Vehicle Shell")
            {
                dynamicFriction = _config.ShellFriction,
                staticFriction = _config.ShellFriction,
                frictionCombine = PhysicsMaterialCombine.Minimum,
            };
            _collider.convex = true;
            _collider.sharedMesh = ShellShape.Mesh(_config.ColliderCenter, _config.ColliderSize, _config.Chamfer);
            _collider.sharedMaterial = shell;
            if (_abilities != null) _buggy = new BuggyAbilities(_abilities);
            _wheels = new WheelColliderWheels(_body, _config, _wheelVisuals, shell);
        }

        private void FixedUpdate()
        {
            if (IsProxy) return;
            var dt = Time.fixedDeltaTime;
            var speed = ForwardSpeed;
            var drive = Drivetrain.Compute(_controls.Throttle, speed, _config.DriveForce, _config.MaxSpeed, _config.MaxReverseSpeed,
                _config.BrakeForce, _config.RollingResistance);
            _rpm = drive.Rpm;
            var target = Steering.TargetAngle(_controls.Steer, speed, _config.MaxSpeed, _config.SteerAngle, _config.SteerAngleAtMaxSpeed);
            _steer = Steering.Step(_steer, target, _config.SteerSpeed, dt);

            var wasAirborne = _wheels.GroundedCount == 0;
            _wheels.Step(new WheelCommand(_steer, drive.Drive, drive.Brake, drive.Rolling, _controls.Handbrake, _controls.Park), dt);
            var grounded = _wheels.GroundedCount;
            if (wasAirborne && grounded > 0)
            {
                _lastLanding = _fallSpeed;
                _landingCount = FeelCounter.Next(_landingCount);
            }
            _fallSpeed = Mathf.Max(0f, -_body.linearVelocity.y);

            _buggy?.Step(_body, _controls, _jumpPending, grounded, speed, _config.MaxSpeed, Carried, dt);
            _jumpPending = false;
        }

        private void Update()
        {
            if (IsProxy) ShowProxyWheels();
            else _wheels.UpdateVisuals();
        }

        private void ShowProxyWheels()
        {
            var position = transform.position;
            var travelled = Vector3.Dot(position - _lastShown, transform.forward);
            _lastShown = position;
            _proxySpeed = ProxySpeed.Next(_proxySpeed, travelled, Time.deltaTime, ProxySpeedRate, Jump);
            if (Mathf.Abs(travelled) < Jump) _roll = ProxyWheel.Roll(_roll, travelled, _config.WheelRadius);
            if (_wheelVisuals == null) return;
            var rotation = transform.rotation;
            for (var i = 0; i < _shownCompression.Length && i < _wheelVisuals.Length; i++)
            {
                var spot = _config.Wheels[i];
                var centre = ProxyWheel.Centre(spot.Position, _config.Travel, _shownCompression[i]);
                _wheelVisuals[i].SetPositionAndRotation(position + rotation * centre,
                    rotation * ProxyWheel.Rotation(spot.Steers ? _steer : 0f, _roll));
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            _lastImpact = collision.impulse.magnitude / _body.mass;
            _impactCount = FeelCounter.Next(_impactCount);
        }
    }
}
