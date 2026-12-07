namespace HaulHop.Network
{
    /// <summary>
    /// How Mirror's two channels map onto Steam's send flags and packet limits. Mirror's reliable channel is 0 and its unreliable
    /// channel 1 (<c>Channels.Reliable</c>, <c>Channels.Unreliable</c>); the numbers are repeated here so this assembly needs no Mirror.
    /// </summary>
    public static class SteamChannels
    {
        public const int Reliable = 0;
        public const int Unreliable = 1;

        /// <summary>Steam's <c>k_nSteamNetworkingSend_Unreliable</c>.</summary>
        public const int SendUnreliable = 0;

        /// <summary>Steam's <c>k_nSteamNetworkingSend_Reliable</c>.</summary>
        public const int SendReliable = 8;

        /// <summary>Steam's per-message limit (<c>k_cbMaxSteamNetworkingSocketsMessageSizeSend</c>).</summary>
        private const int ReliableLimit = 512 * 1024;

        /// <summary>
        /// An unreliable message that does not fit one datagram is lost whole if any piece is, so keep each inside one
        /// (Steam's own guidance is ~1200 bytes).
        /// </summary>
        private const int UnreliableLimit = 1200;

        public static int SendFlags(int channel) => channel == Unreliable ? SendUnreliable : SendReliable;

        public static int MaxPacketSize(int channel) => channel == Unreliable ? UnreliableLimit : ReliableLimit;
    }
}
