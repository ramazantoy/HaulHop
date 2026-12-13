using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class SolvedStateTests
    {
        private static CourseLayout Layout(bool solved, bool working = false)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_working", working);
            return CourseLayout.Compute(spec);
        }

        [Test]
        public void TheRoadIsTheSameEitherWay()
        {
            var solved = Layout(true).Path;
            var unsolved = Layout(false).Path;
            Assert.That(unsolved.Select(s => s.Position), Is.EqualTo(solved.Select(s => s.Position)));
            Assert.That(unsolved.Select(s => s.Carve), Is.EqualTo(solved.Select(s => s.Carve)));
        }

        [Test]
        public void SwitchingNeedsARebuild() => Assert.That(Layout(false).Hash, Is.Not.EqualTo(Layout(true).Hash));

        [Test]
        public void TheRiverGateHasALeafOnlyWhileUnsolved()
        {
            foreach (var solved in new[] { true, false })
            {
                var layout = Layout(solved);
                var gate = CourseTestHelper.World(layout, 1, 0f, 3f, 17f);
                Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, gate), Is.EqualTo(!solved), $"solved {solved}");
                var tunnel = CourseTestHelper.World(layout, 1, 9f, 1.5f, 17f);
                Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, tunnel), Is.False, "the tunnel is always open");
            }
        }

        [Test]
        public void AWorkingRiverGateIsALeafTheLeverOpensSoTheWallHasNoLeaf()
        {
            var layout = Layout(false, true);
            var gate = CourseTestHelper.World(layout, 1, 0f, 3f, 17f);
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, gate), Is.False);
            var markers = layout.Markers.Where(m => m.Station == 1 && m.Link != CourseMarkerData.NoLink).ToList();
            Assert.That(markers.Select(m => m.Kind), Is.EquivalentTo(new[] { MarkerKind.Gate, MarkerKind.Lever }));
            var leaf = markers.Single(m => m.Kind == MarkerKind.Gate);
            Assert.That(leaf.Size.z, Is.EqualTo(1f), "a thin leaf in the middle of the wall's thickness, not a block as thick as the wall");
        }

        [Test]
        public void BothStationsHaveCheckpointsPartwayForBothVehicles()
        {
            var markers = Layout(true).Markers;
            Assert.That(markers.Count(m => m.Station == 1 && m.Kind == MarkerKind.MidpointTruck), Is.EqualTo(1));
            Assert.That(markers.Count(m => m.Station == 1 && m.Kind == MarkerKind.MidpointBuggy), Is.EqualTo(1));
            Assert.That(markers.Count(m => m.Station == 2 && m.Kind == MarkerKind.MidpointTruck), Is.EqualTo(2));
            Assert.That(markers.Count(m => m.Station == 2 && m.Kind == MarkerKind.MidpointBuggy), Is.EqualTo(2));
        }
    }
}
