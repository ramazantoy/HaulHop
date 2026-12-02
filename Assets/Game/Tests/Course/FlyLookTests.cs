using HaulHop.Fly;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class FlyLookTests
    {
        [Test]
        public void LookingRightTurnsTheHeadingRight() =>
            Assert.That(FlyLook.Turn(10f, 0f, new Vector2(5f, 0f), 2f, 85f).yaw, Is.EqualTo(20f).Within(0.001f));

        [Test]
        public void TheHeadingWrapsPastZeroAndFull()
        {
            Assert.That(FlyLook.Turn(5f, 0f, new Vector2(-10f, 0f), 1f, 85f).yaw, Is.EqualTo(355f).Within(0.001f));
            Assert.That(FlyLook.Turn(355f, 0f, new Vector2(10f, 0f), 1f, 85f).yaw, Is.EqualTo(5f).Within(0.001f));
        }

        [Test]
        public void LookingUpTipsTheCameraUp() =>
            Assert.That(FlyLook.Turn(0f, 0f, new Vector2(0f, 10f), 1f, 85f).pitch, Is.EqualTo(-10f).Within(0.001f));

        [Test]
        public void TheTiltStopsAtTheLimit()
        {
            Assert.That(FlyLook.Turn(0f, 80f, new Vector2(0f, -100f), 1f, 85f).pitch, Is.EqualTo(85f));
            Assert.That(FlyLook.Turn(0f, -80f, new Vector2(0f, 100f), 1f, 85f).pitch, Is.EqualTo(-85f));
        }

        [Test]
        public void ForwardFliesAlongTheLookDirection()
        {
            var up = FlyLook.Move(Quaternion.Euler(-90f, 0f, 0f), new Vector2(0f, 1f), 10f, 0.5f);
            Assert.That((up - new Vector3(0f, 5f, 0f)).magnitude, Is.LessThan(0.001f));
        }

        [Test]
        public void SidewaysStaysLevelWhenLookingDown()
        {
            var side = FlyLook.Move(Quaternion.Euler(60f, 90f, 0f), new Vector2(1f, 0f), 10f, 1f);
            Assert.That(side.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(side.z, Is.EqualTo(-10f).Within(0.001f));
        }

        [Test]
        public void NoInputDoesNotMove() =>
            Assert.That(FlyLook.Move(Quaternion.identity, Vector2.zero, 30f, 1f), Is.EqualTo(Vector3.zero));
    }
}
