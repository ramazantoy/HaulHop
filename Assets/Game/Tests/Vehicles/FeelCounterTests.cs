using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class FeelCounterTests
    {
        [Test]
        public void TheCountGoesUpByOne_AndWrapsAfterSeven()
        {
            Assert.That(FeelCounter.Next(0), Is.EqualTo(1));
            Assert.That(FeelCounter.Next(6), Is.EqualTo(7));
            Assert.That(FeelCounter.Next(7), Is.EqualTo(0));
        }

        [Test]
        public void AMovedCountIsAnEvent_AnUnmovedOneIsNot()
        {
            Assert.That(FeelCounter.Happened(3, 4), Is.True);
            Assert.That(FeelCounter.Happened(3, 3), Is.False);
        }

        [Test]
        public void TheWrapIsAnEventToo()
        {
            Assert.That(FeelCounter.Happened(7, 0), Is.True);
        }

        [Test]
        public void OnlyTheLowThreeBitsCount()
        {
            Assert.That(FeelCounter.Happened(1, 9), Is.False);
            Assert.That(FeelCounter.Happened(1, 10), Is.True);
        }
    }
}
