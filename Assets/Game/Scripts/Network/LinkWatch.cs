namespace HaulHop.Network
{
    public enum LinkState
    {
        /// <summary>The link is fine, or has not been up yet (the loading curtain covers connecting).</summary>
        Ok = 0,

        /// <summary>Up, but nothing has come from the other side for a moment.</summary>
        Stalled = 1,

        /// <summary>It was up and the transport gave up on it.</summary>
        Lost = 2,

        /// <summary>It was never up: the other side did not answer in time.</summary>
        Failed = 3,
    }

    /// <summary>
    /// Tells a short silence on a working link from a link that is gone. Silence only raises a notice (the link may come back);
    /// the transport's own timeout decides when it is over, and that end is final so a dialog built on it does not flicker.
    /// </summary>
    public sealed class LinkWatch
    {
        private readonly float _stallSeconds;
        private bool _wasConnected;

        /// <param name="stallSeconds">Silence (s) from which the link counts as stalled.</param>
        public LinkWatch(float stallSeconds) => _stallSeconds = stallSeconds;

        public LinkState State { get; private set; }

        /// <param name="active">The transport is connecting or connected.</param>
        /// <param name="connected">The connection to the other side is established.</param>
        /// <param name="silence">Seconds since the other side last sent anything.</param>
        public LinkState Update(bool active, bool connected, float silence)
        {
            if (State == LinkState.Lost || State == LinkState.Failed)
                return State;
            if (connected)
                _wasConnected = true;
            if (!active)
                State = _wasConnected ? LinkState.Lost : LinkState.Failed;
            else
                State = connected && silence >= _stallSeconds ? LinkState.Stalled : LinkState.Ok;
            return State;
        }

        /// <summary>Gives up on a link that is up but never became usable (the world never arrived); final like the other ends.</summary>
        public void Abandon()
        {
            if (State != LinkState.Lost)
                State = LinkState.Failed;
        }
    }
}
