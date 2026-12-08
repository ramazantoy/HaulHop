using System.Collections.Generic;
using HaulHop.Lobby;
using HaulHop.Platform;
using MessagePipe;
using NUnit.Framework;

namespace HaulHop.Tests.Lobby
{
    public sealed class LocalLobbyTests
    {
        private sealed class Profile : IPlayerProfile
        {
            public string DisplayName => "Ada";
            public bool HasName => true;
            public PlayerAvatar Avatar => null;
        }

        private sealed class Recorder : IPublisher<LobbyChanged>
        {
            public readonly List<LobbyState> States = new List<LobbyState>();

            public void Publish(LobbyChanged message) => States.Add(message.State);
        }

        private static LocalLobby Make(out Recorder recorder)
        {
            recorder = new Recorder();
            return new LocalLobby(new Profile(), recorder);
        }

        [Test]
        public void ItStartsOutsideALobbyWithoutAStore()
        {
            var lobby = Make(out _);

            Assert.That(lobby.State, Is.EqualTo(LobbyState.None));
            Assert.That(lobby.StoreAvailable, Is.False);
            Assert.That(lobby.Members, Is.Empty);
            Assert.That(lobby.IsOwner, Is.False);
        }

        [Test]
        public void CreatingMakesTheLocalPlayerTheReadyOwner()
        {
            var lobby = Make(out var recorder);

            lobby.Create();

            Assert.That(lobby.State, Is.EqualTo(LobbyState.InLobby));
            Assert.That(lobby.IsOwner, Is.True);
            Assert.That(lobby.Members.Count, Is.EqualTo(1));
            Assert.That(lobby.Members[0].Name, Is.EqualTo("Ada"));
            Assert.That(lobby.Members[0].IsOwner && lobby.Members[0].Ready, Is.True);
            Assert.That(recorder.States, Is.EqualTo(new[] { LobbyState.InLobby }));
            Assert.That(LobbyRules.CanStart(lobby.Members, lobby.IsOwner), Is.False, "a vehicle has to be picked first");
        }

        [Test]
        public void CreatingTwiceChangesNothing()
        {
            var lobby = Make(out var recorder);
            lobby.Create();

            lobby.Create();

            Assert.That(recorder.States.Count, Is.EqualTo(1));
        }

        [Test]
        public void TheServerAddressIsKeptUntilTheLobbyIsLeft()
        {
            var lobby = Make(out var recorder);
            lobby.Create();

            lobby.PublishServer("host");
            Assert.That(lobby.ServerAddress, Is.EqualTo("host"));

            lobby.Leave();
            Assert.That(lobby.ServerAddress, Is.Null);
            Assert.That(lobby.State, Is.EqualTo(LobbyState.None));
            Assert.That(lobby.Members, Is.Empty);
            Assert.That(recorder.States[recorder.States.Count - 1], Is.EqualTo(LobbyState.None));
        }

        [Test]
        public void ThePickedVehicleIsKeptAndForgottenWithTheLobby()
        {
            var lobby = Make(out var recorder);
            lobby.Create();
            Assert.That(lobby.Members[0].Vehicle, Is.EqualTo(LobbyVehicle.None));
            Assert.That(LobbyRules.CanStart(lobby.Members, lobby.IsOwner), Is.False);

            lobby.SetVehicle(LobbyVehicle.Buggy);

            Assert.That(lobby.Members[0].Vehicle, Is.EqualTo(LobbyVehicle.Buggy));
            Assert.That(lobby.Members[0].IsOwner, Is.True);
            Assert.That(LobbyRules.CanStart(lobby.Members, lobby.IsOwner), Is.True);
            Assert.That(recorder.States.Count, Is.EqualTo(2));

            lobby.Leave();
            lobby.Create();
            Assert.That(lobby.Members[0].Vehicle, Is.EqualTo(LobbyVehicle.None));
        }

        [Test]
        public void PickingOutsideALobbyIsIgnored()
        {
            var lobby = Make(out var recorder);

            lobby.SetVehicle(LobbyVehicle.Truck);

            Assert.That(recorder.States, Is.Empty);
        }

        [Test]
        public void ALobbyMadeAfterLeavingIsOwnedAndStartsClean()
        {
            // A player who left a game makes a new lobby: nothing of the old one is left, and they own it.
            var lobby = Make(out _);
            lobby.Create();
            lobby.PublishServer("old-host");
            lobby.Leave();

            lobby.Create();

            Assert.That(lobby.IsOwner, Is.True);
            Assert.That(lobby.ServerAddress, Is.Null);
            Assert.That(lobby.Members.Count, Is.EqualTo(1));
            Assert.That(lobby.Members[0].IsOwner, Is.True);
        }

        [Test]
        public void PublishingOutsideALobbyAndLeavingTwiceAreIgnored()
        {
            var lobby = Make(out var recorder);

            lobby.PublishServer("host");
            lobby.Leave();

            Assert.That(lobby.ServerAddress, Is.Null);
            Assert.That(recorder.States, Is.Empty);
        }
    }
}
