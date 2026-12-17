using System;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>
    /// What the two players share besides the vehicles: who sits where, and the client's commands on their way to the host.
    /// The commands need no authority over any object; the host takes them from any connection but its own.
    /// </summary>
    public sealed class NetRoom : NetworkBehaviour
    {
        [SyncVar] private Seat _hostSeat;
        [SyncVar] private Seat _clientSeat;
        [SyncVar] private ushort _appliedSequence;
        [SyncVar] private float _latency;
        [SyncVar] private RoomPhase _phase;
        [SyncVar] private bool _hostPaused;
        [SyncVar] private bool _clientPaused;
        [SyncVar] private float _elapsed;
        [SyncVar] private byte _finishPlates;

        /// <summary>On the host: a command arrived from the other player.</summary>
        public event Action<SeatCommand> CommandReceived;

        /// <summary>On the host: the other player asked for their vehicle to be put back.</summary>
        public event Action ResetRequested;

        /// <summary>On the host: the other player's machine has the world.</summary>
        public event Action ClientReady;

        /// <summary>Waiting until both players are in the world, then running.</summary>
        public RoomPhase Phase => _phase;

        /// <summary>The host player has the pause open.</summary>
        public bool HostPaused => _hostPaused;

        /// <summary>The client player has the pause open.</summary>
        public bool ClientPaused => _clientPaused;

        /// <summary>The run's time so far (s); final once the phase is <see cref="RoomPhase.Finished"/>.</summary>
        public float Elapsed => _elapsed;

        /// <summary>The finish plates that have a vehicle on them (<see cref="IFinishLine.Plates"/>).</summary>
        public byte FinishPlates => _finishPlates;

        public Seating Seating => new Seating(_hostSeat, _clientSeat);

        /// <summary>The newest command of the client's that the host has taken in.</summary>
        public ushort AppliedSequence => _appliedSequence;

        /// <summary>The delay the host's latency simulation adds to each direction (ms).</summary>
        public float Latency => _latency;

        /// <summary>On the host: what the client should know.</summary>
        public void Publish(in Seating seating, ushort appliedSequence, float latency, RoomPhase phase, bool hostPaused, bool clientPaused,
            float elapsed, byte finishPlates)
        {
            _elapsed = elapsed;
            _finishPlates = finishPlates;
            _hostPaused = hostPaused;
            _clientPaused = clientPaused;
            _phase = phase;
            _hostSeat = seating.Host;
            _clientSeat = seating.Client;
            _appliedSequence = appliedSequence;
            _latency = latency;
        }

        /// <summary>On the client.</summary>
        public void Send(in SeatCommand command) => CmdSend(command);

        /// <summary>On the client: the world has arrived and the vehicles are here.</summary>
        public void ReportReady() => CmdReady();

        /// <summary>On the client.</summary>
        public void RequestReset() => CmdReset();

        [Command(requiresAuthority = false, channel = Channels.Unreliable)]
        private void CmdSend(SeatCommand command, NetworkConnectionToClient sender = null)
        {
            if (sender != NetworkServer.localConnection) CommandReceived?.Invoke(command);
        }

        [Command(requiresAuthority = false)]
        private void CmdReady(NetworkConnectionToClient sender = null)
        {
            if (sender != NetworkServer.localConnection) ClientReady?.Invoke();
        }

        [Command(requiresAuthority = false)]
        private void CmdReset(NetworkConnectionToClient sender = null)
        {
            if (sender != NetworkServer.localConnection) ResetRequested?.Invoke();
        }
    }
}
