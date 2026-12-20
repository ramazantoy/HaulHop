using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class SeesawRuleTests
    {
        private const float Dt = 0.1f;
        private const float Settle = 0.3f;
        private const float Hold = 0.5f;
        private const float Flip = 0.5f;
        private const float Return = 1f;

        private static bool Step(ref SeesawRule rule, bool crate) => rule.Step(crate, Dt, Settle, Hold, Flip, Return);

        private static int Run(ref SeesawRule rule, bool crate, int steps)
        {
            var launches = 0;
            for (var i = 0; i < steps; i++)
            {
                if (Step(ref rule, crate)) launches++;
            }
            return launches;
        }

        [Test]
        public void ItLiesAtRestWithoutACrate()
        {
            var rule = new SeesawRule();
            Assert.That(Run(ref rule, false, 20), Is.Zero);
            Assert.That(rule.Tip, Is.Zero);
        }

        [Test]
        public void ACrateMustSettleBeforeItTips()
        {
            var rule = new SeesawRule();
            Run(ref rule, true, 2);
            Assert.That(rule.Tip, Is.Zero, "0.2 s on the board");
            Run(ref rule, true, 1);
            Assert.That(rule.Tip, Is.GreaterThan(0f), "0.3 s");
        }

        [Test]
        public void ACrateThatBouncesOffDoesNotTipIt()
        {
            var rule = new SeesawRule();
            for (var i = 0; i < 5; i++)
            {
                Run(ref rule, true, 2);
                Run(ref rule, false, 1);
            }
            Assert.That(rule.Tip, Is.Zero);
        }

        [Test]
        public void TheLaunchIsTheStepTheTipBegins()
        {
            var rule = new SeesawRule();
            Assert.That(Run(ref rule, true, 2), Is.Zero);
            Assert.That(Step(ref rule, true), Is.True);
            Assert.That(rule.Tip, Is.EqualTo(Dt / Flip).Within(1e-5f));
        }

        [Test]
        public void ItLaunchesOncePerTipEvenWithTheCrateStayingOn()
        {
            var rule = new SeesawRule();
            Assert.That(Run(ref rule, true, 40), Is.EqualTo(1));
            Assert.That(rule.Tip, Is.EqualTo(1f));
        }

        [Test]
        public void ItStaysTippedWhileTheCrateIsGoneForLessThanTheHold()
        {
            var rule = new SeesawRule();
            Run(ref rule, true, 20);
            Run(ref rule, false, 4);
            Assert.That(rule.Tip, Is.EqualTo(1f));
        }

        [Test]
        public void ItGoesBackOnceTheCrateIsGone()
        {
            var rule = new SeesawRule();
            Run(ref rule, true, 20);
            Run(ref rule, false, 5 + 10);
            Assert.That(rule.Tip, Is.Zero.Within(1e-5f));
        }

        [Test]
        public void ItLaunchesAgainAfterItHasGoneBackToRest()
        {
            var rule = new SeesawRule();
            Run(ref rule, true, 20);
            Run(ref rule, false, 30);
            Assert.That(Run(ref rule, true, 20), Is.EqualTo(1));
        }

        [Test]
        public void AHalfWayBackBoardTipsAgainWithoutLaunching()
        {
            var rule = new SeesawRule();
            Run(ref rule, true, 20);
            Run(ref rule, false, 10);
            Assert.That(rule.Tip, Is.GreaterThan(0f).And.LessThan(1f));
            Assert.That(Run(ref rule, true, 20), Is.Zero);
            Assert.That(rule.Tip, Is.EqualTo(1f));
        }
    }
}
