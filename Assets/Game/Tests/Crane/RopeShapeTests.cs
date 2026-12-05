using HaulHop.Crane;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Crane
{
    public sealed class RopeShapeTests
    {
        private static readonly Vector3 _from = new Vector3(0f, 3f, 0f);
        private static readonly Vector3 _level = new Vector3(4f, 3f, 0f);

        [Test]
        public void ATautRopeIsStraight()
        {
            var points = Shape(_level, 4f);

            Assert.That(points[8], Is.EqualTo(new Vector3(2f, 3f, 0f)).Using<Vector3>(Near));
        }

        [Test]
        public void TheEndsStayPut()
        {
            var points = Shape(_level, 6f);

            Assert.That(points[0], Is.EqualTo(_from).Using<Vector3>(Near));
            Assert.That(points[16], Is.EqualTo(_level).Using<Vector3>(Near));
        }

        [Test]
        public void ASlackRopeHangsAndHoldsRoughlyItsLength()
        {
            var points = Shape(_level, 4.4f);

            Assert.That(points[8].y, Is.LessThan(2.5f));
            Assert.That(Length(points), Is.EqualTo(4.4f).Within(0.08f));
        }

        [Test]
        public void ABarelySlackRopeIsNearlyStraight() => Assert.That(Shape(_level, 4.0001f)[8].y, Is.EqualTo(3f).Within(0.02f));

        [Test]
        public void WithTheEndsTogetherTheRopeFoldsToHalfItsLength() =>
            Assert.That(RopeShape.Depth(0f, 2f), Is.EqualTo(1f).Within(0.001f));

        [Test]
        public void AnUprightSlackRopeBowsToItsSide()
        {
            var points = Shape(new Vector3(0f, 1f, 0f), 3f);

            Assert.That(points[8].x, Is.GreaterThan(0.2f));
        }

        private static Vector3[] Shape(Vector3 to, float length)
        {
            var points = new Vector3[17];
            RopeShape.Fill(_from, to, length, Vector3.right, Vector3.zero, points);
            return points;
        }

        private static float Length(Vector3[] points)
        {
            var length = 0f;
            for (var i = 1; i < points.Length; i++) length += Vector3.Distance(points[i - 1], points[i]);
            return length;
        }

        private static int Near(Vector3 a, Vector3 b) => Vector3.Distance(a, b) < 0.001f ? 0 : 1;
    }
}
