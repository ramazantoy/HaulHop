using HaulHop.Network;
using HaulHop.UI;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class RoomPhaseRuleTests
    {
        [Test]
        public void ItWaitsAloneAndUntilTheOtherPlayerIsReady()
        {
            Assert.That(RoomPhaseRule.Of(false, false), Is.EqualTo(RoomPhase.Waiting));
            Assert.That(RoomPhaseRule.Of(true, false), Is.EqualTo(RoomPhase.Waiting), "connected but the world has not arrived");
            Assert.That(RoomPhaseRule.Of(false, true), Is.EqualTo(RoomPhase.Waiting), "a ready flag left from a player who has gone");
        }

        [Test]
        public void ItRunsWhenTheOtherPlayerIsSeatedAndReady()
        {
            Assert.That(RoomPhaseRule.Of(true, true), Is.EqualTo(RoomPhase.Running));
        }

        [Test]
        public void TheDotsCountUpToThreeAndStartOver()
        {
            Assert.That(WaitingDots.Count(0f, 0.5f), Is.EqualTo(1));
            Assert.That(WaitingDots.Count(0.5f, 0.5f), Is.EqualTo(2));
            Assert.That(WaitingDots.Count(1.0f, 0.5f), Is.EqualTo(3));
            Assert.That(WaitingDots.Count(1.5f, 0.5f), Is.EqualTo(1));
        }
    }
}
