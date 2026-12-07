namespace HaulHop.Platform
{
    public enum LobbyState
    {
        /// <summary>Not in a lobby.</summary>
        None = 0,

        /// <summary>Creating or joining; the store has not answered yet.</summary>
        Connecting = 1,

        InLobby = 2,
    }
}
