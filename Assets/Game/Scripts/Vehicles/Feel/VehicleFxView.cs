using AF.Core;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>The parts of a vehicle prefab its sounds and effects work on: its config, a dust emitter at each wheel and the nitro flame.</summary>
    public sealed class VehicleFxView : MonoBehaviour
    {
        [SerializeField, Required, Tooltip("The vehicle.")]
        private VehicleBody _body;

        [SerializeField, Required, Tooltip("This vehicle's sounds and effects.")]
        private VehicleFxConfig _config;

        [SerializeField, Tooltip("A dust emitter where each wheel meets the ground, in the order of the wheels.")]
        private ParticleSystem[] _wheelDust;

        [SerializeField, Tooltip("The nitro flame. Empty for a vehicle without nitro.")]
        private ParticleSystem _flame;

        public VehicleBody Body => _body;
        public VehicleFxConfig Config => _config;
        public int WheelCount => _wheelDust.Length;

        /// <summary>Where the vehicle meets the ground, in the middle of its wheels.</summary>
        public Vector3 GroundPoint
        {
            get
            {
                var sum = Vector3.zero;
                foreach (var dust in _wheelDust) sum += dust.transform.position;
                return _wheelDust.Length == 0 ? transform.position : sum / _wheelDust.Length;
            }
        }

        /// <summary>Sets how many puffs per second the wheel kicks up.</summary>
        public void SetDust(int wheel, float rate)
        {
            if (wheel >= _wheelDust.Length) return;
            var emission = _wheelDust[wheel].emission;
            emission.rateOverTime = rate;
        }

        public void SetFlame(bool burning)
        {
            if (_flame == null || _flame.isPlaying == burning) return;
            if (burning) _flame.Play();
            else _flame.Stop();
        }
    }
}
