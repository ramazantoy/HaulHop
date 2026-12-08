using System;
using System.Collections.Generic;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;
using MessagePipe;
using Steamworks;
using VContainer.Unity;

namespace HaulHop.Steam
{
    /// <summary>
    /// The Steam lobby: a friends-only lobby of two. The owner hosts. Members say they are ready through their member data, the
    /// owner publishes where the game runs through the lobby data, and the friends list "Join game" works through the rich
    /// presence <c>connect</c> string. Steam hands the lobby to another member when its owner leaves; this game ends it for
    /// everyone instead. Started after the boot, since the backend starts the Steam API there and pumps these callbacks.
    /// </summary>
    public sealed class SteamLobby : ILobby, IAsyncStartable, IDisposable
    {
        private const int MaxMembers = 2;
        private const string GAME_KEY = "game";
        private const string GAME_VALUE = "haulhop";
        private const string READY_KEY = "ready";
        private const string VEHICLE_KEY = "vehicle";
        private const string SERVER_KEY = "server";
        private const string CONNECT_KEY = "connect";
        private const string CONNECT_FORMAT = "+connect_lobby ";

        private static readonly IReadOnlyList<LobbyMember> NoMembers = new LobbyMember[0];
        private static readonly IReadOnlyList<LobbyFriend> NoFriends = new LobbyFriend[0];

        private readonly IAppBoot _boot;
        private readonly IPublisher<LobbyChanged> _changed;
        private readonly IGameInProgress _game;
        private Callback<LobbyEnter_t> _entered;
        private Callback<LobbyChatUpdate_t> _chatUpdated;
        private Callback<LobbyDataUpdate_t> _dataUpdated;
        private Callback<GameLobbyJoinRequested_t> _joinRequested;
        private Callback<PersonaStateChange_t> _personaChanged;
        private Callback<AvatarImageLoaded_t> _avatarLoaded;
        private CallResult<LobbyCreated_t> _created;
        private CSteamID _lobby;
        private CSteamID _me;
        private ulong _originalOwner;
        private bool _friendsWanted;

        public SteamLobby(IAppBoot boot, IPublisher<LobbyChanged> changed, IGameInProgress game)
        {
            _boot = boot;
            _changed = changed;
            _game = game;
        }

        public LobbyState State { get; private set; }

        public bool StoreAvailable { get; private set; }

        public IReadOnlyList<LobbyMember> Members { get; private set; } = NoMembers;

        public bool IsOwner => State == LobbyState.InLobby && SteamMatchmaking.GetLobbyOwner(_lobby) == _me;

        public string ServerAddress { get; private set; }

        public IReadOnlyList<LobbyFriend> Friends { get; private set; } = NoFriends;

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _boot.WaitReady(cancellation);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                return;
            }

