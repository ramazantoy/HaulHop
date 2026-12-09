using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class NetLabSceneTests
    {
        private const string SCENE = "Assets/Game/Scenes/NetLab.unity";

        [Test]
        public void TheManagerGivesEveryConnectionAPlayerSoTheClientReceivesTheScene()
        {
            // Mirror sends a scene's objects to a ready client only when its connection has a player. Re-running the scene's setup
            // script once wiped this and every joining client waited forever behind the loading screen.
            var text = File.ReadAllText(SCENE);
            Assert.That(text, Does.Contain("autoCreatePlayer: 1"));
            Assert.That(Regex.IsMatch(text, @"playerPrefab: \{fileID: [1-9]\d*, guid: [0-9a-f]{32}"), Is.True, "playerPrefab is not set");
        }
    }
}
