using AF.Audio;
using AF.Core;
using HaulHop.Fx;
using HaulHop.Network;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Crane
{
    /// <summary>
    /// The crane's sounds and sparks. Three loops are emitters on the crane's own parts (the turret, the boom's tip, the magnet),
    /// so each is heard from where it happens; their volume and pitch follow <see cref="CraneFeel"/> every frame. The clicks,
    /// clanks and sparks answer its one-time events. A crane without a <see cref="CraneFxConfig"/> stays silent.
    /// </summary>
    public sealed class CraneFx : IStartable, ITickable
    {
        private readonly TruckCrane _crane;
        private readonly ISoundEmitters _emitters;
        private readonly ISounds _sounds;
        private readonly IPools _pools;
        private readonly ILinkSource _link;
        private readonly CraneFeelTracker _tracker = new CraneFeelTracker();
        private CraneFxConfig _config;
        private SoundEmitter _hydraulic;
        private SoundEmitter _winch;
        private SoundEmitter _hum;
        private IPool<ParticleBurst> _sparks;
        /// <summary>Per second, how fast the loops fade when the crane goes quiet.</summary>
        private const float FadeRate = 6f;

        private float _fade = 1f;
        private float _hydraulicVolume;
        private float _hydraulicPitch;
        private float _winchVolume;
        private float _winchPitch;
        private float _humVolume;
        private float _humPitch;

        public CraneFx(TruckCrane crane, ISoundEmitters emitters, ISounds sounds, IPools pools, ILinkSource link)
        {
            _crane = crane;
            _emitters = emitters;
            _sounds = sounds;
            _pools = pools;
            _link = link;
        }

        public void Start()
        {
            _config = _crane.Fx;
            if (_config == null)
            {
                Log.Warning($"{_crane.name} has no CraneFxConfig: the crane makes no sound.", _crane);
                return;
            }
            _hydraulic = Begin(_config.Hydraulic, _crane.Turret);
            _winch = Begin(_config.Winch, _crane.Tip);
            _hum = Begin(_config.Hum, _crane.Magnet.transform);
            _sparks = _config.Sparks == null ? null : _pools.For(_config.Sparks);
            _hydraulicPitch = _config.HydraulicPitch.x;
            _winchPitch = _config.WinchPitch.x;
            _humPitch = _config.HumPitch;
        }

        public void Tick()
        {
            if (_config == null) return;
            var deltaTime = Time.deltaTime;
            // A crane shown from another machine goes quiet once the link to it is gone.
            var audible = _crane.isActiveAndEnabled && !(_crane.IsProxy && Vehicles.FeelStaleRule.Silences(_link.Link));
            _fade = Vehicles.Smoothing.Step(_fade, audible ? 1f : 0f, FadeRate, FadeRate, deltaTime);
            // Switched off, the crane has not set itself up yet: nothing to read, and what it will do once awake is no movement.
            if (!_crane.isActiveAndEnabled) return;
            var feel = _tracker.Step(_crane.State, _crane.Load != null, _crane.Config.Limits, deltaTime);

            var hydraulicPitch = Mathf.Lerp(_config.HydraulicPitch.x, _config.HydraulicPitch.y, feel.Hydraulic) * (feel.Holding ? _config.LoadedPitch : 1f);
            Follow(_hydraulic, _config.Hydraulic, ref _hydraulicVolume, ref _hydraulicPitch, Mathf.Max(0f, _config.HydraulicVolume.Evaluate(feel.Hydraulic)),
                hydraulicPitch, _config.HydraulicRise, _config.HydraulicFall, deltaTime);

            var winchPitch = Mathf.Lerp(_config.WinchPitch.x, _config.WinchPitch.y, feel.Winch) * (feel.Reeling ? _config.ReelPitch : 1f);
            Follow(_winch, _config.Winch, ref _winchVolume, ref _winchPitch, Mathf.Max(0f, _config.WinchVolume.Evaluate(feel.Winch)), winchPitch,
                _config.WinchRise, _config.WinchFall, deltaTime);

            var hum = !feel.MagnetOn ? 0f : feel.Holding ? _config.HumHolding : _config.HumOn;
            Follow(_hum, _config.Hum, ref _humVolume, ref _humPitch, hum, feel.Holding ? _config.HumHoldingPitch : _config.HumPitch,
                _config.HumRise, _config.HumFall, deltaTime);

            var face = _crane.MagnetFace;
            if (feel.SwitchedOn && _config.MagnetOn != null) _sounds.PlayAt(_config.MagnetOn, face);
            if (feel.SwitchedOff && _config.MagnetOff != null) _sounds.PlayAt(_config.MagnetOff, face);
            if (feel.Gripped)
            {
                if (_config.Grip != null) _sounds.PlayAt(_config.Grip, face);
                _sparks?.Spawn(face, Quaternion.identity);
            }
            if (feel.Released && _config.Release != null) _sounds.PlayAt(_config.Release, face);
        }

        private SoundEmitter Begin(SoundCue cue, Transform part)
        {
            var emitter = _emitters.Attach(cue, part);
            // Silent until the first frame says how loud it is, not at the cue's volume.
            emitter.SetVolume(0f);
            return emitter;
        }

        private void Follow(SoundEmitter emitter, SoundCue cue, ref float volume, ref float pitch, float targetVolume, float targetPitch, float rise,
            float fall, float deltaTime)
        {
            volume = Vehicles.Smoothing.Step(volume, targetVolume, rise, fall, deltaTime);
            pitch = Vehicles.Smoothing.Step(pitch, targetPitch, rise, fall, deltaTime);
            // The emitter's volume replaces the cue's, so the cue's own level is part of it.
            emitter.SetVolume(volume * cue.Volume * _fade);
            emitter.SetPitch(pitch);
        }
    }
}
