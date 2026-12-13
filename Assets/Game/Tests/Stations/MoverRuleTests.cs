using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class MoverRuleTests
    {
        private const float Travel = 2f;

        [Test]
        public void ItOpensAtTheSpeedOfTheTravelTime() =>
            Assert.That(MoverRule.Step(0f, true, false, 0.5f, Travel), Is.EqualTo(0.25f).Within(1e-5f));

        [Test]
        public void ItShutsTheSameWay() =>
            Assert.That(MoverRule.Step(1f, false, false, 0.5f, Travel), Is.EqualTo(0.75f).Within(1e-5f));

        [Test]
        public void ItStopsAtTheEnds()
        {
            Assert.That(MoverRule.Step(0.9f, true, false, 5f, Travel), Is.EqualTo(1f));
            Assert.That(MoverRule.Step(0.1f, false, false, 5f, Travel), Is.Zero);
        }

        [Test]
        public void SomethingInTheWayStopsItShutting() =>
            Assert.That(MoverRule.Step(0.6f, false, true, 0.5f, Travel), Is.EqualTo(0.6f));

        [Test]
        public void SomethingInTheWayDoesNotStopItOpening() =>
            Assert.That(MoverRule.Step(0.6f, true, true, 0.5f, Travel), Is.EqualTo(0.85f).Within(1e-5f));

        [Test]
        public void ItTakesTheTravelTimeToOpenFully()
        {
            var open = 0f;
            for (var i = 0; i < 100; i++) open = MoverRule.Step(open, true, false, 0.02f, Travel);
            Assert.That(open, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void ANoTimeTravelJumpsToTheEnd() =>
            Assert.That(MoverRule.Step(0f, true, false, 0.02f, 0f), Is.EqualTo(1f));
    }
}
