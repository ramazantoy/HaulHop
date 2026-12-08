namespace HaulHop.Platform
{
    /// <summary>
    /// What the store's network layer knows about the way to the other player, for the loading screen and the drop timeout. The
    /// Steam backend answers from its relay state; without one nothing is known and the defaults apply.
    /// </summary>
    public interface ITransportRoute
    {
        /// <summary>A connection is still looking for a path to the other player (Steam's P2P and relay probing).</summary>
        bool FindingRoute { get; }

        /// <summary>How long an established connection may stay silent before the network layer drops it (s). Takes effect for connections made after the call.</summary>
        void SetDropTimeout(float seconds);
    }

    /// <summary>For builds without a store network layer: no route to wait for, no timeout to set.</summary>
    public sealed class NoTransportRoute : ITransportRoute
    {
        public bool FindingRoute => false;

        public void SetDropTimeout(float seconds)
        {
        }
    }
}
