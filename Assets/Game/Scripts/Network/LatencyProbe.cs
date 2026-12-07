using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// The time from sending a command to hearing that the host has applied it, smoothed. The delay of drawing what comes
    /// back (the interpolation buffer) is the caller's to add.
    /// </summary>
    public sealed class LatencyProbe
    {
        private const int Capacity = 512;

        /// <summary>How much of a new sample enters the smoothed value.</summary>
        private const float Blend = 0.1f;

        private readonly ushort[] _sequences = new ushort[Capacity];
        private readonly float[] _sentAt = new float[Capacity];
        private readonly bool[] _waiting = new bool[Capacity];

        public bool HasSample { get; private set; }

        /// <summary>The smoothed round trip (s).</summary>
        public float Seconds { get; private set; }

        public void Sent(ushort sequence, float now)
        {
            var slot = sequence % Capacity;
            _sequences[slot] = sequence;
            _sentAt[slot] = now;
            _waiting[slot] = true;
        }

        /// <summary>The host has applied this command. Only the first news of a command counts.</summary>
        public void Applied(ushort sequence, float now)
        {
            var slot = sequence % Capacity;
            if (!_waiting[slot] || _sequences[slot] != sequence) return;
            _waiting[slot] = false;
            var sample = now - _sentAt[slot];
            Seconds = HasSample ? Mathf.Lerp(Seconds, sample, Blend) : sample;
            HasSample = true;
        }
    }
}
