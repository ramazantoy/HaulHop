using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class LeverRuleTests
    {
        private const float Hold = 0.5f;

        [Test]
        public void ItStartsOff()
        {
            var lever = new LeverRule();
            Assert.That(lever.Step(false, 0f, Hold), Is.False);
        }

        [Test]
        public void ComingOntoItPullsItAndStayingKeepsItPulled()
        {
            var lever = new LeverRule();
            Assert.That(lever.Step(true, 1f, Hold), Is.True);
            Assert.That(lever.Step(true, 2f, Hold), Is.True, "still on it: not pulled back");
            Assert.That(lever.Step(true, 9f, Hold), Is.True);
        }

        [Test]
        public void LeavingDoesNotPullItBack()
        {
            var lever = new LeverRule();
            lever.Step(true, 1f, Hold);
            Assert.That(lever.Step(false, 5f, Hold), Is.True);
        }

        [Test]
        public void ComingOntoItAgainPullsItBack()
        {
            var lever = new LeverRule();
            lever.Step(true, 1f, Hold);
            lever.Step(false, 5f, Hold);
            Assert.That(lever.Step(true, 6f, Hold), Is.False);
            lever.Step(false, 8f, Hold);
            Assert.That(lever.Step(true, 9f, Hold), Is.True);
        }

        [Test]
        public void ABounceInsideTheHoldCountsOnce()
        {
            var lever = new LeverRule();
            lever.Step(true, 1f, Hold);
            lever.Step(false, 1.1f, Hold);
            Assert.That(lever.Step(true, 1.3f, Hold), Is.True, "off the lever for 0.2 s, less than the hold: the same stay");
        }

        [Test]
        public void EachLeverHasItsOwnState()
        {
            var levers = new LeverRule[2];
            levers[0].Step(true, 1f, Hold);
            Assert.That(levers[0].On, Is.True);
            Assert.That(levers[1].On, Is.False);
        }
    }
}
