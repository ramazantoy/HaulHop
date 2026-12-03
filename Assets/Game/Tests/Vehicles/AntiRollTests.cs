using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class AntiRollTests
    {
        [Test]
        public void TheMoreCompressedSideIsPushedUp()
        {
            Assert.That(AntiRoll.Force(0.3f, 0.1f, 1000f), Is.EqualTo(200f).Within(0.001f));
            Assert.That(AntiRoll.Force(0.1f, 0.3f, 1000f), Is.EqualTo(-200f).Within(0.001f));
            Assert.That(AntiRoll.Force(0.2f, 0.2f, 1000f), Is.Zero);
        }

        [Test]
        public void WheelsPairUpByAxle()
        {
            var wheels = new[]
            {
                new WheelSpot(new Vector3(-1f, 0f, 2f), true, false, false),
                new WheelSpot(new Vector3(1f, 0f, 2f), true, false, false),
                new WheelSpot(new Vector3(1f, 0f, -1f), false, true, true),
                new WheelSpot(new Vector3(-1f, 0f, -1f), false, true, true),
            };
            var axles = AntiRoll.Axles(wheels);
            Assert.That(axles, Is.EqualTo(new[] { new Vector2Int(0, 1), new Vector2Int(3, 2) }));
        }

        [Test]
        public void AWheelWithoutPartnerIsLeftOut()
        {
            var wheels = new[]
            {
                new WheelSpot(new Vector3(-1f, 0f, 2f), true, false, false),
                new WheelSpot(new Vector3(1f, 0f, 1f), true, false, false),
                new WheelSpot(new Vector3(0f, 0f, -1f), false, true, true),
            };
            Assert.That(AntiRoll.Axles(wheels), Is.Empty);
        }
    }
}
