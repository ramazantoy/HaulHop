namespace HaulHop.Network
{
    /// <summary>The round trip time to the other player, as the network measures it.</summary>
    public interface IPingSource
    {
        /// <summary>The other player is connected: a host with a client, a client with its host.</summary>
        bool Linked { get; }

        /// <summary>The smoothed round trip time (s); zero until a ping has come back.</summary>
        double RttSeconds { get; }
    }
}
