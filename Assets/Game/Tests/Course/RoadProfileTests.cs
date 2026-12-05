using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class RoadProfileTests
    {
        private static CourseLayout Compute(RoadProfile connector, float length = 100f) =>
            CourseLayout.Compute(CourseTestHelper.WithConnector(connector, length));

        /// <summary>The side pieces of the invisible wall beside the middle of the first connector.</summary>
        private static float[] BoundsBesideTheMiddle(CourseLayout layout)
        {
            var samples = CourseTestHelper.Connector(layout);
            var middle = samples[samples.Length / 2];
            var back = Quaternion.Inverse(Quaternion.Euler(0f, middle.Yaw, 0f));
            return layout.Pieces.Where(p => p.Kind == PieceKind.Bound)
                .Select(p => back * (p.Center - middle.Position))
                .Where(local => Mathf.Abs(local.z) < 9f && Mathf.Abs(local.x) < 40f)
                .Select(local => local.x)
                .ToArray();
        }

        [Test]
        public void TheDefaultCourseIsOneWidthWithoutLedgesOrOpenSides()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            foreach (var sample in layout.Path)
            {
                Assert.That(sample.HalfWidth, Is.EqualTo(CourseTestHelper.HalfWidth));
                Assert.That(sample.Left.Ledge + sample.Left.Open + sample.Right.Ledge + sample.Right.Open, Is.EqualTo(0f));
            }
            Assert.That(layout.Strips, Is.Empty);
        }

        [Test]
        public void AConnectorTakesItsOwnWidthBetweenTheWidthsOfItsStations()
        {
            var spec = CourseTestHelper.WithConnector(new RoadProfile(16f));
            CourseTestHelper.Set(spec.Stations[0].Profile, "_width", 40f);
            var samples = CourseTestHelper.Connector(CourseLayout.Compute(spec));
            Assert.That(samples.First().HalfWidth, Is.EqualTo(20f).Within(1.5f));
            Assert.That(samples[samples.Length / 2].HalfWidth, Is.EqualTo(8f).Within(0.01f));
            Assert.That(samples.Last().HalfWidth, Is.EqualTo(13f).Within(0.6f));
            Assert.That(samples.Count(s => Mathf.Abs(s.HalfWidth - 8f) < 0.01f), Is.InRange(13, 17), "the middle 60 m");
        }

        [Test]
        public void AShortConnectorStillReachesItsOwnWidth()
        {
            var samples = CourseTestHelper.Connector(Compute(new RoadProfile(16f), 24f));
            Assert.That(samples.Min(s => s.HalfWidth), Is.EqualTo(8f).Within(0.01f));
        }

        [Test]
        public void AStationKeepsItsOwnWidthAndItsFloorSpansIt()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[0].Profile, "_width", 50f);
            var layout = CourseLayout.Compute(spec);
            Assert.That(layout.Path.Where(s => s.Station == 0).Select(s => s.HalfWidth), Is.All.EqualTo(25f));
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 0, 24f, 0.5f, 3f)), Is.Not.Null);
        }

        [Test]
        public void AnOpenSideComesGraduallyAndHasNoInvisibleWall()
        {
            var layout = Compute(new RoadProfile(26f, RoadSide.Right));
            var samples = CourseTestHelper.Connector(layout);
            Assert.That(samples.First().Right.Open, Is.InRange(0f, 0.2f));
            Assert.That(samples[samples.Length / 2].Right.Open, Is.EqualTo(1f).Within(0.001f));
            Assert.That(samples.Select(s => s.Left.Open), Is.All.EqualTo(0f));
            var bounds = BoundsBesideTheMiddle(layout);
            Assert.That(bounds, Is.Not.Empty);
            Assert.That(bounds, Is.All.LessThan(0f));
        }

        [Test]
        public void ALedgeRunsTheWholeLengthOfItsConnector()
        {
            var layout = Compute(new RoadProfile(26f, ledgeSide: RoadSide.Left, ledgeWidth: 9f));
            var strip = layout.Strips.Single();
            Assert.That(strip.Side, Is.EqualTo(RoadSide.Left));
            Assert.That(strip.Points.Count, Is.EqualTo(CourseTestHelper.Connector(layout).Length + 2));
            Assert.That((strip.Points.Last().Road - layout.Stations[1].Entry).magnitude, Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(strip.Points.First().Road, strip.Points[1].Road), Is.LessThan(CourseLayout.PathStep + 0.1f));
            foreach (var point in strip.Points)
            {
                Assert.That(point.Inner, Is.EqualTo(13f).Within(0.001f));
                Assert.That(point.Outer, Is.EqualTo(22f).Within(0.001f));
                Assert.That(point.Top - point.Road.y, Is.EqualTo(layout.LedgeHeight).Within(0.001f));
            }
        }

        [Test]
        public void NeighbouringLedgesOnOneSideJoinIntoOne()
        {
            var spec = CourseTestHelper.WithConnector(new RoadProfile(26f, ledgeSide: RoadSide.Right));
            CourseTestHelper.Set(spec.Stations[1].Profile, "_ledgeSide", RoadSide.Right);
            var strip = CourseLayout.Compute(spec).Strips.Single();
            Assert.That(strip.Points.Count, Is.GreaterThan(30));
        }

        [Test]
        public void TheInvisibleWallStandsBeyondALedge()
        {
            var bounds = BoundsBesideTheMiddle(Compute(new RoadProfile(26f, ledgeSide: RoadSide.Left)));
            Assert.That(bounds.Where(x => x < 0f), Is.All.EqualTo(-22.5f).Within(0.05f));
            Assert.That(bounds.Where(x => x > 0f), Is.All.EqualTo(14.5f).Within(0.05f));
            Assert.That(bounds.Any(x => x < 0f), Is.True);
        }

        [Test]
        public void ChangingAProfileOrTheLedgeHeightChangesTheHash()
        {
            var spec = CourseTestHelper.WithConnector(new RoadProfile(26f, ledgeSide: RoadSide.Left));
            var before = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(spec, "_ledgeHeight", 4f);
            var lower = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(spec.Stations[1].Connector.Profile, "_openSide", RoadSide.Right);
            Assert.That(lower, Is.Not.EqualTo(before));
            Assert.That(CourseLayout.Compute(spec).Hash, Is.Not.EqualTo(lower));
        }
    }
}
