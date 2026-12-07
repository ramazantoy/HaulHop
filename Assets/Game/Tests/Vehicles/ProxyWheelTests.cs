using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class ProxyWheelTests
    {
        [Test]
        public void TheWheelHangsByWhatTheSuspensionIsNotCompressed()
        {
            var spot = new Vector3(1f, 0f, 2f);

            Assert.That(ProxyWheel.Centre(spot, 0.4f, 1f), Is.EqualTo(spot));
            Assert.That(ProxyWheel.Centre(spot, 0.4f, 0f).y, Is.EqualTo(-0.4f).Within(0.0001f));
            Assert.That(ProxyWheel.Centre(spot, 0.4f, 0.75f).y, Is.EqualTo(-0.1f).Within(0.0001f));
            Assert.That(ProxyWheel.Centre(spot, 0.4f, 3f), Is.EqualTo(spot));
        }

        [Test]
        public void TheWheelRollsByTheGroundItCovers()
        {
            var circumference = 2f * Mathf.PI * 0.5f;

            Assert.That(ProxyWheel.Roll(0f, circumference * 0.25f, 0.5f), Is.EqualTo(90f).Within(0.01f));
            Assert.That(ProxyWheel.Roll(0f, -circumference * 0.25f, 0.5f), Is.EqualTo(270f).Within(0.01f));
        }

        [Test]
        public void SteeringTurnsTheRollingWheel()
        {
            var forward = ProxyWheel.Rotation(90f, 0f) * Vector3.forward;
            var up = ProxyWheel.Rotation(90f, 90f) * Vector3.up;

            Assert.That(Vector3.Distance(forward, Vector3.right), Is.LessThan(0.0001f));
            Assert.That(Vector3.Distance(up, Vector3.right), Is.LessThan(0.0001f), "rolled forward, then steered");
        }
    }
}
