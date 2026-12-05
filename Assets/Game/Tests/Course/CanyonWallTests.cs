using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CanyonWallTests
    {
        private CourseLayout _layout;
        private CanyonWall _wall;

        [SetUp]
        public void SetUp()
        {
            _layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            _wall = new CanyonWall(_layout);
        }

        [Test]
        public void ItStaysAtTheRoadEdgeBesideACrossWall()
        {
            var cross = _layout.Pieces.First(p => p.Kind == PieceKind.Wall);
            var beside = cross.ToWorld(new Vector3(cross.Size.x * 0.5f + 1f, 0f, 0f));
            Assert.That(_wall.Openness(beside.x, beside.z), Is.EqualTo(0f));
            Assert.That(_wall.Recess(beside.x, beside.z, _wall.Openness(beside.x, beside.z)), Is.EqualTo(0f));
        }

        [Test]
        public void ItStaysAtTheRoadEdgeBesideACut()
        {
            var cut = _layout.Cuts[0];
            Assert.That(_wall.Openness(cut.Center.x, cut.Center.z), Is.EqualTo(0f));
        }

        [Test]
        public void ItIsFreeFarFromEverything()
        {
            Assert.That(_wall.Openness(10000f, 10000f), Is.EqualTo(1f));
        }

        [Test]
        public void TheFootWandersInAndOutWithoutPassingItsLimits()
        {
            var recesses = Enumerable.Range(0, 200).Select(i => _wall.Recess(i * 3f, i * 1.7f, 1f)).ToArray();
            Assert.That(recesses, Is.All.InRange(0f, CanyonWall.MaxRecess));
            Assert.That(recesses.Max() - recesses.Min(), Is.GreaterThan(CanyonWall.MaxRecess * 0.8f));
        }

        [Test]
        public void ItClimbsFromNothingAtTheFootToTheFullCliff()
        {
            Assert.That(_wall.Rise(50f, 80f, 0f, 1f), Is.EqualTo(0f));
            Assert.That(_wall.Rise(50f, 80f, 8f + 2f * (CanyonWall.MaxLedge + CanyonWall.TierCrag), 1f), Is.EqualTo(1f).Within(0.001f));
            var previous = 0f;
            for (var d = 0f; d < 20f; d += 0.25f)
            {
                var rise = _wall.Rise(50f, 80f, d, 1f);
                Assert.That(rise, Is.GreaterThanOrEqualTo(previous));
                previous = rise;
            }
        }

        [Test]
        public void LedgesHoldTheUpperWallBackInTheOpen()
        {
            var held = Enumerable.Range(0, 200).Count(i => _wall.Rise(i * 3f, i * 1.7f, 6f, 1f) < _wall.Rise(i * 3f, i * 1.7f, 6f, 0f) - 0.1f);
            Assert.That(held, Is.GreaterThan(60));
        }
    }
}
