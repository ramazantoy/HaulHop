namespace HaulHop.Platform
{
    /// <summary>One player in the lobby, as the store shows them. Immutable: the lobby hands out a new one when anything changes.</summary>
    public sealed class LobbyMember
    {
        public LobbyMember(ulong id, string name, PlayerAvatar avatar, bool ready, bool isOwner)
        {
            Id = id;
            Name = name ?? string.Empty;
            Avatar = avatar;
            Ready = ready;
            IsOwner = isOwner;
        }

        /// <summary>The store's id for the player (a Steam id), stable for the lobby's life.</summary>
        public ulong Id { get; }

        /// <summary>Never null.</summary>
        public string Name { get; }

        /// <summary>Null while the store has no picture yet. Treat it as read-only.</summary>
        public PlayerAvatar Avatar { get; }

        public bool Ready { get; }

        /// <summary>The lobby's owner hosts the game and starts it.</summary>
        public bool IsOwner { get; }
    }
}
