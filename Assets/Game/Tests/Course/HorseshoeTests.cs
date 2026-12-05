using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class HorseshoeTests
    {
        private static CourseLayout Layout() => CourseLayout.Compute(CourseSpec.Horseshoe());

        [Test]
        public void TheRulesFindNothingWrong()
        {
            Assert.That(CourseTestHelper.Validate(CourseSpec.Horseshoe()), Is.Empty);
        }

        [Test]
        public void ItClimbsFromTheRiverToTheMine()
        {
            var path = Layout().Path;
            Assert.That(path.First().Position.y, Is.EqualTo(0f).Within(0.01f));
            Assert.That(path.Last().Position.y, Is.EqualTo(45f).Within(0.01f));
        }

        [Test]
        public void ItHasFiveStationsBetweenTheStartAndTheFinish()
        {
            var kinds = Layout().Stations.Select(s => s.Kind).ToArray();
            Assert.That(kinds, Is.EqualTo(new[]
            {
                StationKind.Square, StationKind.GateTunnel, StationKind.HighLedge, StationKind.Square, StationKind.Square,
                StationKind.Square, StationKind.Finish,
            }));
        }

        [Test]
        public void ItCurlsAroundIntoASquareFootprint()
        {
            var path = Layout().Path;
            var width = path.Max(s => s.Position.x) - path.Min(s => s.Position.x);
            var depth = path.Max(s => s.Position.z) - path.Min(s => s.Position.z);
            Assert.That(width, Is.InRange(300f, 400f));
            Assert.That(depth, Is.InRange(300f, 400f));
            Assert.That(path.Last().Yaw, Is.EqualTo(210f).Within(0.01f));
            Assert.That(Vector3.Distance(path.First().Position, path.Last().Position), Is.InRange(200f, 320f));
        }

        [Test]
        public void ThePassagesAreNarrowAndWalledOnBothSides()
        {
            var layout = Layout();
            var spec = CourseSpec.Horseshoe();
            foreach (var station in spec.Stations.Skip(1))
            {
                Assert.That(station.Connector.Profile.Width, Is.EqualTo(16f));
                Assert.That(station.Connector.Profile.OpenSide, Is.EqualTo(RoadSide.None));
                Assert.That(station.Profile.OpenSide, Is.EqualTo(RoadSide.Right));
            }
            Assert.That(layout.Basin, Is.Not.Null);
            Assert.That(layout.Pieces.Count(p => p.Kind == PieceKind.Water), Is.EqualTo(1));
        }
    }
}
