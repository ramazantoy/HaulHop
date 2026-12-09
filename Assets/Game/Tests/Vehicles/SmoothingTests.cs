using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class SmoothingTests
    {
        [Test]
        public void ItMovesTowardsTheTarget_WithoutReachingOrPassingItInOneStep()
        {
            var up = Smoothing.Step(0f, 1f, 5f, 5f, 0.1f);
            var down = Smoothing.Step(1f, 0f, 5f, 5f, 0.1f);

            Assert.That(up, Is.GreaterThan(0f).And.LessThan(1f));
            Assert.That(down, Is.GreaterThan(0f).And.LessThan(1f));
        }

        [Test]
        public void RisingAndFallingUseTheirOwnRate()
        {
            var up = Smoothing.Step(0f, 1f, 10f, 1f, 0.1f);
            var down = 1f - Smoothing.Step(1f, 0f, 10f, 1f, 0.1f);

            Assert.That(up, Is.GreaterThan(down * 5f));
        }

        [Test]
        public void ARateOfZeroJumpsToTheTarget()
        {
            Assert.That(Smoothing.Step(0.2f, 0.9f, 0f, 3f, 0.016f), Is.EqualTo(0.9f));
            Assert.That(Smoothing.Step(0.9f, 0.2f, 3f, 0f, 0.016f), Is.EqualTo(0.2f));
        }

        [Test]
        public void ARealFrameStepDependsOnTheFrameTime_NotOnItsCount()
        {
            var once = Smoothing.Step(0f, 1f, 4f, 4f, 0.2f);
            var twice = Smoothing.Step(Smoothing.Step(0f, 1f, 4f, 4f, 0.1f), 1f, 4f, 4f, 0.1f);

            Assert.That(twice, Is.EqualTo(once).Within(0.0001f));
        }
    }
}
