using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class SteeringTests
    {
        [Test]
        public void FullLockAtStandstill() =>
            Assert.That(Steering.TargetAngle(1f, 0f, 20f, 30f, 10f), Is.EqualTo(30f).Within(0.001f));

        [Test]
        public void TheAngleShrinksWithSpeedInEitherDirection()
        {
            Assert.That(Steering.TargetAngle(-1f, 10f, 20f, 30f, 10f), Is.EqualTo(-20f).Within(0.001f));
            Assert.That(Steering.TargetAngle(1f, -20f, 20f, 30f, 10f), Is.EqualTo(10f).Within(0.001f));
            Assert.That(Steering.TargetAngle(1f, 40f, 20f, 30f, 10f), Is.EqualTo(10f).Within(0.001f));
        }

        [Test]
        public void InputIsClamped() =>
            Assert.That(Steering.TargetAngle(3f, 0f, 20f, 30f, 10f), Is.EqualTo(30f).Within(0.001f));

        [Test]
        public void TheWheelsTurnAtALimitedRate()
        {
            Assert.That(Steering.Step(0f, 30f, 100f, 0.1f), Is.EqualTo(10f).Within(0.001f));
            Assert.That(Steering.Step(25f, 30f, 100f, 0.1f), Is.EqualTo(30f).Within(0.001f));
            Assert.That(Steering.Step(0f, -30f, 100f, 0.1f), Is.EqualTo(-10f).Within(0.001f));
        }
    }
}
