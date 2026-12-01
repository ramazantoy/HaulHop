namespace HaulHop.Platform
{
    /// <summary>
    /// The player's name as the store shows it. Read it once when a view opens, then follow <see cref="PlayerProfileChanged"/>:
    /// a store may learn the name after the view opened, and the player may change it while the game runs.
    /// </summary>
    public interface IPlayerProfile
    {
        /// <summary>The name to show; empty, never null, while <see cref="HasName"/> is false.</summary>
        string DisplayName { get; }

        /// <summary>False while the store has not given a name (not started, not signed in).</summary>
        bool HasName { get; }
    }
}
