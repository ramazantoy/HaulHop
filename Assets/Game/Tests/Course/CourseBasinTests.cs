using System.Collections.Generic;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CourseBasinTests
    {
        /// <summary>A U-shaped road: north from the origin, east, then south again, ending 8 m higher.</summary>
        private static CourseBasin Basin()
        {
            var path = new List<PathSample>
            {
                Sample(0f, 0f, 0f, 0f),
                Sample(0f, 0f, 100f, 45f),
                Sample(100f, 4f, 100f, 135f),
                Sample(100f, 8f, 0f, 180f),
            };
            return new CourseBasin(path, -15f, -12f, 3f, 12f);
        }

        private static PathSample Sample(float x, float y, float z, float yaw) =>
            new PathSample(new Vector3(x, y, z), yaw, -1, 0f, 8f, default, default);

        [Test]
        public void TheGroundWithinTheRoadIsInside()
        {
            Assert.That(Basin().Contains(50f, 50f), Is.True);
        }

        [Test]
        public void TheGroundBeyondTheRoadIsOutside()
        {
            var basin = Basin();
            Assert.That(basin.Contains(-10f, 50f), Is.False, "west");
            Assert.That(basin.Contains(110f, 50f), Is.False, "east");
            Assert.That(basin.Contains(50f, 110f), Is.False, "north");
        }

        [Test]
        public void TheMouthLiesBeyondTheRoadsEnds()
        {
            var basin = Basin();
            Assert.That(basin.Contains(50f, -CourseBasin.MouthSetback + 1f), Is.True);
            Assert.That(basin.Contains(50f, -CourseBasin.MouthSetback - 1f), Is.False);
        }

        [Test]
        public void TheMouthTakesTheRoadsHeightFromOneEndToTheOther()
        {
            var basin = Basin();
            Assert.That(basin.MouthDistance(50f, -CourseBasin.MouthSetback + 7f, out var floor), Is.EqualTo(7f).Within(0.01f));
            Assert.That(floor, Is.EqualTo(4f).Within(0.01f));
            basin.MouthDistance(basin.MouthEnd.x, basin.MouthEnd.y, out var end);
            Assert.That(end, Is.EqualTo(8f).Within(0.01f));
        }

        [Test]
        public void TheBoundsHoldTheOutline()
        {
            var bounds = Basin().Bounds;
            Assert.That(bounds.yMin, Is.EqualTo(-CourseBasin.MouthSetback).Within(0.01f));
            Assert.That(bounds.xMax, Is.EqualTo(100f).Within(0.01f));
            Assert.That(bounds.yMax, Is.EqualTo(100f).Within(0.01f));
        }
    }
}
