using AF.Audio;
using AF.Core;
using HaulHop.Fx;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// The sounds and dust of one vehicle and every number that shapes them: how the engine's volume and pitch follow its speed,
    /// when the tyres squeal, how hard a landing has to be to be heard. Curves read engine speed (0 to 1) or speed (m/s).
    /// </summary>
    [CreateAssetMenu(menuName = "HaulHop/Vehicle Fx", fileName = "VehicleFx")]
    public sealed class VehicleFxConfig : ScriptableObject
    {
        [Header("Sounds (loops)")]
        [SerializeField, Required, Tooltip("Engine at idle; fades out as the engine speeds up.")]
        private SoundCue _engineIdle;

        [SerializeField, Required, Tooltip("Engine under load; follows the engine speed and the throttle.")]
        private SoundCue _engineLoad;

        [SerializeField, Required, Tooltip("Tyres rolling on the ground.")]
        private SoundCue _roll;

        [SerializeField, Required, Tooltip("Tyres squealing.")]
        private SoundCue _skid;

        [SerializeField, Tooltip("Nitro burning. Empty for a vehicle without nitro.")]
        private SoundCue _nitro;

        [Header("Sounds (one-shots)")]
        [SerializeField, Required, Tooltip("A landing or a hit; one clip is picked at random.")]
        private SoundCue _hit;

        [SerializeField, Tooltip("The jump. Empty for a vehicle that cannot jump.")]
        private SoundCue _jump;

        [Header("Engine")]
        [SerializeField, Tooltip("Idle layer volume by engine speed.")]
        private AnimationCurve _idleVolume = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 0.4f), new Keyframe(1f, 0.1f));

        [SerializeField, Tooltip("Idle layer pitch by engine speed.")]
        private AnimationCurve _idlePitch = AnimationCurve.Linear(0f, 0.85f, 1f, 1.2f);

        [SerializeField, Tooltip("Load layer volume by engine speed.")]
        private AnimationCurve _loadVolume = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.3f, 0.6f), new Keyframe(1f, 1f));

        [SerializeField, Tooltip("Load layer pitch by engine speed.")]
        private AnimationCurve _loadPitch = AnimationCurve.Linear(0f, 0.8f, 1f, 1.7f);

        [SerializeField, Range(0f, 1f), Tooltip("Share of the load layer left with the throttle released.")]
        private float _coastShare = 0.35f;

        [SerializeField, Min(0f), Tooltip("How fast the engine's volume follows when it rises (1/s). 0 is instant.")]
        private float _engineVolumeRise = 8f;

        [SerializeField, Min(0f), Tooltip("How fast the engine's volume follows when it falls (1/s).")]
        private float _engineVolumeFall = 5f;

        [SerializeField, Min(0f), Tooltip("How fast the engine's pitch follows when it rises (1/s).")]
        private float _enginePitchRise = 4f;

        [SerializeField, Min(0f), Tooltip("How fast the engine's pitch follows when it falls (1/s): slower, like an engine that spins down.")]
        private float _enginePitchFall = 2f;

        [Header("Tyres")]
        [SerializeField, Tooltip("Rolling volume by speed (m/s).")]
        private AnimationCurve _rollVolume = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0.25f), new Keyframe(16f, 1f));

        [SerializeField, Tooltip("Rolling pitch by speed (m/s).")]
        private AnimationCurve _rollPitch = AnimationCurve.Linear(0f, 0.8f, 16f, 1.4f);

        [SerializeField, Range(0f, 1.5f), Tooltip("Slip at which the tyres start to squeal.")]
        private float _skidThreshold = 0.5f;

        [SerializeField, Range(0f, 1.5f), Tooltip("Slip at which they squeal as loud as they get.")]
        private float _skidFull = 1f;

        [SerializeField, Min(0f), Tooltip("Slower than this (m/s) the slip reading is noise and the tyres stay quiet.")]
        private float _skidMinSpeed = 3f;

        [SerializeField, Tooltip("Squeal pitch: at the threshold, at full slip.")]
        private Vector2 _skidPitch = new Vector2(0.9f, 1.15f);

        [SerializeField, Min(0f), Tooltip("How fast the tyre sounds follow when they rise (1/s).")]
        private float _tyreRise = 12f;

        [SerializeField, Min(0f), Tooltip("How fast the tyre sounds follow when they fall (1/s).")]
        private float _tyreFall = 6f;

        [Header("Nitro")]
        [SerializeField, Tooltip("Nitro pitch: with a full tank, with an empty one. It rises as the tank runs out.")]
        private Vector2 _nitroPitch = new Vector2(1f, 1.25f);

        [SerializeField, Min(0f), Tooltip("How fast the nitro sound follows when it rises (1/s).")]
        private float _nitroRise = 10f;

        [SerializeField, Min(0f), Tooltip("How fast the nitro sound follows when it falls (1/s).")]
        private float _nitroFall = 4f;

        [Header("Landing and hits")]
        [SerializeField, Min(0f), Tooltip("A landing slower than this (m/s downward) is silent.")]
        private float _landingMinSpeed = 2.5f;

        [SerializeField, Min(0f), Tooltip("A landing at this speed is as loud as it gets.")]
        private float _landingHardSpeed = 9f;

        [SerializeField, Min(0f), Tooltip("A hit that changes the speed less than this (m/s) is silent.")]
        private float _impactMinSpeed = 2f;

        [SerializeField, Min(0f), Tooltip("A hit at this speed change is as loud as it gets.")]
        private float _impactHardSpeed = 8f;

        [SerializeField, Tooltip("Hit volume: softest, hardest.")]
        private Vector2 _hitVolume = new Vector2(0.35f, 1f);

        [SerializeField, Tooltip("Hit pitch: softest, hardest. Harder is lower.")]
        private Vector2 _hitPitch = new Vector2(1.15f, 0.8f);

        [Header("Dust")]
        [SerializeField, Tooltip("The puff of a landing.")]
        private ParticleBurst _landingDust;

        [SerializeField, Tooltip("Puff size: softest landing, hardest.")]
        private Vector2 _landingDustScale = new Vector2(0.6f, 1.4f);

        [SerializeField, Min(0f), Tooltip("A wheel kicks up no dust slower than this (m/s).")]
        private float _dustMinSpeed = 1.5f;

        [SerializeField, Min(0f), Tooltip("Dust is at its full rate at this speed (m/s).")]
        private float _dustFullSpeed = 14f;

        [SerializeField, Min(0f), Tooltip("Puffs per second per wheel at full speed.")]
        private float _dustRate = 22f;

        [SerializeField, Min(0f), Tooltip("Extra puffs per second per wheel at full slip.")]
        private float _dustSkidRate = 40f;

        public SoundCue EngineIdle => _engineIdle;
        public SoundCue EngineLoad => _engineLoad;
        public SoundCue Roll => _roll;
        public SoundCue Skid => _skid;
        public SoundCue Nitro => _nitro;
        public SoundCue Hit => _hit;
        public SoundCue Jump => _jump;
        public AnimationCurve IdleVolume => _idleVolume;
        public AnimationCurve IdlePitch => _idlePitch;
        public AnimationCurve LoadVolume => _loadVolume;
        public AnimationCurve LoadPitch => _loadPitch;
        public float CoastShare => _coastShare;
        public float EngineVolumeRise => _engineVolumeRise;
        public float EngineVolumeFall => _engineVolumeFall;
        public float EnginePitchRise => _enginePitchRise;
        public float EnginePitchFall => _enginePitchFall;
        public AnimationCurve RollVolume => _rollVolume;
        public AnimationCurve RollPitch => _rollPitch;
        public float SkidThreshold => _skidThreshold;
        public float SkidFull => _skidFull;
        public float SkidMinSpeed => _skidMinSpeed;
        public Vector2 SkidPitch => _skidPitch;
        public float TyreRise => _tyreRise;
        public float TyreFall => _tyreFall;
        public Vector2 NitroPitch => _nitroPitch;
        public float NitroRise => _nitroRise;
        public float NitroFall => _nitroFall;
        public float LandingMinSpeed => _landingMinSpeed;
        public float LandingHardSpeed => _landingHardSpeed;
        public float ImpactMinSpeed => _impactMinSpeed;
        public float ImpactHardSpeed => _impactHardSpeed;
        public Vector2 HitVolume => _hitVolume;
        public Vector2 HitPitch => _hitPitch;
        public ParticleBurst LandingDust => _landingDust;
        public Vector2 LandingDustScale => _landingDustScale;
        public float DustMinSpeed => _dustMinSpeed;
        public float DustFullSpeed => _dustFullSpeed;
        public float DustRate => _dustRate;
        public float DustSkidRate => _dustSkidRate;
    }
}
