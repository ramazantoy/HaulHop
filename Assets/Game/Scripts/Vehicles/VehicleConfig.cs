using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Everything that makes one vehicle drive the way it does: body, wheels, suspension, drivetrain, steering, the
    /// WheelColliders' tyre curves and the chase camera.
    /// </summary>
    [CreateAssetMenu(menuName = "HaulHop/Vehicle", fileName = "Vehicle")]
    public sealed class VehicleConfig : ScriptableObject
    {
        [Header("Body")]
        [SerializeField, Min(1f), Tooltip("Mass (kg).")]
        private float _mass = 1000f;

        [SerializeField, Tooltip("Centre of mass in body space. Lower is harder to roll over.")]
        private Vector3 _centerOfMass = Vector3.zero;

        [SerializeField, Tooltip("The body's box collider in body space: centre.")]
        private Vector3 _colliderCenter = new Vector3(0f, 0.8f, 0f);

        [SerializeField, Tooltip("The body's box collider: size (m).")]
        private Vector3 _colliderSize = new Vector3(2f, 1f, 4f);

        [SerializeField, Min(0f), Tooltip("Bevel on the collider's bottom edges (m), so the body slides over an edge instead of catching on it.")]
        private float _chamfer = 0.3f;

        [SerializeField, Min(0f), Tooltip("Friction of the body and wheel bumpers. Low, so they slide along walls and over edges.")]
        private float _shellFriction = 0.1f;

        [Header("Wheels")]
        [SerializeField, Tooltip("The wheels, in the order of the wheel visuals.")]
        private WheelSpot[] _wheels =
        {
            new WheelSpot(new Vector3(-1f, 0f, 1.3f), true, false, false),
            new WheelSpot(new Vector3(1f, 0f, 1.3f), true, false, false),
            new WheelSpot(new Vector3(-1f, 0f, -1.3f), false, true, true),
            new WheelSpot(new Vector3(1f, 0f, -1.3f), false, true, true),
        };

        [SerializeField, Min(0.05f), Tooltip("Wheel radius (m).")]
        private float _wheelRadius = 0.45f;

        [SerializeField, Min(0.05f), Tooltip("Wheel width (m), for the visual.")]
        private float _wheelWidth = 0.4f;

        [SerializeField, Range(0f, 1f), Tooltip("Radius of the sphere at the top of each wheel's suspension, as a share of the wheel radius. It stops the wheel going into walls and rolls it up low steps; 0 for none.")]
        private float _bumperShare = 0.9f;

        [Header("Suspension")]
        [SerializeField, Min(0.05f), Tooltip("Suspension travel (m).")]
        private float _travel = 0.4f;

        [SerializeField, Min(0f), Tooltip("Spring stiffness per wheel (N/m).")]
        private float _spring = 20000f;

        [SerializeField, Min(0f), Tooltip("Damping per wheel (N per m/s).")]
        private float _damper = 2000f;

        [SerializeField, Min(0f), Tooltip("Anti-roll per axle: force per metre of left/right compression difference (N/m).")]
        private float _antiRoll = 8000f;

        [Header("Drive")]
        [SerializeField, Min(0f), Tooltip("Engine force at standstill, all driven wheels together (N).")]
        private float _driveForce = 6000f;

        [SerializeField, Min(0.1f), Tooltip("Top speed forward (m/s).")]
        private float _maxSpeed = 20f;

        [SerializeField, Min(0.1f), Tooltip("Top speed in reverse (m/s).")]
        private float _maxReverseSpeed = 6f;

        [SerializeField, Min(0f), Tooltip("Brake force, all wheels together (N).")]
        private float _brakeForce = 9000f;

        [SerializeField, Min(0f), Tooltip("Rolling resistance when coasting, all wheels together (N).")]
        private float _rollingResistance = 400f;

        [Header("Traction control")]
        [SerializeField, Min(0f), Tooltip("Forward slip a driven wheel may reach before the engine is cut. Keep it under the forward friction's extremum slip.")]
        private float _tractionSlip = 0.3f;

        [SerializeField, Min(0f), Tooltip("Speed the wheel's surface must outrun the ground by (m/s) before its slip counts: at a crawl the slip ratio is noise and cutting on it stalls hill starts.")]
        private float _tractionMinOverrun = 1f;

        [SerializeField, Min(0f), Tooltip("Engine share cut per second per unit of slip over the target. 0 turns traction control off.")]
        private float _tractionCut = 20f;

        [SerializeField, Min(0f), Tooltip("Engine share given back per second once the wheel grips.")]
        private float _tractionRecover = 2f;

        [Header("Steering")]
        [SerializeField, Range(1f, 60f), Tooltip("Steering angle at standstill (degrees).")]
        private float _steerAngle = 32f;

        [SerializeField, Range(0f, 60f), Tooltip("Steering angle at top speed (degrees).")]
        private float _steerAngleAtMaxSpeed = 12f;

        [SerializeField, Min(1f), Tooltip("How fast the wheels turn towards the asked angle (degrees/s).")]
        private float _steerSpeed = 120f;

        [Header("Tyres (WheelCollider)")]
        [SerializeField, Range(0f, 1f), Tooltip("Sideways friction stiffness of the handbrake wheels while the handbrake is on, as a share.")]
        private float _handbrakeSideGrip = 0.35f;

        [SerializeField, Min(1f), Tooltip("WheelCollider mass (kg).")]
        private float _wheelMass = 40f;

        [SerializeField, Range(0f, 1f), Tooltip("WheelCollider spring target position (0 = fully extended, 1 = fully compressed).")]
        private float _targetPosition = 0.5f;

        [SerializeField, Tooltip("WheelCollider force application point above the wheel base (m). Higher rolls less.")]
        private float _forceAppPointDistance = 0.2f;

        [SerializeField, Tooltip("WheelCollider friction along the wheel.")]
        private WheelFriction _forwardFriction = new WheelFriction(0.4f, 1f, 0.8f, 0.5f, 1f);

        [SerializeField, Tooltip("WheelCollider friction across the wheel.")]
        private WheelFriction _sidewaysFriction = new WheelFriction(0.2f, 1f, 0.5f, 0.75f, 1f);

        [Header("Chase camera")]
        [SerializeField, Min(1f), Tooltip("How far behind the vehicle the chase camera sits (m).")]
        private float _cameraDistance = 9f;

        [SerializeField, Min(0f), Tooltip("Height above the vehicle origin the chase camera looks at (m).")]
        private float _cameraLookHeight = 1.5f;

        public float Mass => _mass;
        public float CameraDistance => _cameraDistance;
        public float CameraLookHeight => _cameraLookHeight;
        public Vector3 CenterOfMass => _centerOfMass;
        public Vector3 ColliderCenter => _colliderCenter;
        public Vector3 ColliderSize => _colliderSize;
        public float Chamfer => _chamfer;
        public float ShellFriction => _shellFriction;
        public float BumperShare => _bumperShare;
        public WheelSpot[] Wheels => _wheels;
        public float WheelRadius => _wheelRadius;
        public float WheelWidth => _wheelWidth;
        public float Travel => _travel;
        public float Spring => _spring;
        public float Damper => _damper;
        public float AntiRoll => _antiRoll;
        public float DriveForce => _driveForce;
        public float MaxSpeed => _maxSpeed;
        public float MaxReverseSpeed => _maxReverseSpeed;
        public float BrakeForce => _brakeForce;
        public float RollingResistance => _rollingResistance;
        public float SteerAngle => _steerAngle;
        public float SteerAngleAtMaxSpeed => _steerAngleAtMaxSpeed;
        public float SteerSpeed => _steerSpeed;
        public float TractionSlip => _tractionSlip;
        public float TractionMinOverrun => _tractionMinOverrun;
        public float TractionCut => _tractionCut;
        public float TractionRecover => _tractionRecover;
        public float HandbrakeSideGrip => _handbrakeSideGrip;
        public float WheelMass => _wheelMass;
        public float TargetPosition => _targetPosition;
        public float ForceAppPointDistance => _forceAppPointDistance;
        public WheelFriction ForwardFriction => _forwardFriction;
        public WheelFriction SidewaysFriction => _sidewaysFriction;
    }
}
