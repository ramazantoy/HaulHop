namespace HaulHop.Network
{
    /// <summary>Whether the game is on: it waits until both players are in the world, then runs for both at once.</summary>
    public enum RoomPhase : byte
    {
        Waiting = 0,
        Running = 1,

        /// <summary>Both vehicles reached the finish. The vehicles stand still and the time is final.</summary>
        Finished = 2,
    }

    /// <summary>When the room runs.</summary>
    public static class RoomPhaseRule
    {
        /// <param name="clientSeated">The other player is connected and has a seat.</param>
        /// <param name="clientReady">The other player's machine has the world and said so.</param>
        public static RoomPhase Of(bool clientSeated, bool clientReady) =>
            clientSeated && clientReady ? RoomPhase.Running : RoomPhase.Waiting;
    }
}
