using HaulHop.Crane;
using NUnit.Framework;

namespace HaulHop.Tests.Crane
{
    public sealed class CraneFeelTests
    {
        private static readonly CraneLimits _limits = new CraneLimits(40f, 20f, 2f, 10f, 60f, 1f, 9f);

        private static CraneState State(float yaw = 0f, float pitch = 30f, float cable = 4f, bool magnet = false) =>
            new CraneState(yaw, pitch, cable, magnet);

        [Test]
        public void TheFirstStepOnlyLearnsTheState()
        {
            var tracker = new CraneFeelTracker();

            var feel = tracker.Step(State(yaw: 90f, magnet: true), true, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.Zero);
            Assert.That(feel.Winch, Is.Zero);
            Assert.That(feel.SwitchedOn || feel.Gripped, Is.False, "no event from a crane that was already so");
            Assert.That(feel.MagnetOn && feel.Holding, Is.True, "but the state it is in is reported");
        }

        [Test]
        public void SpeedIsTheShareOfTheFullRate()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var feel = tracker.Step(State(yaw: 2f), false, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.EqualTo(0.5f).Within(0.001f), "20 deg/s of 40");
        }

        [Test]
        public void TheBoomCountsToo()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var feel = tracker.Step(State(pitch: 31f), false, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.EqualTo(0.5f).Within(0.001f), "10 deg/s of 20");
        }

        [Test]
        public void ATurnAcrossTheBackIsASmallTurn()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(yaw: 179f), false, _limits, 0.1f);

            var feel = tracker.Step(State(yaw: -179f), false, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.EqualTo(0.5f).Within(0.001f), "2 degrees, not 358");
        }

        [Test]
        public void StandingStillIsSilent()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var feel = tracker.Step(State(), false, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.Zero);
            Assert.That(feel.Winch, Is.Zero);
        }

        [Test]
        public void SpeedNeverPassesOne()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var feel = tracker.Step(State(yaw: 90f, cable: 9f), false, _limits, 0.1f);

            Assert.That(feel.Hydraulic, Is.EqualTo(1f));
            Assert.That(feel.Winch, Is.EqualTo(1f));
        }

        [Test]
        public void TheCableSaysWhichWayItRuns()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(cable: 4f), false, _limits, 0.1f);

            var paying = tracker.Step(State(cable: 4.1f), false, _limits, 0.1f);
            var reeling = tracker.Step(State(cable: 3.9f), false, _limits, 0.1f);

            Assert.That(paying.Reeling, Is.False);
            Assert.That(reeling.Reeling, Is.True);
            Assert.That(reeling.Winch, Is.EqualTo(1f).Within(0.001f), "0.2 m in 0.1 s is 2 m/s, the full rate");
        }

        [Test]
        public void TheMagnetsSwitchIsAnEventOnce()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var on = tracker.Step(State(magnet: true), false, _limits, 0.1f);
            var still = tracker.Step(State(magnet: true), false, _limits, 0.1f);
            var off = tracker.Step(State(), false, _limits, 0.1f);

            Assert.That(on.SwitchedOn, Is.True);
            Assert.That(still.SwitchedOn || still.SwitchedOff, Is.False);
            Assert.That(off.SwitchedOff, Is.True);
        }

        [Test]
        public void GrippingAndLettingGoAreEventsOnce()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(magnet: true), false, _limits, 0.1f);

            var grip = tracker.Step(State(magnet: true), true, _limits, 0.1f);
            var holding = tracker.Step(State(magnet: true), true, _limits, 0.1f);
            var release = tracker.Step(State(magnet: true), false, _limits, 0.1f);

            Assert.That(grip.Gripped, Is.True);
            Assert.That(holding.Gripped || holding.Released, Is.False);
            Assert.That(release.Released, Is.True);
        }

        [Test]
        public void ANoTimeStepMovesNothing()
        {
            var tracker = new CraneFeelTracker();
            tracker.Step(State(), false, _limits, 0.1f);

            var feel = tracker.Step(State(yaw: 30f), false, _limits, 0f);

            Assert.That(feel.Hydraulic, Is.Zero);
        }
    }
}
