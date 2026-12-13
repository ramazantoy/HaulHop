using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class GameplaySceneTests
    {
        private const string SCENE = "Assets/Game/Scenes/Gameplay.unity";

        [Test]
        public void TheManagerGivesEveryConnectionAPlayerSoTheClientReceivesTheScene()
        {
            // The same trap as in the network trial's scene: without a player per connection a joining client never gets the world.
            var text = File.ReadAllText(SCENE);
            Assert.That(text, Does.Contain("autoCreatePlayer: 1"));
            Assert.That(Regex.IsMatch(text, @"playerPrefab: \{fileID: [1-9]\d*, guid: [0-9a-f]{32}"), Is.True, "playerPrefab is not set");
        }

        [Test]
        public void TheScopeIsWiredToTheMechanisms()
        {
            var text = File.ReadAllText(SCENE);
            Assert.That(Regex.IsMatch(text, @"_stations: \{fileID: [1-9]\d*\}"), Is.True, "the scope's reference to the mechanisms' network state");
            Assert.That(Regex.IsMatch(text, @"_stationsConfig: \{fileID: [1-9]\d*, guid: [0-9a-f]{32}"), Is.True, "the mechanisms' config");
        }

        [Test]
        public void TheRoomCarriesTheElevatorsPlatformsToTheClient()
        {
            // The platform has to be drawn from the same moment as the truck on it, so it travels with the vehicles.
            var text = File.ReadAllText(SCENE);
            Assert.That(Regex.IsMatch(text, @"_platformSyncs:\r?\n\s+- \{fileID: [1-9]\d*\}"), Is.True, "no sync for the platform");
        }
    }
}
