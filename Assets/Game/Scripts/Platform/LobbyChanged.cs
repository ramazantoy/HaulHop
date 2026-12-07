namespace HaulHop.Platform
{
    /// <summary>
    /// Published after <see cref="ILobby"/> holds the new state, members, friends or server address; subscribers read what they
    /// show from the lobby.
    /// </summary>
    public readonly struct LobbyChanged
    {
        public LobbyChanged(LobbyState state) => State = state;

        public LobbyState State { get; }
    }
}
