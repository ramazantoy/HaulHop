using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>The network trial's numbers.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Net Lab", fileName = "NetLab")]
    public sealed class NetLabConfig : ScriptableObject
    {
        [SerializeField, Tooltip("The host's vehicle at the start; the client takes the other.")]
        private Seat _hostSeat = Seat.Truck;

        [SerializeField, Range(10, 120), Tooltip("Snapshots the host sends per second.")]
        private int _sendRate = 60;

        [SerializeField, Range(1f, 6f), Tooltip("The client draws this many send intervals behind the newest snapshot.")]
        private float _bufferMultiplier = 2f;

        [SerializeField, Min(0.05f), Tooltip("Silence after which a remote player's vehicle parks (s).")]
        private float _commandTimeout = 0.5f;

        [SerializeField, Min(0.2f), Tooltip("Silence from the other player after which the connection-waiting notice shows (s).")]
        private float _stallSeconds = 1f;

        [SerializeField, Min(2f), Tooltip("How long a connection that went quiet is waited for before it counts as lost (s). Applied to the KCP transport.")]
        private float _connectionTimeout = 20f;

        [SerializeField, Min(2f), Tooltip("How long a first connection may take before it counts as failed (s). Applied to the Steam transport.")]
        private float _connectTimeout = 25f;

        [SerializeField, Min(5f), Tooltip("How long a joining player may wait, linked, for the host's world and the start before it counts as failed (s).")]
        private float _worldTimeout = 30f;

        [SerializeField, Min(1), Tooltip("From this round trip time (ms) the ping display reads fair.")]
        private int _pingFairMs = 80;

        [SerializeField, Min(2), Tooltip("From this round trip time (ms) the ping display reads poor.")]
        private int _pingPoorMs = 150;

        [SerializeField, Min(0.1f), Tooltip("How often the ping display takes a new reading (s); slower than the frame so the number does not flicker.")]
        private float _pingRefreshSeconds = 0.5f;

        public int PingFairMs => _pingFairMs;
        public int PingPoorMs => _pingPoorMs;
        public float PingRefreshSeconds => _pingRefreshSeconds;
        public float WorldTimeout => _worldTimeout;
        public float StallSeconds => _stallSeconds;
        public float ConnectionTimeout => _connectionTimeout;
        public float ConnectTimeout => _connectTimeout;
        public Seat HostSeat => _hostSeat;
        public int SendRate => _sendRate;
        public float BufferMultiplier => _bufferMultiplier;
        public float CommandTimeout => _commandTimeout;
    }
}
