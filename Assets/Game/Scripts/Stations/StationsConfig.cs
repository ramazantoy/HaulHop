using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>How the mechanisms of the course work.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Stations Config", fileName = "Stations")]
    public sealed class StationsConfig : ScriptableObject
    {
        [Header("Plates")]
        [SerializeField, Tooltip("Lowest a vehicle's middle may be, measured from the plate's top, and still press it (m).")]
        private float _plateMinHeight = -0.5f;

        [SerializeField, Tooltip("Highest a vehicle's middle may be above the plate's top and still press it (m).")]
        private float _plateMaxHeight = 2f;

        [SerializeField, Min(0f), Tooltip("How long a plate keeps working after the weight has left it (s).")]
        private float _holdSeconds = 0.5f;

        [SerializeField, Min(0f), Tooltip("How long both vehicles must stand on their finish plates for the course to end (s).")]
        private float _finishHoldSeconds = 1f;

        [Header("Gates")]
        [SerializeField, Min(0.1f), Tooltip("Time a gate takes to go from shut to open or back (s).")]
        private float _gateTravelSeconds = 2.5f;

        [SerializeField, Min(0.5f), Tooltip("How far a gate lifts when open (m). The truck with its crane is 4.2 m tall.")]
        private float _gateLift = 4.8f;

        [SerializeField, Min(0f), Tooltip("How far past the gate's faces something counts as in its way when it shuts (m).")]
        private float _gateClearance = 0.3f;

        [Header("Elevators")]
        [SerializeField, Min(0.1f), Tooltip("Time an elevator takes to go from the ground to the top or back (s).")]
        private float _elevatorTravelSeconds = 5f;

        [Header("Levers")]
        [SerializeField, Range(10f, 60f), Tooltip("How far the lever swings to each side (degrees).")]
        private float _leverAngle = 35f;

        [SerializeField, Min(0.05f), Tooltip("Time the lever takes to swing from one side to the other (s).")]
        private float _leverSwingSeconds = 0.3f;

        [Header("Seesaw")]
        [SerializeField, Min(0f), Tooltip("How long a crate must lie on the seesaw's high end before it tips (s).")]
        private float _crateSettleSeconds = 0.4f;

        [SerializeField, Min(0.05f), Tooltip("Time the seesaw takes to tip (s).")]
        private float _flipSeconds = 0.35f;

        [SerializeField, Min(0f), Tooltip("How long a tipped seesaw waits after its crate has left before it goes back (s).")]
        private float _seesawHoldSeconds = 1.5f;

        [SerializeField, Min(0.1f), Tooltip("Time the seesaw takes to go back to rest (s).")]
        private float _seesawReturnSeconds = 2.5f;

        [SerializeField, Range(0.5f, 6f), Tooltip("How far from the low end's tip along the board the buggy is thrown from (m).")]
        private float _seatLength = 4f;

        [SerializeField, Range(0.5f, 6f), Tooltip("How far from the high end's tip along the board a crate counts as on it (m).")]
        private float _crateZoneLength = 4f;

        [SerializeField, Range(0.5f, 4f), Tooltip("How high above the board a vehicle's or crate's middle may be and still count as on it (m).")]
        private float _zoneHeight = 2.5f;

        [SerializeField, Range(0f, 8f), Tooltip("How high above the landing point the thrown buggy peaks (m).")]
        private float _launchApex = 1.5f;

        [SerializeField, Range(0.5f, 1.5f), Tooltip("Scales the launch velocity: 1 puts the buggy where the calculation says, more or less makes up for what it loses.")]
        private float _launchScale = 1f;

        [SerializeField, Range(0f, 1f), Tooltip("For this long after the launch the buggy is held on the calculated flight, untouched by the board it leaves (s).")]
        private float _launchGuideSeconds = 0.3f;

        public float CrateSettleSeconds => _crateSettleSeconds;
        public float FlipSeconds => _flipSeconds;
        public float SeesawHoldSeconds => _seesawHoldSeconds;
        public float SeesawReturnSeconds => _seesawReturnSeconds;
        public float SeatLength => _seatLength;
        public float CrateZoneLength => _crateZoneLength;
        public float ZoneHeight => _zoneHeight;
        public float LaunchApex => _launchApex;
        public float LaunchScale => _launchScale;
        public float LaunchGuideSeconds => _launchGuideSeconds;
        public float ElevatorTravelSeconds => _elevatorTravelSeconds;
        public float LeverAngle => _leverAngle;
        public float LeverSwingSeconds => _leverSwingSeconds;
        public float PlateMinHeight => _plateMinHeight;
        public float PlateMaxHeight => _plateMaxHeight;
        public float HoldSeconds => _holdSeconds;
        public float FinishHoldSeconds => _finishHoldSeconds;
        public float GateTravelSeconds => _gateTravelSeconds;
        public float GateLift => _gateLift;
        public float GateClearance => _gateClearance;
    }
}
