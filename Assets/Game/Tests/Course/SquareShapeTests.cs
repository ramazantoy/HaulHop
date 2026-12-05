using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class SquareShapeTests
    {
        /// <summary>Where the square with a ramp stands.</summary>
        private const int Ramped = 4;

        private static CourseLayout Layout() => CourseLayout.Compute(CourseTestHelper.WithRampedSquare(Ramped));

        [Test]
        public void ARampedSquareEndsThatMuchHigherThanItBegins()
        {
            var layout = Layout();
            var samples = layout.Path.Where(s => s.Station == Ramped).ToArray();
            Assert.That(samples.First().Position.y, Is.EqualTo(layout.Stations[Ramped].Entry.y).Within(0.01f));
            Assert.That(samples.Last().Position.y - samples.First().Position.y, Is.EqualTo(5f).Within(0.01f));
        }

        [Test]
        public void TheRampIsNoSteeperThanTheVehiclesDrive()
        {
            var samples = Layout().Path.Where(s => s.Station == Ramped).ToArray();
            var steepest = 0f;
            for (var i = 1; i < samples.Length; i++)
            {
                var along = samples[i].Position - samples[i - 1].Position;
                steepest = Mathf.Max(steepest, along.y / new Vector2(along.x, along.z).magnitude);
            }
            Assert.That(steepest, Is.InRange(0.12f, new CourseLimits().MaxGrade));
        }

        [Test]
        public void TheFloorSlabsFollowTheRamp()
        {
            var layout = Layout();
            var entry = CourseTestHelper.World(layout, Ramped, 0f, 20f, 5f);
            var top = CourseTestHelper.World(layout, Ramped, 0f, 20f, 50f);
            Assert.That(CourseTestHelper.FloorTop(layout, entry), Is.EqualTo(layout.Stations[Ramped].Entry.y).Within(0.01f));
            Assert.That(CourseTestHelper.FloorTop(layout, top), Is.EqualTo(layout.Stations[Ramped].Entry.y + 5f).Within(0.01f));
            var halfway = CourseTestHelper.World(layout, Ramped, 0f, 2.4f, 29f);
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Slope, halfway), Is.True);
        }

        [Test]
        public void ARampNeedsRoomAndALevelSquareLittle()
        {
            Assert.That(SquareShape.RequiredLength(new SquareSettings(5f)), Is.EqualTo(52f));
            Assert.That(SquareShape.RequiredLength(new SquareSettings(0f)), Is.EqualTo(20f));
        }
    }
}
