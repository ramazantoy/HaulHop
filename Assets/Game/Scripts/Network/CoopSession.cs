using HaulHop.Platform;

namespace HaulHop.Network
{
    public enum CoopRole
    {
        /// <summary>No co-op session: the menu, or a scene that is not the network scene.</summary>
        None = 0,
        Host = 1,
        Client = 2,
    }

    public enum NetTransportKind
    {
        Kcp = 0,
        Steam = 1,
    }

    /// <summary>What the menu asked the network scene to do. Taken once by <see cref="CoopSession.TakeRequest"/>.</summary>
    public readonly struct CoopRequest
    {
        public readonly CoopRole Role;
        public readonly NetTransportKind Transport;

        /// <summary>Where a client connects; empty for a host. A Steam id for the Steam transport, a host name for KCP.</summary>
        public readonly string Address;

        /// <summary>The vehicle the host chose in the lobby; <see cref="Seat.None"/> when nothing was chosen (the scene's default applies).</summary>
        public readonly Seat HostSeat;

        public CoopRequest(CoopRole role, NetTransportKind transport, string address, Seat hostSeat)
        {
            Role = role;
            Transport = transport;
            Address = address ?? string.Empty;
            HostSeat = hostSeat;
        }
    }

    /// <summary>
    /// The one place that says whether a co-op session exists and in which role. Lives in the root scope, so it survives the
    /// scene changes the session is made of, and is independent of the lobby: the lobby is where two players gather, this is the
    /// game they then play. A session starts when the menu asks for one (<see cref="Host"/>, <see cref="Join"/>) and ends in
    /// exactly one way, <see cref="End"/>, from the one exit to the menu (<see cref="CoopExit"/>). <see cref="Interrupt"/> is the
    /// other kind of stop, a connection that dropped for a while: the role and the address stay, so the same session can come back.
    /// </summary>
    public sealed class CoopSession : IGameInProgress
    {
        private bool _pending;

        public CoopRole Role { get; private set; }

        public NetTransportKind Transport { get; private set; }

        /// <summary>Where the client connects; empty for a host.</summary>
        public string Address { get; private set; } = string.Empty;

        /// <summary>The host's vehicle from the lobby; the guest drives the other one.</summary>
        public Seat HostSeat { get; private set; }

        /// <summary>A session was asked for and has not ended, whether or not its scene has taken the request yet.</summary>
        public bool IsActive => Role != CoopRole.None;

        bool IGameInProgress.IsInProgress => IsActive;

        /// <summary>The menu asked for a session and no scene has taken it yet.</summary>
        public bool HasRequest => _pending;

        public void Host(NetTransportKind transport, Seat hostSeat = Seat.None) => Start(CoopRole.Host, transport, string.Empty, hostSeat);

        public void Join(NetTransportKind transport, string address) => Start(CoopRole.Client, transport, address, Seat.None);

        /// <summary>Hands the request to the scene that starts the network; null when nothing is asked. A request is taken once.</summary>
        public CoopRequest? TakeRequest()
        {
            if (!_pending)
                return null;
            _pending = false;
            return new CoopRequest(Role, Transport, Address, HostSeat);
        }

        /// <summary>The connection dropped for now: nothing is pending, the role and address are kept.</summary>
        public void Interrupt() => _pending = false;

        /// <summary>The session is over: nothing about it is kept.</summary>
        public void End()
        {
            _pending = false;
            Role = CoopRole.None;
            Transport = NetTransportKind.Kcp;
            Address = string.Empty;
            HostSeat = Seat.None;
        }

        private void Start(CoopRole role, NetTransportKind transport, string address, Seat hostSeat)
        {
            Role = role;
            HostSeat = hostSeat;
            Transport = transport;
            Address = address ?? string.Empty;
            _pending = true;
        }
    }
}
