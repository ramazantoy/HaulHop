using HaulHop.Cargo;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Cargo
{
    public sealed class PlankSeatRuleTests
    {
        private static readonly SeatCapture Capture = new SeatCapture(3.5f, 1.5f, 30f);

        // A seat turned a quarter: its length runs along the world's x.
        private static readonly Pose Seat = new Pose(new Vector3(10f, 5f, 10f), Quaternion.Euler(0f, 90f, 0f));

        private static bool Takes(Vector3 from, float yaw) =>
            PlankSeatRule.Captures(new Pose(Seat.position + from, Quaternion.Euler(0f, yaw, 0f)), Seat, Capture);

        [Test]
        public void ItReachesFurtherAlongThePlankThanAcrossIt()
        {
            Assert.That(Takes(new Vector3(3.4f, 0f, 0f), 90f), Is.True, "along");
            Assert.That(Takes(new Vector3(3.6f, 0f, 0f), 90f), Is.False, "too far along");
            Assert.That(Takes(new Vector3(0f, 0f, 1.4f), 90f), Is.True, "across");
            Assert.That(Takes(new Vector3(0f, 0f, 1.6f), 90f), Is.False, "too far across");
        }

        [Test]
        public void APlankMayHangHighOverItsSeatButNotHaveFallenPastIt()
        {
            Assert.That(Takes(new Vector3(0f, 6f, 0f), 90f), Is.True);
            Assert.That(Takes(new Vector3(0f, -0.4f, 0f), 90f), Is.True);
            Assert.That(Takes(new Vector3(0f, -0.6f, 0f), 90f), Is.False);
        }

        [Test]
        public void ItHasToLieTheSeatsWayEitherEndFirst()
        {
            Assert.That(Takes(Vector3.zero, 115f), Is.True);
            Assert.That(Takes(Vector3.zero, 125f), Is.False);
            Assert.That(Takes(Vector3.zero, 265f), Is.True, "end for end");
            Assert.That(Takes(Vector3.zero, 0f), Is.False, "crosswise");
        }

        [Test]
        public void ItSettlesToTheNearerHeading()
        {
            var turned = PlankSeatRule.Settled(Quaternion.Euler(0f, 260f, 0f), Seat.rotation);
            Assert.That(Quaternion.Angle(turned, Quaternion.Euler(0f, 270f, 0f)), Is.LessThan(0.1f));
        }
    }
}
