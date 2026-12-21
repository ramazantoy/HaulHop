using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class PingDisplayTests
    {
        private const int Fair = 80;
        private const int Poor = 150;

        [TestCase(0.0)]
        [TestCase(-0.01)]
        public void NoTimeYetIsNoSample(double rtt)
        {
            Assert.That(PingDisplay.Of(rtt, Fair, Poor).HasSample, Is.False);
        }

        [Test]
        public void ATimeIsShownInRoundedMilliseconds()
        {
            var reading = PingDisplay.Of(0.0424, Fair, Poor);
            Assert.That(reading.HasSample, Is.True);
            Assert.That(reading.Ms, Is.EqualTo(42));
            Assert.That(PingDisplay.Of(0.0426, Fair, Poor).Ms, Is.EqualTo(43));
        }

        [TestCase(0.001, PingBand.Good)]
        [TestCase(0.079, PingBand.Good)]
        [TestCase(0.080, PingBand.Fair)]
        [TestCase(0.149, PingBand.Fair)]
        [TestCase(0.150, PingBand.Poor)]
        [TestCase(0.900, PingBand.Poor)]
        public void TheBandChangesAtTheThresholds(double rtt, PingBand expected)
        {
            Assert.That(PingDisplay.Of(rtt, Fair, Poor).Band, Is.EqualTo(expected));
        }

        [Test]
        public void TheBandFollowsTheRoundedMilliseconds()
        {
            // 79.6 ms shows as 80, so it must not still read as good.
            Assert.That(PingDisplay.Of(0.0796, Fair, Poor).Band, Is.EqualTo(PingBand.Fair));
        }
    }
}
