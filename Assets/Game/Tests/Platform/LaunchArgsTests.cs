using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Platform
{
    public sealed class LaunchArgsTests
    {
        [Test]
        public void TheLobbyIdFollowsTheConnectArgument()
        {
            var args = new[] { "HaulHop.exe", "-screen-width", "1280", "+connect_lobby", "109775241234567890" };

            Assert.That(LaunchArgs.ConnectLobby(args), Is.EqualTo(109775241234567890UL));
        }

        [Test]
        public void NoArgumentMeansNoLobby()
        {
            Assert.That(LaunchArgs.ConnectLobby(new[] { "HaulHop.exe", "-netjoin" }), Is.EqualTo(0UL));
            Assert.That(LaunchArgs.ConnectLobby(new string[0]), Is.EqualTo(0UL));
            Assert.That(LaunchArgs.ConnectLobby(null), Is.EqualTo(0UL));
        }

        [Test]
        public void AMissingOrBadValueMeansNoLobby()
        {
            Assert.That(LaunchArgs.ConnectLobby(new[] { "HaulHop.exe", "+connect_lobby" }), Is.EqualTo(0UL), "no value");
            Assert.That(LaunchArgs.ConnectLobby(new[] { "HaulHop.exe", "+connect_lobby", "abc" }), Is.EqualTo(0UL), "not a number");
            Assert.That(LaunchArgs.ConnectLobby(new[] { "HaulHop.exe", "+connect_lobby", "-5" }), Is.EqualTo(0UL), "negative");
        }

        [Test]
        public void TheArgumentNameMustMatchExactly()
        {
            Assert.That(LaunchArgs.ConnectLobby(new[] { "HaulHop.exe", "+connect", "42" }), Is.EqualTo(0UL));
        }
    }
}
