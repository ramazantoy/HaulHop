using AF.Audio;
using AF.Core;
using HaulHop.Fx;
using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>The crane's sounds and effects: three loops (hydraulics, winch, the magnet's hum) and the clicks and clanks of the magnet.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Crane Fx Config", fileName = "Crane.Fx")]
    public sealed class CraneFxConfig : ScriptableObject
    {
        [Header("Loops")]
        [SerializeField, Required, Tooltip("The turret and boom's hydraulics.")]
        private SoundCue _hydraulic;

        [SerializeField, Required, Tooltip("The winch.")]
        private SoundCue _winch;

        [SerializeField, Required, Tooltip("The magnet's hum while it is on.")]
        private SoundCue _hum;

        [Header("One-shots")]
        [SerializeField, Tooltip("The magnet goes on.")]
        private SoundCue _magnetOn;

        [SerializeField, Tooltip("The magnet goes off.")]
        private SoundCue _magnetOff;

        [SerializeField, Tooltip("The magnet takes hold of something.")]
        private SoundCue _grip;

        [SerializeField, Tooltip("The magnet lets go of something.")]
        private SoundCue _release;

        [SerializeField, Tooltip("Sparks where the magnet takes hold.")]
        private ParticleBurst _sparks;

        [Header("Hydraulics")]
        [SerializeField, Tooltip("Volume against how hard the turret and boom move (0 to 1).")]
        private AnimationCurve _hydraulicVolume = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.1f, 0.55f), new Keyframe(1f, 1f));

        [SerializeField, Tooltip("Pitch from standing still to full rate.")]
        private Vector2 _hydraulicPitch = new Vector2(0.85f, 1.25f);

        [SerializeField, Min(0.1f), Tooltip("Pitch times this while the magnet holds a load: the motor labours.")]
        private float _loadedPitch = 0.85f;

        [SerializeField, Min(0f), Tooltip("Per second, how fast volume and pitch rise (0 = at once).")]
        private float _hydraulicRise = 10f;

        [SerializeField, Min(0f), Tooltip("Per second, how fast they fall once the crane stops.")]
        private float _hydraulicFall = 5f;

        [Header("Winch")]
        [SerializeField, Tooltip("Volume against how fast the cable runs (0 to 1).")]
        private AnimationCurve _winchVolume = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.1f, 0.5f), new Keyframe(1f, 1f));

        [SerializeField, Tooltip("Pitch from standing still to full speed.")]
        private Vector2 _winchPitch = new Vector2(0.8f, 1.2f);

        [SerializeField, Min(0.1f), Tooltip("Pitch times this while reeling in: pulling in sounds higher than paying out.")]
        private float _reelPitch = 1.12f;

        [SerializeField, Min(0f)]
        private float _winchRise = 10f;

        [SerializeField, Min(0f)]
        private float _winchFall = 5f;

        [Header("Magnet hum")]
        [SerializeField, Range(0f, 1f), Tooltip("Hum volume while on and empty.")]
        private float _humOn = 0.5f;

        [SerializeField, Range(0f, 1f), Tooltip("Hum volume while holding something.")]
        private float _humHolding = 1f;

        [SerializeField, Min(0.1f), Tooltip("Pitch while on and empty; holding something it settles lower.")]
        private float _humPitch = 1f;

        [SerializeField, Min(0.1f)]
        private float _humHoldingPitch = 0.9f;

        [SerializeField, Min(0f)]
        private float _humRise = 12f;

        [SerializeField, Min(0f)]
        private float _humFall = 8f;

        public SoundCue Hydraulic => _hydraulic;
        public SoundCue Winch => _winch;
        public SoundCue Hum => _hum;
        public SoundCue MagnetOn => _magnetOn;
        public SoundCue MagnetOff => _magnetOff;
        public SoundCue Grip => _grip;
        public SoundCue Release => _release;
        public ParticleBurst Sparks => _sparks;
        public AnimationCurve HydraulicVolume => _hydraulicVolume;
        public Vector2 HydraulicPitch => _hydraulicPitch;
        public float LoadedPitch => _loadedPitch;
        public float HydraulicRise => _hydraulicRise;
        public float HydraulicFall => _hydraulicFall;
        public AnimationCurve WinchVolume => _winchVolume;
        public Vector2 WinchPitch => _winchPitch;
        public float ReelPitch => _reelPitch;
        public float WinchRise => _winchRise;
        public float WinchFall => _winchFall;
        public float HumOn => _humOn;
        public float HumHolding => _humHolding;
        public float HumPitch => _humPitch;
        public float HumHoldingPitch => _humHoldingPitch;
        public float HumRise => _humRise;
        public float HumFall => _humFall;
    }
}
