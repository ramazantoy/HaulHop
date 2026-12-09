using AF.Audio;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// One vehicle's looping sounds: two engine layers, tyres rolling, tyres squealing and nitro. Each is an emitter on the
    /// vehicle, so it is heard from where the vehicle is, and its volume and pitch follow the vehicle's feel every frame.
    /// </summary>
    internal sealed class VehicleLoops
    {
        private readonly VehicleFxConfig _config;
        private readonly SoundEmitter _idle;
        private readonly SoundEmitter _load;
        private readonly SoundEmitter _roll;
        private readonly SoundEmitter _skid;
        private readonly SoundEmitter _nitro;
        /// <summary>Per second, how fast every loop fades when the vehicle goes quiet.</summary>
        private const float FadeRate = 6f;

        private float _fade = 1f;
        private float _idleVolume;
        private float _idlePitch;
        private float _loadVolume;
        private float _loadPitch;
        private float _rollVolume;
        private float _rollPitch;
        private float _skidVolume;
        private float _skidPitch;
        private float _nitroVolume;
        private float _nitroPitch;

        public VehicleLoops(VehicleFxConfig config, ISoundEmitters emitters, Transform vehicle)
        {
            _config = config;
            _idle = Start(emitters, config.EngineIdle, vehicle);
            _load = Start(emitters, config.EngineLoad, vehicle);
            _roll = Start(emitters, config.Roll, vehicle);
            _skid = Start(emitters, config.Skid, vehicle);
            _nitro = config.Nitro == null ? default : Start(emitters, config.Nitro, vehicle);
            var mix = EngineVoice.Compute(0f, 0f, true, config);
            _idlePitch = mix.IdlePitch;
            _loadPitch = mix.LoadPitch;
            _rollPitch = config.RollPitch.Evaluate(0f);
            _skidPitch = config.SkidPitch.x;
            _nitroPitch = config.NitroPitch.x;
        }

        /// <summary>One frame. <paramref name="audible"/> false fades every loop out (the vehicle is gone or its link is).</summary>
        public void Tick(in VehicleFeel feel, float deltaTime, bool audible = true)
        {
            _fade = Smoothing.Step(_fade, audible ? 1f : 0f, FadeRate, FadeRate, deltaTime);
            var mix = EngineVoice.Compute(feel.Rpm, feel.Throttle, feel.Parked, _config);
            Follow(_idle, _config.EngineIdle, ref _idleVolume, ref _idlePitch, mix.IdleVolume, mix.IdlePitch,
                _config.EngineVolumeRise, _config.EngineVolumeFall, _config.EnginePitchRise, _config.EnginePitchFall, deltaTime, _fade);
            Follow(_load, _config.EngineLoad, ref _loadVolume, ref _loadPitch, mix.LoadVolume, mix.LoadPitch,
                _config.EngineVolumeRise, _config.EngineVolumeFall, _config.EnginePitchRise, _config.EnginePitchFall, deltaTime, _fade);

            var speed = Mathf.Abs(feel.Speed);
            var rolling = feel.AnyGrounded ? _config.RollVolume.Evaluate(speed) : 0f;
            Follow(_roll, _config.Roll, ref _rollVolume, ref _rollPitch, Mathf.Max(0f, rolling), _config.RollPitch.Evaluate(speed),
                _config.TyreRise, _config.TyreFall, _config.TyreRise, _config.TyreFall, deltaTime, _fade);

            var squeal = SkidRule.Amount(feel, _config);
            Follow(_skid, _config.Skid, ref _skidVolume, ref _skidPitch, squeal, Mathf.Lerp(_config.SkidPitch.x, _config.SkidPitch.y, squeal),
                _config.TyreRise, _config.TyreFall, _config.TyreRise, _config.TyreFall, deltaTime, _fade);

            if (_config.Nitro == null) return;
            var burning = feel.Boosting ? 1f : 0f;
            var tankEmpty = 1f - Mathf.Clamp01(feel.Nitro);
            Follow(_nitro, _config.Nitro, ref _nitroVolume, ref _nitroPitch, burning, Mathf.Lerp(_config.NitroPitch.x, _config.NitroPitch.y, tankEmpty),
                _config.NitroRise, _config.NitroFall, _config.NitroRise, _config.NitroFall, deltaTime, _fade);
        }

        private static SoundEmitter Start(ISoundEmitters emitters, SoundCue cue, Transform vehicle)
        {
            var emitter = emitters.Attach(cue, vehicle);
            // Silent until the first frame says how loud it is, not at the cue's volume.
            emitter.SetVolume(0f);
            return emitter;
        }

        private static void Follow(SoundEmitter emitter, SoundCue cue, ref float volume, ref float pitch, float targetVolume, float targetPitch,
            float volumeRise, float volumeFall, float pitchRise, float pitchFall, float deltaTime, float fade)
        {
            volume = Smoothing.Step(volume, targetVolume, volumeRise, volumeFall, deltaTime);
            pitch = Smoothing.Step(pitch, targetPitch, pitchRise, pitchFall, deltaTime);
            // The emitter's volume replaces the cue's, so the cue's own level is part of it.
            emitter.SetVolume(volume * cue.Volume * fade);
            emitter.SetPitch(pitch);
        }
    }
}
