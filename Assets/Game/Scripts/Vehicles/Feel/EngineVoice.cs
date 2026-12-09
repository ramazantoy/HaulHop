using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>The two engine layers' volumes and pitches: an idle layer that fades out with engine speed, and a load layer.</summary>
    public readonly struct EngineMix
    {
        public readonly float IdleVolume;
        public readonly float IdlePitch;
        public readonly float LoadVolume;
        public readonly float LoadPitch;

        public EngineMix(float idleVolume, float idlePitch, float loadVolume, float loadPitch)
        {
            IdleVolume = idleVolume;
            IdlePitch = idlePitch;
            LoadVolume = loadVolume;
            LoadPitch = loadPitch;
        }
    }

    /// <summary>
    /// Engine sound from engine speed and throttle. The idle layer and the load layer each follow a curve of the engine speed
    /// for volume and pitch; the load layer is quieter while coasting than with the throttle down.
    /// </summary>
    public static class EngineVoice
    {
        private const float MinPitch = 0.05f;

        public static EngineMix Compute(float rpm, float throttle, bool parked, VehicleFxConfig config)
        {
            rpm = Mathf.Clamp01(rpm);
            var demand = parked ? 0f : Mathf.Clamp01(Mathf.Abs(throttle));
            var load = config.LoadVolume.Evaluate(rpm) * Mathf.Lerp(config.CoastShare, 1f, demand);
            return new EngineMix(
                Mathf.Max(0f, config.IdleVolume.Evaluate(rpm)), Mathf.Max(MinPitch, config.IdlePitch.Evaluate(rpm)),
                Mathf.Max(0f, load), Mathf.Max(MinPitch, config.LoadPitch.Evaluate(rpm)));
        }
    }
}
