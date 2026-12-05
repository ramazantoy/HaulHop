using HaulHop.Crane;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Crane
{
    public sealed class RopeSwayTests
    {
        private const float Step = 0.02f;

        [Test]
        public void StillEndsGiveNoSwing()
        {
            var sway = Sway();
            var offset = Vector3.zero;
            for (var i = 0; i < 50; i++) offset = sway.Step(Vector3.zero, 1f, 1f, Step);

            Assert.That(offset.magnitude, Is.LessThan(0.0001f));
        }

        [Test]
        public void TheMiddleLagsWhenTheEndsStartMoving()
        {
            var sway = Sway();
            sway.Step(Vector3.zero, 1f, 1f, Step);

            var offset = sway.Step(new Vector3(0.1f, 0f, 0f), 1f, 1f, Step);

            Assert.That(offset.x, Is.LessThan(0f));
        }

        [Test]
        public void AtASteadySpeedTheLagDiesOut()
        {
            var sway = Sway();
            var offset = Vector3.zero;
            for (var i = 0; i < 500; i++) offset = sway.Step(new Vector3(i * 0.2f, 0f, 0f), 1f, 1f, Step);

            Assert.That(offset.magnitude, Is.LessThan(0.01f));
        }

        [Test]
        public void ATautRopeLosesItsSwingFasterThanASlackOne()
        {
            Assert.That(AfterAKick(0f), Is.LessThan(AfterAKick(1f) * 0.5f));
        }

        [Test]
        public void TheSwingIsNeverLongerThanItsLimit()
        {
            var sway = Sway();
            sway.Step(Vector3.zero, 1f, 0.3f, Step);

            Assert.That(sway.Step(new Vector3(2f, 0f, 0f), 1f, 0.3f, Step).magnitude, Is.LessThanOrEqualTo(0.3001f));
        }

        private static RopeSway Sway() => new RopeSway(20f, 2.5f, 12f);

        private static float AfterAKick(float slack)
        {
            var sway = Sway();
            var moved = new Vector3(0.5f, 0f, 0f);
            sway.Step(Vector3.zero, 1f, 1f, Step);
            sway.Step(moved, 1f, 1f, Step);
            var offset = Vector3.zero;
            for (var i = 0; i < 10; i++) offset = sway.Step(moved, slack, 1f, Step);
            return offset.magnitude;
        }
    }
}
