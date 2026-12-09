using HaulHop.Network;
using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class FeelStaleRuleTests
    {
        private static VehicleFeel Busy() => FeelFixture.Feel(speed: 15f, throttle: 1f, rpm: 0.8f, skid: 0.7f, boosting: true, nitro: 0.5f, jumps: 2,
            landings: 3, landingSpeed: 6f, impacts: 4, impactSpeed: 5f);

        [Test]
        public void AGoodLinkLeavesTheFeelAlone()
        {
            var feel = Busy();

            var result = FeelStaleRule.Apply(LinkState.Ok, feel);

            Assert.That(result.Speed, Is.EqualTo(15f));
            Assert.That(result.Throttle, Is.EqualTo(1f));
            Assert.That(result.Boosting, Is.True);
        }

        [TestCase(LinkState.Stalled)]
        [TestCase(LinkState.Lost)]
        [TestCase(LinkState.Failed)]
        public void ABadLinkMakesTheVehicleIdle(LinkState link)
        {
            var result = FeelStaleRule.Apply(link, Busy());

            Assert.That(result.Speed, Is.Zero);
            Assert.That(result.Throttle, Is.Zero);
            Assert.That(result.Rpm, Is.Zero);
            Assert.That(result.Skid, Is.Zero);
            Assert.That(result.Boosting, Is.False);
            Assert.That(result.Parked, Is.True);
        }

        [Test]
        public void TheCountsAreKept()
        {
            var result = FeelStaleRule.Apply(LinkState.Stalled, Busy());

            Assert.That(result.JumpCount, Is.EqualTo(2));
            Assert.That(result.LandingCount, Is.EqualTo(3));
            Assert.That(result.ImpactCount, Is.EqualTo(4));
        }

        [Test]
        public void OnlyAGoneLinkSilencesTheLoops()
        {
            Assert.That(FeelStaleRule.Silences(LinkState.Ok), Is.False);
            Assert.That(FeelStaleRule.Silences(LinkState.Stalled), Is.False);
            Assert.That(FeelStaleRule.Silences(LinkState.Lost), Is.True);
            Assert.That(FeelStaleRule.Silences(LinkState.Failed), Is.True);
        }
    }
}
