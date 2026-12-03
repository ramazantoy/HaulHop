using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class TractionControlTests
    {
        private const float Target = 0.3f;
        private const float Cut = 20f;
        private const float Recover = 2f;

        private static float Step(float factor, float slip, float drive, float dt = 0.1f) =>
            TractionControl.Step(factor, slip, drive, Target, Cut, Recover, dt);

        [Test]
        public void SpinOverTheTargetCutsInProportion()
        {
            Assert.That(Step(1f, 0.4f, 1f), Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(Step(1f, 0.5f, 1f), Is.EqualTo(0.6f).Within(0.001f));
        }

        [Test]
        public void TheCutStopsAtZero() => Assert.That(Step(0.1f, 3f, 1f), Is.Zero);

        [Test]
        public void AGrippingWheelGetsItsShareBackSlowly()
        {
            Assert.That(Step(0.5f, 0.2f, 1f), Is.EqualTo(0.7f).Within(0.001f));
            Assert.That(Step(0.95f, 0f, 1f), Is.EqualTo(1f));
        }

        [Test]
        public void InReverseOnlyBackwardSpinCounts()
        {
            Assert.That(Step(1f, -0.5f, -1f), Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(Step(0.5f, 0.5f, -1f), Is.EqualTo(0.7f).Within(0.001f), "braking slip while reversing is not spin");
        }

        [Test]
        public void ZeroCutTurnsItOff() =>
            Assert.That(TractionControl.Step(0.2f, 5f, 1f, Target, 0f, Recover, 0.1f), Is.EqualTo(1f));
    }
}
