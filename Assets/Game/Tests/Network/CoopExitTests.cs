using System.Collections.Generic;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Network;
using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class CoopExitTests
    {
        private readonly List<string> _calls = new List<string>();
        private CoopSession _session;
        private FakeLobby _lobby;
        private FakeScenes _scenes;
        private FakeNetwork _network;
        private CoopExit _exit;

        [SetUp]
        public void SetUp()
        {
            _calls.Clear();
            _session = new CoopSession();
            _network = new FakeNetwork(_calls, _session);
            _lobby = new FakeLobby(_calls, _session);
            _scenes = new FakeScenes(_calls, _session, _lobby);
            _exit = new CoopExit(_network, _lobby, _session, _scenes);
        }

        [Test]
        public void TheNetworkStopsBeforeTheLobbyIsLeftTheSessionEndsAndTheMenuLoads()
        {
            _session.Join(NetTransportKind.Steam, "1");
            _session.TakeRequest();

            _exit.ToMenu();

            Assert.That(_calls, Is.EqualTo(new[]
            {
                "network.stop active=True",
                "lobby.leave active=True",
                "scene.load Menu MenuState active=False lobby=None",
            }));
        }

        [Test]
        public void AClientWhoLeavesCanHostTheNextGame()
        {
            // The bug that started this: a client left, made a lobby of their own and was still a client.
            _session.Join(NetTransportKind.Steam, "1");
            _session.TakeRequest();
            _exit.ToMenu();

            _session.Host(NetTransportKind.Steam);

            Assert.That(_session.Role, Is.EqualTo(CoopRole.Host));
            Assert.That(_session.TakeRequest().Value.Address, Is.Empty);
        }

        [Test]
        public void LeavingTwiceDoesItOnce()
        {
            _session.Host(NetTransportKind.Kcp);

            _exit.ToMenu();
            _exit.ToMenu();

            Assert.That(_calls.FindAll(call => call.StartsWith("scene.load")).Count, Is.EqualTo(1));
            Assert.That(_calls.FindAll(call => call.StartsWith("network.stop")).Count, Is.EqualTo(1));
        }

        private sealed class FakeNetwork : ICoopNetwork
        {
            private readonly List<string> _calls;
            private readonly CoopSession _session;

            public FakeNetwork(List<string> calls, CoopSession session)
            {
                _calls = calls;
                _session = session;
            }

            public void Stop() => _calls.Add($"network.stop active={_session.IsActive}");
        }

        private sealed class FakeLobby : ILobby
        {
            private readonly List<string> _calls;
            private readonly CoopSession _session;

            public FakeLobby(List<string> calls, CoopSession session)
            {
                _calls = calls;
                _session = session;
            }

            public LobbyState State { get; private set; } = LobbyState.InLobby;
            public bool StoreAvailable => true;
            public IReadOnlyList<LobbyMember> Members => new LobbyMember[0];
            public bool IsOwner => false;
            public string ServerAddress => null;
            public IReadOnlyList<LobbyFriend> Friends => new LobbyFriend[0];

            public void Create()
            {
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
            }

            public void PublishServer(string address)
            {
            }

            public void RefreshFriends()
            {
            }

            public void Leave()
            {
                _calls.Add($"lobby.leave active={_session.IsActive}");
                State = LobbyState.None;
            }
        }

        private sealed class FakeScenes : ISceneLoader
        {
            private readonly List<string> _calls;
            private readonly CoopSession _session;
            private readonly FakeLobby _lobby;

            public FakeScenes(List<string> calls, CoopSession session, FakeLobby lobby)
            {
                _calls = calls;
                _session = session;
                _lobby = lobby;
            }

            public string Current => string.Empty;
            public bool IsLoading => false;

            public UniTask Load(string scene) => UniTask.CompletedTask;

            public UniTask Load<TState>(string scene) where TState : IGameState
            {
                _calls.Add($"scene.load {scene} {typeof(TState).Name} active={_session.IsActive} lobby={_lobby.State}");
                return UniTask.CompletedTask;
            }

            public UniTask LoadAdditive(string scene) => UniTask.CompletedTask;

            public UniTask UnloadAdditive(string scene) => UniTask.CompletedTask;
        }
    }
}
