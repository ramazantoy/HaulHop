using System.Collections.Generic;

namespace HaulHop.Platform
{
    /// <summary>
    /// The store's lobby: the two players gather, see each other's names and pictures, say they are ready, and the owner starts.
    /// Read the state when a view opens, then follow <see cref="LobbyChanged"/>. Without a store the lobby holds only the local
    /// player and has no friends.
    /// </summary>
    public interface ILobby
    {
        LobbyState State { get; }

        /// <summary>False when the store is not running (no Steam client): there are no friends and nobody can join.</summary>
        bool StoreAvailable { get; }

        /// <summary>Everyone in the lobby, the owner first; empty outside a lobby. Treat it as read-only.</summary>
        IReadOnlyList<LobbyMember> Members { get; }

        /// <summary>The local player is the lobby's owner (and so the host).</summary>
        bool IsOwner { get; }

        /// <summary>
        /// Set by the owner once the game is hosted; every member reads it to connect. Null until then. The text is whatever
        /// the transport takes as an address (a Steam id for the Steam transport).
        /// </summary>
        string ServerAddress { get; }

        /// <summary>Friends the player can invite or join; refreshed by <see cref="RefreshFriends"/> and as the store reports changes.</summary>
        IReadOnlyList<LobbyFriend> Friends { get; }

        /// <summary>Opens a lobby of two and makes the local player its owner. Ignored while already in one.</summary>
        void Create();

        /// <summary>Joins a friend's lobby (<see cref="LobbyFriend.JoinableLobby"/>). Ignored while already in one.</summary>
        void Join(ulong lobbyId);

        void Invite(ulong friendId);

        void SetReady(bool ready);

        /// <summary>Says which vehicle the local player wants, or <see cref="LobbyVehicle.None"/> to let go. The other member sees it.</summary>
        void SetVehicle(LobbyVehicle vehicle);

        /// <summary>Owner only: tells the members the game is hosted and where.</summary>
        void PublishServer(string address);

        void RefreshFriends();

        /// <summary>Leaves the lobby; the owner leaving ends it for everyone. Ignored outside a lobby.</summary>
        void Leave();
    }
}
