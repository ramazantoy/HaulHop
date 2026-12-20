using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>The truck's crane: its motion, its magnet, and how the cable and the drop marker are drawn.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Crane", fileName = "Crane")]
    public sealed class CraneConfig : ScriptableObject
    {
        [Header("Motion")]
        [SerializeField, Min(0f), Tooltip("Turret turn rate (degrees/s).")]
        private float _yawRate = 40f;

        [SerializeField, Min(0f), Tooltip("Boom rise rate (degrees/s).")]
        private float _boomRate = 20f;

        [SerializeField, Min(0f), Tooltip("Cable speed (m/s).")]
        private float _winchRate = 1.5f;

        [SerializeField, Range(0f, 89f), Tooltip("The folded boom's rise (degrees).")]
        private float _minPitch = 14f;

        [SerializeField, Range(0f, 89f), Tooltip("The boom's highest rise (degrees).")]
        private float _maxPitch = 60f;

        [SerializeField, Min(0.05f), Tooltip("Cable out when reeled all the way in (m).")]
        private float _minCable = 0.35f;

        [SerializeField, Min(0.05f), Tooltip("Cable out when paid all the way out (m).")]
        private float _maxCable = 9f;

        [Header("Magnet")]
        [SerializeField, Min(1f), Tooltip("The magnet's mass (kg).")]
        private float _magnetMass = 150f;

        [SerializeField, Min(0f), Tooltip("The magnet takes hold of a magnetic body this close to its face (m).")]
        private float _magnetRadius = 0.6f;

        [SerializeField, Range(0f, 180f), Tooltip("How far off straight down from the face that body may be (degrees).")]
        private float _magnetAngle = 60f;

        [SerializeField, Min(0f), Tooltip("The magnet's rotational damping.")]
        private float _magnetAngularDamping = 2f;

        [SerializeField, Min(0f), Tooltip("How fast a hanging magnet and load lose their swing under the boom (1/s).")]
        private float _swingDamping = 0.6f;

        [SerializeField, Min(0f), Tooltip("How hard the magnet turns a held cargo back to level (1/s²). 0 lets it hang like a pendulum.")]
        private float _loadLevelStiffness = 80f;

        [SerializeField, Min(0f), Tooltip("How fast a held cargo loses its turning (1/s).")]
        private float _loadLevelDamping = 12f;

        [SerializeField, Min(0f), Tooltip("How hard a held plank turns to the truck's heading, or its opposite (1/s²). 0 lets it keep its own.")]
        private float _plankHeadingStiffness = 36f;

        [Header("Joints")]
        [SerializeField, Range(1, 100), Tooltip("Solver iterations of the magnet's body.")]
        private int _solverIterations = 30;

        [SerializeField, Min(0.01f), Tooltip("The cable joint's mass scale on the magnet's side.")]
        private float _cableMassScale = 1f;

        [SerializeField, Min(0.01f), Tooltip("The grip joint's mass scale on the magnet's side.")]
        private float _gripMassScale = 1f;

        [Header("Cable drawing")]
        [SerializeField, Range(2, 64), Tooltip("Points the cable is drawn with.")]
        private int _ropePoints = 24;

        [SerializeField, Min(0.001f), Tooltip("The drawn cable's width (m).")]
        private float _ropeWidth = 0.07f;

        [SerializeField, Min(0f), Tooltip("Spare cable below this is drawn taut (m): a loaded joint is never exact.")]
        private float _ropeTolerance = 0.02f;

        [SerializeField, Min(0.001f), Tooltip("Spare cable at which the rope swings fully freely (m).")]
        private float _ropeFullSlack = 0.6f;

        [SerializeField, Min(0f), Tooltip("Pull of a slack rope's swing back to the middle (1/s²).")]
        private float _swayStiffness = 20f;

        [SerializeField, Min(0f), Tooltip("How fast the swing dies (1/s).")]
        private float _swayDamping = 2.5f;

        [SerializeField, Min(0f), Tooltip("How fast a taut rope loses its swing (1/s).")]
        private float _swayTautReturn = 12f;

        [SerializeField, Min(0f), Tooltip("The longest swing (m).")]
        private float _swayLimit = 0.8f;

        [Header("Drop marker")]
        [SerializeField, Min(0.05f), Tooltip("The ring's radius (m).")]
        private float _markerRadius = 0.8f;

        [SerializeField, Min(0.001f), Tooltip("The ring's line width (m).")]
        private float _markerWidth = 0.12f;

        [SerializeField, Range(8, 64), Tooltip("Points the ring is drawn with.")]
        private int _markerPoints = 32;

        [SerializeField, Min(1f), Tooltip("How far below the magnet the ring looks for ground (m).")]
        private float _markerRange = 30f;

        [SerializeField, Tooltip("The ring while the magnet is off.")]
        private Color _markerOff = Color.white;

        [SerializeField, Tooltip("The ring while the magnet is on and holds nothing.")]
        private Color _markerOn = new Color(1f, 0.78f, 0.1f);

        [SerializeField, Tooltip("The ring while the magnet holds a load.")]
        private Color _markerHolding = new Color(0.2f, 0.9f, 0.3f);

        public CraneLimits Limits =>
            new CraneLimits(_yawRate, _boomRate, _winchRate, _minPitch, _maxPitch, _minCable, _maxCable);

        public float MagnetMass => _magnetMass;
        public float MagnetRadius => _magnetRadius;
        public float MagnetAngle => _magnetAngle;
        public float MagnetAngularDamping => _magnetAngularDamping;
        public float SwingDamping => _swingDamping;
        public float LoadLevelStiffness => _loadLevelStiffness;
        public float LoadLevelDamping => _loadLevelDamping;
        public float PlankHeadingStiffness => _plankHeadingStiffness;
        public int SolverIterations => _solverIterations;
        public float CableMassScale => _cableMassScale;
        public float GripMassScale => _gripMassScale;
        public int RopePoints => _ropePoints;
        public float RopeWidth => _ropeWidth;
        public float RopeTolerance => _ropeTolerance;
        public float RopeFullSlack => _ropeFullSlack;
        public float SwayStiffness => _swayStiffness;
        public float SwayDamping => _swayDamping;
        public float SwayTautReturn => _swayTautReturn;
        public float SwayLimit => _swayLimit;
        public float MarkerRadius => _markerRadius;
        public float MarkerWidth => _markerWidth;
        public int MarkerPoints => _markerPoints;
        public float MarkerRange => _markerRange;
        public Color MarkerOff => _markerOff;
        public Color MarkerOn => _markerOn;
        public Color MarkerHolding => _markerHolding;
    }
}
