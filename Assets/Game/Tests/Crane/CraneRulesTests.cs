using HaulHop.Crane;
using NUnit.Framework;

namespace HaulHop.Tests.Crane
{
    public sealed class CraneRulesTests
    {
        private static readonly CraneLimits _limits = new CraneLimits(40f, 20f, 1.5f, 14f, 60f, 0.35f, 9f);

        [Test]
        public void EveryAxisMovesAtItsRate()
        {
            var next = CraneRules.Step(new CraneState(0f, 30f, 4f, false), new CraneControls(1f, 1f, 1f, false), _limits, 0.5f);

            Assert.That(next.Yaw, Is.EqualTo(20f).Within(0.001f));
            Assert.That(next.Pitch, Is.EqualTo(40f).Within(0.001f));
            Assert.That(next.CableLength, Is.EqualTo(3.25f).Within(0.001f), "reeling in shortens the cable");
        }

        [Test]
        public void ThePitchStaysInItsRange()
        {
            var state = new CraneState(0f, 30f, 4f, false);

            Assert.That(CraneRules.Step(state, new CraneControls(0f, 1f, 0f, false), _limits, 10f).Pitch, Is.EqualTo(60f));
            Assert.That(CraneRules.Step(state, new CraneControls(0f, -1f, 0f, false), _limits, 10f).Pitch, Is.EqualTo(14f));
        }

        [Test]
        public void TheCableStaysInItsRange()
        {
            var state = new CraneState(0f, 30f, 4f, false);

            Assert.That(CraneRules.Step(state, new CraneControls(0f, 0f, 1f, false), _limits, 10f).CableLength, Is.EqualTo(0.35f));
            Assert.That(CraneRules.Step(state, new CraneControls(0f, 0f, -1f, false), _limits, 10f).CableLength, Is.EqualTo(9f));
        }

        [Test]
        public void TheTurretTurnsPastTheBackAndWraps()
        {
            var next = CraneRules.Step(new CraneState(170f, 30f, 4f, false), new CraneControls(1f, 0f, 0f, false), _limits, 0.5f);

            Assert.That(next.Yaw, Is.EqualTo(-170f).Within(0.001f));
        }

        [Test]
        public void AnAxisBeyondOneIsNoFaster()
        {
            var next = CraneRules.Step(new CraneState(0f, 30f, 4f, false), new CraneControls(3f, 0f, 0f, false), _limits, 0.5f);

            Assert.That(next.Yaw, Is.EqualTo(20f).Within(0.001f));
        }

        [Test]
        public void ThePressTogglesTheMagnetAndNothingElseDoes()
        {
            var off = new CraneState(0f, 30f, 4f, false);
            var on = CraneRules.Step(off, new CraneControls(0f, 0f, 0f, true), _limits, 0.02f);

            Assert.That(on.MagnetOn, Is.True);
            Assert.That(CraneRules.Step(on, CraneControls.Idle, _limits, 0.02f).MagnetOn, Is.True);
            Assert.That(CraneRules.Step(on, new CraneControls(0f, 0f, 0f, true), _limits, 0.02f).MagnetOn, Is.False);
        }
    }
}
