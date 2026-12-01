namespace HaulHop.Platform
{
    /// <summary>Published after <see cref="IPlayerProfile"/> has the new name or picture; subscribers read both from the profile.</summary>
    public readonly struct PlayerProfileChanged
    {
        public PlayerProfileChanged(string displayName) => DisplayName = displayName;

        public string DisplayName { get; }
    }
}
