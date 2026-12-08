namespace HaulHop.Platform
{
    /// <summary>
    /// Whether a co-op game is being played. The store lobby reads it so that an invite accepted mid-game does not move the player
    /// into another lobby while the game they are in goes on.
    /// </summary>
    public interface IGameInProgress
    {
        bool IsInProgress { get; }
    }
}
