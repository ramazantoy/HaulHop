namespace HaulHop.Platform
{
    /// <summary>
    /// The player's name and picture as the store shows them. Read them once when a view opens, then follow
    /// <see cref="PlayerProfileChanged"/>: a store may learn them after the view opened, and the player may change them while the
    /// game runs.
    /// </summary>
    public interface IPlayerProfile
    {
        /// <summary>The name to show; empty, never null, while <see cref="HasName"/> is false.</summary>
        string DisplayName { get; }

        /// <summary>False while the store has not given a name (not started, not signed in).</summary>
        bool HasName { get; }

        /// <summary>The profile picture; null while the store has none (no store, not loaded yet). Treat it as read-only.</summary>
        PlayerAvatar Avatar { get; }
    }
}
