using AF.Core;
using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// The truck's crane. The magnet is a body of its own, hung from the boom's tip by a joint that only limits the distance
    /// (the cable), and it holds a load with a fixed joint. Two parts are kept apart: the simulation (state, joints, grip) and
    /// the view (turret and boom posed from the state).
    /// </summary>
    [RequireComponent(typeof(VehicleBody))]
    public sealed class TruckCrane : MonoBehaviour
    {
        private const int Candidates = 32;

        /// <summary>A magnet this close to the cable's full length hangs on it (m).</summary>
        private const float TautMargin = 0.15f;

        [SerializeField, Required, Tooltip("How the crane moves and holds.")]
        private CraneConfig _config;

        [SerializeField, Required, Tooltip("The truck carrying the crane.")]
        private VehicleBody _vehicle;

        [SerializeField, Required, Tooltip("The turning turret.")]
        private Transform _turret;

        [SerializeField, Required, Tooltip("The boom, a child of the turret.")]
        private Transform _boom;

        [SerializeField, Required, Tooltip("The boom's tip, a child of the boom; the cable leaves here.")]
        private Transform _tip;

        [SerializeField, Required, Tooltip("The magnet's body; it leaves the truck's hierarchy when the crane wakes.")]
        private Rigidbody _magnet;

        [SerializeField, Required, Tooltip("The magnet's collider; its underside is the face that holds.")]
        private BoxCollider _magnetCollider;

        [SerializeField, Tooltip("The crane's sounds and sparks. Empty for a silent crane.")]
        private CraneFxConfig _fx;

        private readonly Collider[] _near = new Collider[Candidates];
        private readonly Vector3[] _points = new Vector3[Candidates];
        private readonly Magnetic[] _found = new Magnetic[Candidates];
        private CraneReach _reach;
        private CraneState _state;
        private CraneControls _controls;
        private bool _togglePending;
        private ConfigurableJoint _cable;
        private FixedJoint _grip;
        private Magnetic _load;
        private Vector3 _lastTip;
        private bool _proxy;

        public CraneConfig Config => _config;
        public CraneFxConfig Fx => _fx;

        /// <summary>Shown from another machine's simulation: nothing here is simulated.</summary>
        public bool IsProxy => _proxy;
        public CraneState State => _state;
        public Rigidbody Truck => _vehicle.Body;
        public Transform Tip => _tip;
        public Rigidbody Magnet => _magnet;

        /// <summary>What the magnet holds; null when nothing.</summary>
        public Magnetic Load => _load;

        /// <summary>The middle of the magnet's underside, from the physics pose (a proxy's from the drawn one).</summary>
        public Vector3 MagnetFace => (_proxy ? _magnet.transform.position : _magnet.position) +
            (_proxy ? _magnet.transform.rotation : _magnet.rotation) *
            (_magnetCollider.center + Vector3.down * (_magnetCollider.size.y * 0.5f));

        /// <summary>The turning turret.</summary>
        public Transform Turret => _turret;

        /// <summary>The boom, a child of the turret.</summary>
        public Transform Boom => _boom;

        /// <summary>The operator's controls; they hold until the next call. A magnet press waits for the next physics step.</summary>
        public void Operate(in CraneControls controls)
        {
            _controls = controls;
            if (controls.ToggleMagnet) _togglePending = true;
        }

        /// <summary>
        /// Stops simulating this crane for good: no cable joint and no grip; the turret, boom and magnet go where their
        /// transforms are put, and the state is what <see cref="Show"/> says. Call once it is awake.
        /// </summary>
        public void BecomeProxy()
        {
            if (_proxy) return;
            Drop();
            _proxy = true;
            DestroyImmediate(_cable);
            _magnet.interpolation = RigidbodyInterpolation.None;
            _magnet.collisionDetectionMode = CollisionDetectionMode.Discrete;
            _magnet.isKinematic = true;
        }

        /// <summary>On a proxy: the crane's state and what its magnet holds, as the simulating machine has them.</summary>
        public void Show(in CraneState state, Magnetic load)
        {
            _state = state;
            _load = load;
        }

        private void Awake()
        {
            _reach = new CraneReach(transform.InverseTransformPoint(_turret.position), _boom.localPosition, _tip.localPosition);
            _state = _config.Limits.Folded;
            Present();

            _magnet.transform.SetParent(null, true);
            _magnet.mass = _config.MagnetMass;
            _magnet.angularDamping = _config.MagnetAngularDamping;
            _magnet.interpolation = RigidbodyInterpolation.Interpolate;
            _magnet.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _magnet.solverIterations = _config.SolverIterations;
            _magnet.solverVelocityIterations = _config.SolverIterations;
            HangMagnet();
            _cable = Cable();
            _vehicle.Placed += OnTruckPlaced;
        }

        private void Start()
        {
            // A truck switched on from code (the network wakes scene objects so) loses the magnet that left its hierarchy during
            // that activation: the body never joins the physics scene. Waking it again puts it there.
            _magnet.gameObject.SetActive(false);
            _magnet.gameObject.SetActive(true);

            // Here rather than in Awake: the truck has built its wheel colliders by now.
            foreach (var part in GetComponentsInChildren<Collider>(true))
            {
                if (part is WheelCollider) continue;
                Physics.IgnoreCollision(part, _magnetCollider);
            }
        }

        private void FixedUpdate()
        {
            if (!_proxy) Simulate(Time.fixedDeltaTime);
        }

        private void Update() => Present();

        private void OnDestroy()
        {
            _vehicle.Placed -= OnTruckPlaced;
            // The grip goes with the magnet; the scene may be taking the load down at the same time.
            if (_load != null) _load.LetGo(OnLoadPlaced);
            if (_magnet != null) Destroy(_magnet.gameObject);
        }

        private void Simulate(float deltaTime)
        {
            var before = _state;
            var controls = new CraneControls(_controls.Yaw, _controls.Boom, _controls.Winch, _togglePending);
            _state = CraneRules.Step(before, controls, _config.Limits, deltaTime);
            _togglePending = false;

            var tip = _reach.Tip(_state.Yaw, _state.Pitch);
            _cable.connectedAnchor = tip;
            _cable.linearLimit = new SoftJointLimit { limit = _state.CableLength };
            if (Moved(before, _state)) Wake();

            if (!_state.MagnetOn) Drop();
            else if (_load == null) Grab();

            DampSwing(TipInWorld(tip), deltaTime);
            LevelLoad();
        }

        /// <summary>A held cargo is kept level: taken off its middle, a long plank would hang tilted and turning.</summary>
        private void LevelLoad()
        {
            if (_load == null || !_load.IsCargo) return;
            var body = _load.Body;
            if (body == null) return;
            var heading = _config.PlankHeadingStiffness;
            body.AddTorque(LoadLevel.Acceleration(body.transform.up, body.transform.forward, _vehicle.Body.transform.forward,
                body.angularVelocity, _config.LoadLevelStiffness, _load.IsPlank ? heading : 0f, _config.LoadLevelDamping),
                ForceMode.Acceleration);
        }

        private void Present()
        {
            // A proxy's turret and boom are put where they belong from outside.
            if (!_proxy)
            {
                _turret.localRotation = CraneReach.TurretRotation(_state.Yaw);
                _boom.localRotation = CraneReach.BoomRotation(_state.Pitch);
            }
            // The cable leaves the tip plumb whatever the boom's pitch.
            _tip.localRotation = Quaternion.Inverse(_boom.localRotation);
        }

        private ConfigurableJoint Cable()
        {
            var joint = _magnet.gameObject.AddComponent<ConfigurableJoint>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedBody = _vehicle.Body;
            joint.anchor = Vector3.zero;
            joint.connectedAnchor = _reach.Tip(_state.Yaw, _state.Pitch);
            joint.xMotion = ConfigurableJointMotion.Limited;
            joint.yMotion = ConfigurableJointMotion.Limited;
            joint.zMotion = ConfigurableJointMotion.Limited;
            joint.linearLimit = new SoftJointLimit { limit = _state.CableLength };
            joint.massScale = _config.CableMassScale;
            joint.enablePreprocessing = false;
            return joint;
        }

        private void Grab()
        {
            var face = MagnetFace;
            var hits = Physics.OverlapSphereNonAlloc(face, _config.MagnetRadius, _near, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
            var count = 0;
            for (var i = 0; i < hits; i++)
            {
                var part = _near[i];
                if (part is WheelCollider || part.attachedRigidbody == null) continue;
                if (!part.attachedRigidbody.TryGetComponent(out Magnetic magnetic) || !magnetic.CanHold) continue;
                _points[count] = part.ClosestPoint(face);
                _found[count] = magnetic;
                count++;
            }

            var picked = MagnetPick.Nearest(face, _magnet.rotation * Vector3.down, _points, count, _config.MagnetRadius,
                _config.MagnetAngle);
            if (picked < 0) return;
            _load = _found[picked];
            _grip = _magnet.gameObject.AddComponent<FixedJoint>();
            _grip.connectedBody = _load.Body;
            _grip.massScale = _config.GripMassScale;
            _load.Hold(OnLoadPlaced);
            Wake();
        }

        private void Drop()
        {
            // At once: a vehicle just put somewhere else must not be tied to the magnet for even one physics step.
            if (_grip != null) DestroyImmediate(_grip);
            _grip = null;
            if (_load != null)
            {
                _load.LetGo(OnLoadPlaced);
                _load.Body.WakeUp();
            }
            _load = null;
        }

        /// <summary>Takes speed off a hanging magnet and load relative to the boom's tip, so they can be set down.</summary>
        private void DampSwing(Vector3 tip, float deltaTime)
        {
            var tipVelocity = (tip - _lastTip) / deltaTime;
            _lastTip = tip;
            if (Vector3.Distance(tip, _magnet.position) < _state.CableLength - TautMargin) return;
            Damp(_magnet, tipVelocity);
            if (_load != null) Damp(_load.Body, tipVelocity);
        }

        private void Damp(Rigidbody body, Vector3 tipVelocity)
        {
            var swing = body.linearVelocity - tipVelocity;
            swing.y = 0f;
            body.AddForce(swing * -_config.SwingDamping, ForceMode.Acceleration);
        }

        private Vector3 TipInWorld(Vector3 tip) => _vehicle.Body.position + _vehicle.Body.rotation * tip;

        /// <summary>Puts the magnet at rest, hanging straight under the tip.</summary>
        private void HangMagnet()
        {
            var tip = transform.TransformPoint(_reach.Tip(_state.Yaw, _state.Pitch));
            var position = tip + Vector3.down * _state.CableLength;
            var rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            _magnet.transform.SetPositionAndRotation(position, rotation);
            _magnet.position = position;
            _magnet.rotation = rotation;
            _magnet.linearVelocity = Vector3.zero;
            _magnet.angularVelocity = Vector3.zero;
            _lastTip = tip;
        }

        private void Wake()
        {
            _vehicle.Body.WakeUp();
            _magnet.WakeUp();
            if (_load != null) _load.Body.WakeUp();
        }

        private static bool Moved(in CraneState from, in CraneState to) =>
            from.Yaw != to.Yaw || from.Pitch != to.Pitch || from.CableLength != to.CableLength || from.MagnetOn != to.MagnetOn;

        private void OnTruckPlaced()
        {
            Drop();
            _state = _config.Limits.Folded;
            _togglePending = false;
            Present();
            HangMagnet();
            _cable.connectedAnchor = _reach.Tip(_state.Yaw, _state.Pitch);
            _cable.linearLimit = new SoftJointLimit { limit = _state.CableLength };
        }

        /// <summary>The load was put somewhere else: let it go, or the grip would drag the truck after it.</summary>
        private void OnLoadPlaced()
        {
            Drop();
            _state = new CraneState(_state.Yaw, _state.Pitch, _state.CableLength, false);
        }
    }
}
