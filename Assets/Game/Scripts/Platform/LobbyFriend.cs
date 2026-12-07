namespace HaulHop.Platform
{
    /// <summary>A store friend the player can invite, or join when they are in a lobby of this game.</summary>
    public sealed class LobbyFriend
    {
        public LobbyFriend(ulong id, string name, PlayerAvatar avatar, bool online, ulong joinableLobby)
        {
            Id = id;
            Name = name ?? string.Empty;
            Avatar = avatar;
            Online = online;
            JoinableLobby = joinableLobby;
        }

        public ulong Id { get; }

        /// <summary>Never null.</summary>
        public string Name { get; }

        /// <summary>Null while the store has no picture yet. Treat it as read-only.</summary>
        public PlayerAvatar Avatar { get; }

        public bool Online { get; }

        /// <summary>The lobby of this game the friend sits in, 0 when they are in none (or not playing it).</summary>
        public ulong JoinableLobby { get; }

        public bool CanJoin => JoinableLobby != 0;
    }
}
