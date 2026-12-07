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

        public Seat HostSeat => _hostSeat;
        public int SendRate => _sendRate;
        public float BufferMultiplier => _bufferMultiplier;
        public float CommandTimeout => _commandTimeout;
    }
}