            try
            {
                _me = SteamUser.GetSteamID();
                _entered = Callback<LobbyEnter_t>.Create(OnEntered);
                _chatUpdated = Callback<LobbyChatUpdate_t>.Create(OnChatUpdated);
                _dataUpdated = Callback<LobbyDataUpdate_t>.Create(OnDataUpdated);
                _joinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequested);
                _personaChanged = Callback<PersonaStateChange_t>.Create(OnPersonaChanged);
                _avatarLoaded = Callback<AvatarImageLoaded_t>.Create(OnAvatarLoaded);
                _created = CallResult<LobbyCreated_t>.Create(OnCreated);
                StoreAvailable = true;
            }
            catch (InvalidOperationException)
            {
                Log.Info("Steam lobby: Steam is not running, no lobby.");
                Dispose();
                return;
            }

            // The player accepted an invite while the game was closed: Steam started it with the lobby on the command line.
            var lobby = LaunchArgs.ConnectLobby(Environment.GetCommandLineArgs());
            if (lobby != 0)
                Join(lobby);
            else
                Publish();
        }

        public void Dispose()
        {
            // Managed only: unregisters from Steamworks.NET's dispatcher, no Steam call (the API may be shut down by now).
            _entered?.Dispose();
            _chatUpdated?.Dispose();
            _dataUpdated?.Dispose();
            _joinRequested?.Dispose();
            _personaChanged?.Dispose();
            _avatarLoaded?.Dispose();
            _created?.Dispose();
            _entered = null;
            _chatUpdated = null;
            _dataUpdated = null;
            _joinRequested = null;
            _personaChanged = null;
            _avatarLoaded = null;
            _created = null;
            StoreAvailable = false;
        }

        public void Create()
        {
            if (!StoreAvailable || State != LobbyState.None)
                return;
            State = LobbyState.Connecting;
            Log.Info("Steam lobby: creating.");
            _created.Set(SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, MaxMembers));
            Publish();
        }

        public void Join(ulong lobbyId)
        {
            if (!StoreAvailable || State != LobbyState.None || lobbyId == 0)
                return;
            State = LobbyState.Connecting;
            // The answer is the LobbyEnter_t callback, which also fires for a lobby this player created.
            Log.Info($"Steam lobby: joining {lobbyId}.");
            SteamMatchmaking.JoinLobby(new CSteamID(lobbyId));
            Publish();
        }

        public void Invite(ulong friendId)
        {
            if (State == LobbyState.InLobby)
                SteamMatchmaking.InviteUserToLobby(_lobby, new CSteamID(friendId));
        }

        public void SetReady(bool ready)
        {
            if (State != LobbyState.InLobby)
                return;
            SteamMatchmaking.SetLobbyMemberData(_lobby, READY_KEY, ready ? "1" : "0");
            Rebuild();
            Publish();
        }

        public void SetVehicle(LobbyVehicle vehicle)
        {
            if (State != LobbyState.InLobby)
                return;
            SteamMatchmaking.SetLobbyMemberData(_lobby, VEHICLE_KEY, ((int)vehicle).ToString());
            Rebuild();
            Publish();
        }

        public void PublishServer(string address)
        {
            if (!IsOwner)
                return;
            SteamMatchmaking.SetLobbyData(_lobby, SERVER_KEY, address ?? string.Empty);
            Rebuild();
            Publish();
        }

        public void RefreshFriends()
        {
            if (!StoreAvailable)
                return;
            _friendsWanted = true;
            ReadFriends();
            Publish();
        }

        public void Leave()
        {
            if (State == LobbyState.None)
                return;
            Log.Info($"Steam lobby: leaving {_lobby.m_SteamID}.");
            if (_lobby.IsValid())
                SteamMatchmaking.LeaveLobby(_lobby);
            SteamFriends.ClearRichPresence();
            Reset();
            Publish();
        }

        private void OnCreated(LobbyCreated_t created, bool ioFailure)
        {
            if (ioFailure || created.m_eResult != EResult.k_EResultOK)
            {
                Log.Warning($"Steam lobby: creating failed ({created.m_eResult}).");
                Reset();
                Publish();
                return;
            }

            // The LobbyEnter_t that follows puts the creator in the lobby.
            SteamMatchmaking.SetLobbyData(new CSteamID(created.m_ulSteamIDLobby), GAME_KEY, GAME_VALUE);
        }

        private void OnEntered(LobbyEnter_t entered)
        {
            if (State != LobbyState.Connecting)
                return;
            var lobby = new CSteamID(entered.m_ulSteamIDLobby);
            var succeeded = entered.m_EChatRoomEnterResponse == (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess;
            // Spacewar is shared with every other game on it: a friend's lobby of another game is not ours.
            if (succeeded && SteamMatchmaking.GetLobbyData(lobby, GAME_KEY) != GAME_VALUE && SteamMatchmaking.GetLobbyOwner(lobby) != _me)
            {
                SteamMatchmaking.LeaveLobby(lobby);
                succeeded = false;
            }

            if (!succeeded)
            {
                Reset();
                Publish();
                return;
            }

            _lobby = lobby;
            _originalOwner = SteamMatchmaking.GetLobbyOwner(lobby).m_SteamID;
            State = LobbyState.InLobby;
            Log.Info($"Steam lobby: in {lobby.m_SteamID}, owner {_originalOwner}, me {_me.m_SteamID}.");
            SteamMatchmaking.SetLobbyMemberData(lobby, READY_KEY, "0");
            SteamMatchmaking.SetLobbyMemberData(lobby, VEHICLE_KEY, "0");
            SteamFriends.SetRichPresence(CONNECT_KEY, CONNECT_FORMAT + lobby.m_SteamID);
            Rebuild();
            Publish();
        }

        private void OnChatUpdated(LobbyChatUpdate_t update)
        {
            if (update.m_ulSteamIDLobby != _lobby.m_SteamID)
                return;
            Rebuild();
            Publish();
        }

        private void OnDataUpdated(LobbyDataUpdate_t update)
        {
            if (update.m_ulSteamIDLobby != _lobby.m_SteamID)
                return;
            Rebuild();
            Publish();
        }

        private void OnJoinRequested(GameLobbyJoinRequested_t request)
        {
            // A game in progress keeps its lobby: joining another would leave this player the host or client of a game whose
            // lobby says guest. The player leaves the game first, then accepts again.
            if (_game.IsInProgress)
            {
                Log.Info($"Steam lobby: invite to {request.m_steamIDLobby.m_SteamID} ignored, a game is in progress.");
                return;
            }

            // Accepted from the friends list or an invite in the menu: leave what we are in, then go.
            if (State != LobbyState.None)
                Leave();
            Join(request.m_steamIDLobby.m_SteamID);
        }

        private void OnPersonaChanged(PersonaStateChange_t change)
        {
            if (State == LobbyState.None && !_friendsWanted)
                return;
            Refresh();
        }

        private void OnAvatarLoaded(AvatarImageLoaded_t loaded)
        {
            if (State == LobbyState.None && !_friendsWanted)
                return;
            Refresh();
        }

        private void Refresh()
        {
            if (State == LobbyState.InLobby)
                Rebuild();
            if (_friendsWanted)
                ReadFriends();
            Publish();
        }

        /// <summary>Reads members and the server address from the lobby; ends the lobby when its first owner is gone.</summary>
        private void Rebuild()
        {
            if (State != LobbyState.InLobby)
                return;
            var owner = SteamMatchmaking.GetLobbyOwner(_lobby);
            if (owner.m_SteamID != _originalOwner)
            {
                // Steam made someone else the owner because the host left: this game ends with the host.
                Log.Info($"Steam lobby: owner changed {_originalOwner} -> {owner.m_SteamID}, leaving.");
                SteamMatchmaking.LeaveLobby(_lobby);
                SteamFriends.ClearRichPresence();
                Reset();
                return;
            }

            var members = new List<LobbyMember>();
            var count = SteamMatchmaking.GetNumLobbyMembers(_lobby);
            for (var i = 0; i < count; i++)
            {
                var member = SteamMatchmaking.GetLobbyMemberByIndex(_lobby, i);
                var ready = SteamMatchmaking.GetLobbyMemberData(_lobby, member, READY_KEY) == "1";
                var isOwner = member == owner;
                var vehicle = ParseVehicle(SteamMatchmaking.GetLobbyMemberData(_lobby, member, VEHICLE_KEY));
                var entry = new LobbyMember(member.m_SteamID, SteamFriends.GetFriendPersonaName(member), SteamAvatars.Read(member), ready,
                    isOwner, vehicle);
                if (isOwner)
                    members.Insert(0, entry);
                else
                    members.Add(entry);
            }

            Members = members;
            var server = SteamMatchmaking.GetLobbyData(_lobby, SERVER_KEY);
            ServerAddress = string.IsNullOrEmpty(server) ? null : server;
        }

        /// <summary>Anything but a known vehicle (no data yet, another version of the game) counts as none.</summary>
        private static LobbyVehicle ParseVehicle(string text) =>
            int.TryParse(text, out var value) && Enum.IsDefined(typeof(LobbyVehicle), value) ? (LobbyVehicle)value : LobbyVehicle.None;

        private void ReadFriends()
        {
            var friends = new List<LobbyFriend>();
            var count = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
            for (var i = 0; i < count; i++)
            {
                var friend = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate);
                if (SteamFriends.GetFriendPersonaState(friend) == EPersonaState.k_EPersonaStateOffline)
                    continue;
                ulong joinable = 0;
                if (SteamFriends.GetFriendGamePlayed(friend, out var game) && game.m_steamIDLobby.IsValid())
                    joinable = game.m_steamIDLobby.m_SteamID;
                friends.Add(new LobbyFriend(friend.m_SteamID, SteamFriends.GetFriendPersonaName(friend), SteamAvatars.Read(friend), true,
                    joinable));
            }

            // Friends already in a lobby first, then by name.
            friends.Sort((a, b) => a.CanJoin != b.CanJoin ? (a.CanJoin ? -1 : 1) : string.CompareOrdinal(a.Name, b.Name));
            Friends = friends;
        }

        private void Reset()
        {
            State = LobbyState.None;
            Members = NoMembers;
            ServerAddress = null;
            _lobby = CSteamID.Nil;
            _originalOwner = 0;
        }

        private void Publish() => _changed.Publish(new LobbyChanged(State));
    }
}
