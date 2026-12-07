namespace HaulHop.Network
{
    public enum NetLaunchMode
    {
        /// <summary>Nothing asked: the session falls back to the Editor / command-line way of choosing host or client.</summary>
        None = 0,
        Host = 1,
        Client = 2,
    }

    public enum NetTransportKind
    {
        Kcp = 0,
        Steam = 1,
    }

    /// <summary>
    /// What the menu asks the network scene to do: host or join, over which transport, to which address. Lives in the root scope
    /// so it survives the scene change; the session takes it once and clears it, so a later scene load starts clean.
    /// </summary>
    public sealed class NetLaunch
    {
        public NetLaunchMode Mode { get; private set; }

        public NetTransportKind Transport { get; private set; }

        /// <summary>Where a client connects; ignored by a host. A Steam id for the Steam transport, a host name for KCP.</summary>
        public string Address { get; private set; } = string.Empty;

        public bool IsSet => Mode != NetLaunchMode.None;

        public void Host(NetTransportKind transport)
        {
            Mode = NetLaunchMode.Host;
            Transport = transport;
            Address = string.Empty;
        }

        public void Join(NetTransportKind transport, string address)
        {
            Mode = NetLaunchMode.Client;
            Transport = transport;
            Address = address ?? string.Empty;
        }

        public void Clear()
        {
            Mode = NetLaunchMode.None;
            Transport = NetTransportKind.Kcp;
            Address = string.Empty;
        }
    }
}
