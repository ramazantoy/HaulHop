using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class RavineShapeTests
    {
        private const int Station = 3;

        private static CourseSpec Spec(bool solved = true)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            return spec;
        }

        private static float? Top(CourseLayout layout, float x, float z)
        {
            var top = CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, Station, x, 4f, z));
            return top - layout.Stations[Station].Entry.y;
        }

        private static bool Wood(CourseLayout layout, float x, float y, float z)
        {
            var point = CourseTestHelper.World(layout, Station, x, y, z);
            return layout.Pieces.Any(p => p.Surface == CourseSurface.Wood && CourseTestHelper.Contains(p, point));
        }

        [Test]
        public void TheRavineIsOpenAcrossTheRoadBetweenItsBanks()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, -6f, 19f), Is.EqualTo(0f).Within(0.01f), "before");
            Assert.That(Top(layout, -6f, 29f), Is.Null, "the buggy's side");
            Assert.That(Top(layout, 8f, 29f), Is.Null, "between the piers");
            Assert.That(Top(layout, 20f, 22f), Is.Null, "beside the near pier");
            Assert.That(Top(layout, -6f, 39f), Is.EqualTo(0f).Within(0.01f), "past it");
            Assert.That(layout.Cuts.Count(c => c.Station == Station), Is.EqualTo(1));
        }

        [Test]
        public void ThePiersReachIntoItOnTheTrucksSide()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, 8f, 24.9f), Is.EqualTo(0f).Within(0.01f), "near pier");
            Assert.That(Top(layout, 8f, 25.1f), Is.Null, "its end");
            Assert.That(Top(layout, 8f, 33.1f), Is.EqualTo(0f).Within(0.01f), "far pier");
        }

        [Test]
        public void SolvedPlanksLieFromPierToPier()
        {
            var solved = CourseLayout.Compute(Spec());
            var unsolved = CourseLayout.Compute(Spec(false));
            foreach (var x in new[] { 6f, 10f })
            {
                foreach (var z in new[] { 24f, 29f, 34f })
                {
                    Assert.That(Wood(solved, x, -0.1f, z), Is.True, $"x {x} z {z}");
                    Assert.That(Wood(unsolved, x, -0.1f, z), Is.False, $"unsolved x {x} z {z}");
                }
            }
        }

        [Test]
        public void TheLaunchLipRisesToTheBankEitherWay()
        {
            foreach (var solved in new[] { true, false })
            {
                var layout = CourseLayout.Compute(Spec(solved));
                Assert.That(Wood(layout, -6f, 1.8f, 19.8f), Is.True, "high at the bank");
                Assert.That(Wood(layout, -6f, 1.8f, 12f), Is.False, "low at its foot");
            }
        }

        [Test]
        public void TheEntryCheckpointsStandClearOfTheLip()
        {
            var layout = CourseLayout.Compute(Spec());
            foreach (var kind in new[] { MarkerKind.CheckpointTruck, MarkerKind.CheckpointBuggy })
            {
                var marker = layout.Markers.Single(m => m.Kind == kind && m.Station == Station);
                for (var ahead = -3.5f; ahead <= 3.5f; ahead += 0.5f)
                {
                    var point = marker.Position + UnityEngine.Quaternion.Euler(0f, marker.Yaw, 0f) * new UnityEngine.Vector3(0f, 0.1f, ahead);
                    Assert.That(layout.Pieces.Any(p => p.Surface == CourseSurface.Wood && CourseTestHelper.Contains(p, point)), Is.False, kind.ToString());
                }
            }
        }

        [Test]
        public void TheLeverAndTheBuggysCheckpointLiePastTheRavine()
        {
            var layout = CourseLayout.Compute(Spec());
            var lever = layout.Markers.Single(m => m.Kind == MarkerKind.Lever && m.Station == Station);
            Assert.That(UnityEngine.Vector3.Distance(lever.Position, CourseTestHelper.World(layout, Station, -16f, 0f, 44f)), Is.LessThan(0.01f));
            var checkpoint = layout.Markers.Single(m => m.Kind == MarkerKind.MidpointBuggy && m.Station == Station);
            Assert.That(UnityEngine.Vector3.Distance(checkpoint.Position, CourseTestHelper.World(layout, Station, -6f, 0f, 44f)), Is.LessThan(0.01f));
        }

        [TestCase("_gapWidth", 19f, CourseIssueKind.GapTooWide)]
        [TestCase("_pierLength", 4f, CourseIssueKind.GapTooWide)]
        [TestCase("_gapZ", 24f, CourseIssueKind.LandingTooShort)]
        [TestCase("_pierWidth", 4f, CourseIssueKind.RoadTooNarrow)]
        [TestCase("_pierX", 23f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_stackX", 26f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_jumpX", 1f, CourseIssueKind.OpeningsOverlap)]
        [TestCase("_lipAngle", 28f, CourseIssueKind.RampTooSteep)]
        [TestCase("_lipLength", 22f, CourseIssueKind.RampOutsideStation)]
        [TestCase("_leverZ", 30f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_leverRadius", 1f, CourseIssueKind.PlateTooSmall)]
        public void AWrongNumberIsFlagged(string field, float value, CourseIssueKind expected)
        {
            var spec = Spec();
            CourseTestHelper.Set(CourseTestHelper.Station<RavineSettings>(spec), field, value);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind), Has.Member(expected));
        }
    }
}
