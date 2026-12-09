using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class ProxySpeedTests
    {
        [Test]
        public void AVehicleRollingAtASteadyPaceReachesThatSpeed()
        {
            var speed = 0f;
            for (var i = 0; i < 120; i++) speed = ProxySpeed.Next(speed, 0.2f, 0.02f, 8f, 3f);

            Assert.That(speed, Is.EqualTo(10f).Within(0.05f));
        }

        [Test]
        public void ANetworkStepInTheMiddleDoesNotMakeItStutter()
        {
            // The body moves in steps of 4 frames: 0.8 m then nothing three times. 10 m/s on average.
            var speed = 10f;
            var low = float.MaxValue;
            var high = float.MinValue;
            for (var i = 0; i < 80; i++)
            {
                speed = ProxySpeed.Next(speed, i % 4 == 0 ? 0.8f : 0f, 0.02f, 8f, 3f);
                if (i < 20) continue;
                low = System.Math.Min(low, speed);
                high = System.Math.Max(high, speed);
            }

            Assert.That(high - low, Is.LessThan(8f), "far less than the raw 40 to 0 swing");
        }

        [Test]
        public void BackingUpIsANegativeSpeed()
        {
            var speed = 0f;
            for (var i = 0; i < 120; i++) speed = ProxySpeed.Next(speed, -0.1f, 0.02f, 8f, 3f);

            Assert.That(speed, Is.LessThan(-4f));
        }

        [Test]
        public void APlacementStopsTheSpeed()
        {
            Assert.That(ProxySpeed.Next(12f, 40f, 0.02f, 8f, 3f), Is.Zero);
            Assert.That(ProxySpeed.Next(12f, -40f, 0.02f, 8f, 3f), Is.Zero);
        }

        [Test]
        public void NoTimeChangesNothing()
        {
            Assert.That(ProxySpeed.Next(7f, 1f, 0f, 8f, 3f), Is.EqualTo(7f));
        }
    }
}
