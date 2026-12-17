namespace HaulHop.Network
{
    /// <summary>
    /// Gives up on a join that is linked but never delivers: the connection to the host is up, yet its world or the start never
    /// arrives, and the link watch alone sees nothing wrong (the host still talks). Connecting has the transport's own timeout;
    /// this covers the stages after it. Time spent in the world and starting stages adds up, so flipping between them does not
    /// restart the wait.
    /// </summary>
    public sealed class ClientStageWatch
    {
        private readonly float _limitSeconds;
        private float _waited;

        /// <param name="limitSeconds">How long the world and the start may take together (s).</param>
        public ClientStageWatch(float limitSeconds) => _limitSeconds = limitSeconds;

        /// <summary>True once the wait is over; stays true.</summary>
        public bool TimedOut => _waited >= _limitSeconds;

        public bool Update(ClientStage stage, float deltaSeconds)
        {
            if (stage == ClientStage.World || stage == ClientStage.Starting)
                _waited += deltaSeconds;
            else if (stage != ClientStage.Done)
                _waited = 0f;
            return TimedOut;
        }
    }
}
