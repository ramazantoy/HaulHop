using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class FinishRuleTests
    {
        private const float Hold = 1f;

        [Test]
        public void BothOnTheirPlatesForTheHoldEndsTheCourse()
        {
            var rule = new FinishRule(Hold);
            Assert.That(rule.Step(true, true, 0.6f), Is.False);
            Assert.That(rule.Step(true, true, 0.4f), Is.True);
        }

        [Test]
        public void OneVehicleAloneNeverEndsIt()
        {
            var rule = new FinishRule(Hold);
            Assert.That(rule.Step(true, false, 10f), Is.False);
            Assert.That(rule.Step(false, true, 10f), Is.False);
        }

        [Test]
        public void ALeavingVehicleStartsTheWaitOver()
        {
            var rule = new FinishRule(Hold);
            rule.Step(true, true, 0.9f);
            rule.Step(true, false, 0.1f);
            Assert.That(rule.Step(true, true, 0.9f), Is.False, "a bounce over a plate does not count");
            Assert.That(rule.Step(true, true, 0.2f), Is.True);
        }

        [Test]
        public void OnceFinishedItStaysFinished()
        {
            var rule = new FinishRule(Hold);
            rule.Step(true, true, 2f);
            Assert.That(rule.Step(false, false, 0.1f), Is.True);
            Assert.That(rule.Finished, Is.True);
        }
    }
}
