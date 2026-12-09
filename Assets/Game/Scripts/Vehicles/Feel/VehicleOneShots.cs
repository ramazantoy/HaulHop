using AF.Audio;
using AF.Core;
using HaulHop.Fx;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>One vehicle's sounds and dust that answer an event: a jump, a landing, a hit.</summary>
    internal sealed class VehicleOneShots
    {
        private readonly VehicleFxView _view;
        private readonly VehicleFxConfig _config;
        private readonly ISounds _sounds;
        private readonly IPool<ParticleBurst> _dust;
        private int _jumps;
        private int _landings;
        private int _impacts;
        private bool _primed;

        public VehicleOneShots(VehicleFxView view, ISounds sounds, IPools pools)
        {
            _view = view;
            _config = view.Config;
            _sounds = sounds;
            _dust = _config.LandingDust == null ? null : pools.For(_config.LandingDust);
        }

        /// <summary>Takes in the counts without answering them: what happened while nobody could hear it is not played late.</summary>
        public void Absorb(in VehicleFeel feel)
        {
            _jumps = feel.JumpCount;
            _landings = feel.LandingCount;
            _impacts = feel.ImpactCount;
            _primed = true;
        }

        public void Tick(in VehicleFeel feel)
        {
            var jumped = _primed && FeelCounter.Happened(_jumps, feel.JumpCount);
            var landing = _primed && FeelCounter.Happened(_landings, feel.LandingCount)
                ? HitRule.Intensity(feel.LandingSpeed, _config.LandingMinSpeed, _config.LandingHardSpeed) : HitRule.None;
            var impact = _primed && FeelCounter.Happened(_impacts, feel.ImpactCount)
                ? HitRule.Intensity(feel.ImpactSpeed, _config.ImpactMinSpeed, _config.ImpactHardSpeed) : HitRule.None;
            _jumps = feel.JumpCount;
            _landings = feel.LandingCount;
            _impacts = feel.ImpactCount;
            _primed = true;

            var position = _view.transform.position;
            if (jumped && _config.Jump != null) _sounds.PlayAt(_config.Jump, position);

            // A landing and a hit in the same moment are one sound, the harder of the two.
            var hit = Mathf.Max(landing, impact);
            if (hit != HitRule.None)
            {
                var sound = _sounds.PlayAt(_config.Hit, position);
                sound.SetVolume(Mathf.Lerp(_config.HitVolume.x, _config.HitVolume.y, hit) * _config.Hit.Volume);
                sound.SetPitch(Mathf.Lerp(_config.HitPitch.x, _config.HitPitch.y, hit));
            }
            if (landing != HitRule.None && _dust != null)
            {
                var puff = _dust.Spawn(_view.GroundPoint, Quaternion.identity);
                puff.transform.localScale = Vector3.one * Mathf.Lerp(_config.LandingDustScale.x, _config.LandingDustScale.y, landing);
            }
        }
    }
}
