using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class DrivetrainTests
    {
        private const float Force = 1000f;
        private const float Max = 20f;
        private const float Reverse = 5f;
        private const float Brake = 3000f;
        private const float Rolling = 100f;

        private static DriveOutput Compute(float throttle, float speed) =>
            Drivetrain.Compute(throttle, speed, Force, Max, Reverse, Brake, Rolling);

        [Test]
        public void FullThrottleAtStandstillGivesFullForce()
        {
            var output = Compute(1f, 0f);
            Assert.That(output.Drive, Is.EqualTo(Force).Within(0.001f));
            Assert.That(output.Brake, Is.Zero);
            Assert.That(output.Rolling, Is.Zero);
        }

        [Test]
        public void ForceFallsOffTowardsTopSpeed()
        {
            Assert.That(Compute(1f, Max * 0.5f).Drive, Is.EqualTo(Force * 0.75f).Within(0.001f));
            Assert.That(Compute(1f, Max).Drive, Is.Zero);
            Assert.That(Compute(1f, Max * 2f).Drive, Is.Zero);
        }

        [Test]
        public void ThrottleAgainstTheMotionBrakes()
        {
            var output = Compute(-0.5f, 10f);
            Assert.That(output.Drive, Is.Zero);
            Assert.That(output.Brake, Is.EqualTo(Brake * 0.5f).Within(0.001f));
            Assert.That(Compute(1f, -3f).Brake, Is.EqualTo(Brake).Within(0.001f));
        }

        [Test]
        public void BackwardsAtStandstillReverses()
        {
            Assert.That(Compute(-1f, 0f).Drive, Is.EqualTo(-Force).Within(0.001f));
            Assert.That(Compute(-1f, -Reverse).Drive, Is.Zero);
        }

        [Test]
        public void BelowStopSpeedTheThrottleDrivesInsteadOfBraking()
        {
            var output = Compute(-1f, Drivetrain.StopSpeed * 0.5f);
            Assert.That(output.Brake, Is.Zero);
            Assert.That(output.Drive, Is.LessThan(0f));
        }

        [Test]
        public void CoastingRollsToAStop()
        {
            var output = Compute(0f, 10f);
            Assert.That(output.Drive, Is.Zero);
            Assert.That(output.Brake, Is.Zero);
            Assert.That(output.Rolling, Is.EqualTo(Rolling));
        }

        [Test]
        public void RpmRisesWithSpeedAndThrottle()
        {
            Assert.That(Compute(0f, 0f).Rpm, Is.Zero);
            Assert.That(Compute(1f, 0f).Rpm, Is.EqualTo(0.2f).Within(0.001f));
            Assert.That(Compute(1f, Max).Rpm, Is.EqualTo(1f).Within(0.001f));
            Assert.That(Compute(0f, -Reverse).Rpm, Is.EqualTo(0.8f).Within(0.001f));
        }
    }
}
