using HaulHop.Crane;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Crane
{
    public sealed class LoadLevelTests
    {
        private static Vector3 Level(Vector3 up, Vector3 forward, Vector3 heading, Vector3 spin, float tilt = 30f, float turn = 0f,
            float damping = 6f) =>
            LoadLevel.Acceleration(up, forward, heading, spin, tilt, turn, damping);

        [Test]
        public void ALevelLoadAtRestGetsNothing()
        {
            var acceleration = Level(Vector3.up, Vector3.forward, Vector3.forward, Vector3.zero, turn: 20f);

            Assert.That(acceleration.magnitude, Is.Zero.Within(1e-5f));
        }

        [Test]
        public void ATiltedLoadIsTurnedBackTowardsLevel()
        {
            // Tipped 30 degrees about +Z: the acceleration must turn it back the other way.
            var up = Quaternion.Euler(0f, 0f, 30f) * Vector3.up;

            var acceleration = Level(up, Vector3.forward, Vector3.forward, Vector3.zero, damping: 0f);
            var after = Quaternion.AngleAxis(acceleration.magnitude * Mathf.Rad2Deg * 0.01f, acceleration.normalized) * up;

            Assert.That(Vector3.Angle(after, Vector3.up), Is.LessThan(Vector3.Angle(up, Vector3.up)));
            Assert.That(acceleration.magnitude, Is.EqualTo(30f * Mathf.Sin(30f * Mathf.Deg2Rad)).Within(1e-3f));
        }

        [Test]
        public void SpinIsTakenOffInProportion()
        {
            var acceleration = Level(Vector3.up, Vector3.forward, Vector3.forward, new Vector3(0f, 2f, 0f));

            Assert.That(acceleration.y, Is.EqualTo(-12f).Within(1e-4f));
            Assert.That(acceleration.x, Is.Zero.Within(1e-5f));
        }

        [Test]
        public void ItDoesNotDependOnTheLengthOfUp()
        {
            var a = Level(new Vector3(1f, 2f, 0f), Vector3.forward, Vector3.forward, Vector3.zero);
            var b = Level(new Vector3(3f, 6f, 0f), Vector3.forward, Vector3.forward, Vector3.zero);

            Assert.That((a - b).magnitude, Is.Zero.Within(1e-4f));
        }

        [Test]
        public void APlankTurnedOffTheHeadingIsTurnedBackToIt()
        {
            // Its long axis points 20 degrees to the right of the heading (+Z): it must turn left, about -Y.
            var forward = Quaternion.Euler(0f, 20f, 0f) * Vector3.forward;

            var acceleration = Level(Vector3.up, forward, Vector3.forward, Vector3.zero, turn: 10f);

            Assert.That(acceleration.y, Is.EqualTo(-20f * Mathf.Deg2Rad * 10f).Within(1e-4f));
        }

        [Test]
        public void EndForEndIsAsGoodAsTheHeading()
        {
            // Pointing 160 degrees round is 20 degrees off the opposite end: the shorter turn, the other way.
            var forward = Quaternion.Euler(0f, 160f, 0f) * Vector3.forward;

            var acceleration = Level(Vector3.up, forward, Vector3.forward, Vector3.zero, turn: 10f);

            Assert.That(acceleration.y, Is.EqualTo(20f * Mathf.Deg2Rad * 10f).Within(1e-4f));
        }

        [Test]
        public void WithoutHeadingStiffnessTheHeadingIsIgnored()
        {
            var forward = Quaternion.Euler(0f, 60f, 0f) * Vector3.forward;

            var acceleration = Level(Vector3.up, forward, Vector3.forward, Vector3.zero, turn: 0f);

            Assert.That(acceleration.magnitude, Is.Zero.Within(1e-5f));
        }

        [Test]
        public void ALoadExactlyUpsideDownIsStillTurnedOver()
        {
            var acceleration = Level(Vector3.down, Vector3.forward, Vector3.forward, Vector3.zero);

            Assert.That(float.IsNaN(acceleration.x) || float.IsNaN(acceleration.y) || float.IsNaN(acceleration.z), Is.False);
            Assert.That(acceleration.magnitude, Is.GreaterThan(1f));
        }
    }
}
