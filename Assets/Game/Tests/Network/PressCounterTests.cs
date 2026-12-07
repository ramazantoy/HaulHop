using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class PressCounterTests
    {
        [Test]
        public void PressesAreCountedBetweenTwoCounts()
        {
            Assert.That(PressCounter.Since(4, 4), Is.EqualTo(0));
            Assert.That(PressCounter.Since(4, PressCounter.Press(4)), Is.EqualTo(1));
            Assert.That(PressCounter.Since(4, 7), Is.EqualTo(3), "counts skipped by lost packets");
        }

        [Test]
        public void TheCountWraps()
        {
            Assert.That(PressCounter.Press(255), Is.EqualTo(0));
            Assert.That(PressCounter.Since(254, 1), Is.EqualTo(3));
        }

        [Test]
        public void AnOlderCountIsNoPress()
        {
            Assert.That(PressCounter.Since(7, 6), Is.EqualTo(0));
            Assert.That(PressCounter.Since(1, 254), Is.EqualTo(0));
        }
    }
}
