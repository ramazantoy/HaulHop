namespace HaulHop.Platform
{
    /// <summary>The profile of the Editor and of builds without a store: a fixed name that never changes.</summary>
    public sealed class LocalPlayerProfile : IPlayerProfile
    {
        public const string DefaultName = "Player";

        public string DisplayName => DefaultName;

        public bool HasName => true;

        public PlayerAvatar Avatar => null;
    }
}
