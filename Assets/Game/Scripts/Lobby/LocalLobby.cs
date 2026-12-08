using System.Collections.Generic;
using HaulHop.Platform;
using MessagePipe;

namespace HaulHop.Lobby
{
    /// <summary>
    /// The lobby without a store (the Editor, builds without Steam): only the local player, who owns it and is always ready.
    /// There are no friends to invite, so starting hosts a game on the local network transport and a second window joins by the
    /// Editor's own means.
    /// </summary>
    internal sealed class LocalLobby : ILobby
    {
        private static readonly IReadOnlyList<LobbyMember> NoMembers = new LobbyMember[0];
        private static readonly IReadOnlyList<LobbyFriend> NoFriends = new LobbyFriend[0];

        private readonly IPlayerProfile _profile;
        private readonly IPublisher<LobbyChanged> _changed;

        public LocalLobby(IPlayerProfile profile, IPublisher<LobbyChanged> changed)
        {
            _profile = profile;
            _changed = changed;
        }

        public LobbyState State { get; private set; }

        public bool StoreAvailable => false;

        public IReadOnlyList<LobbyMember> Members { get; private set; } = NoMembers;

        public bool IsOwner => State == LobbyState.InLobby;

        public string ServerAddress { get; private set; }

        public IReadOnlyList<LobbyFriend> Friends => NoFriends;

        public void Create()
        {
            if (State != LobbyState.None) return;
            State = LobbyState.InLobby;
            Members = new[] { new LobbyMember(1, _profile.DisplayName, _profile.Avatar, true, true) };
            Publish();
        }

        public void Join(ulong lobbyId)
        {
        }

        public void Invite(ulong friendId)
        {
        }

        public void SetReady(bool ready)
        {
        }

        public void SetVehicle(LobbyVehicle vehicle)
        {
            if (State != LobbyState.InLobby) return;
            var me = Members[0];
            Members = new[] { new LobbyMember(me.Id, me.Name, me.Avatar, me.Ready, me.IsOwner, vehicle) };
            Publish();
        }

        public void PublishServer(string address)
        {
            if (State != LobbyState.InLobby) return;
            ServerAddress = address;
            Publish();
        }

        public void RefreshFriends()
        {
        }

        public void Leave()
        {
            if (State == LobbyState.None) return;
            State = LobbyState.None;
            Members = NoMembers;
            ServerAddress = null;
            Publish();
        }

        private void Publish() => _changed.Publish(new LobbyChanged(State));
    }
}
