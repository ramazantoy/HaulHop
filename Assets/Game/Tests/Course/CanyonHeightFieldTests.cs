using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CanyonHeightFieldTests
    {
        private static CourseLayout Layout() => CourseLayout.Compute(CourseSpec.Default());

        /// <summary>A point beside the road, <paramref name="offset"/> metres to the side of a road sample.</summary>
        private static Vector2 Beside(PathSample sample, float offset)
        {
            var right = Quaternion.Euler(0f, sample.Yaw, 0f) * Vector3.right;
            return new Vector2(sample.Position.x + right.x * offset, sample.Position.z + right.z * offset);
        }

        private static PathSample MidConnector(CourseLayout layout)
        {
            var connector = layout.Path.Where(s => s.Station < 0).ToArray();
            return connector[connector.Length / 2];
        }

        [Test]
        public void TheRoadBetweenStationsIsAtFloorHeight()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            foreach (var sample in layout.Path.Where(s => s.Station < 0).Take(40))
            {
                Assert.That(field.Height(sample.Position.x, sample.Position.z), Is.EqualTo(sample.Position.y).Within(0.01f));
            }
        }

        [Test]
        public void TheTerrainUnderAStationFloorSitsBelowIt()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var middle = CourseTestHelper.World(layout, 1, 0f, 0f, 20f);
            Assert.That(field.Height(middle.x, middle.z), Is.EqualTo(middle.y - StationBuilder.StationCarve).Within(0.01f));
        }

        [Test]
        public void TheTerrainStaysFlushWithTheFloorAtTheRoadEdge()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var sample = MidConnector(layout);
            var edge = Beside(sample, layout.RoadHalfWidth - 0.05f);
            Assert.That(field.Height(edge.x, edge.y), Is.EqualTo(sample.Position.y).Within(0.2f));
        }

        [Test]
        public void TheRoadMeetsAStationFloorWithoutAStep()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            foreach (var z in new[] { -2f, -0.5f })
            {
                var point = CourseTestHelper.World(layout, 1, 0f, 0f, z);
                Assert.That(field.Height(point.x, point.z), Is.EqualTo(point.y).Within(0.1f), $"z {z}");
            }
        }

        [Test]
        public void TheWallsRiseAboveTheRoad()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var sample = MidConnector(layout);
            foreach (var side in new[] { -1f, 1f })
            {
                var far = Beside(sample, side * (layout.RoadHalfWidth + 30f));
                Assert.That(field.Height(far.x, far.y) - sample.Position.y, Is.GreaterThan(layout.WallHeightMin - 2f));
            }
        }

        [Test]
        public void TheChasmIsCutDeep()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var cut = layout.Cuts.First(c => c.Station == 3);
            var height = field.Height(cut.Center.x, cut.Center.z);
            Assert.That(height, Is.LessThan(cut.Center.y - cut.Depth + 2f));
        }

        [Test]
        public void TheSameSeedGivesTheSameCanyon()
        {
            var layout = Layout();
            var sample = MidConnector(layout);
            var far = Beside(sample, layout.RoadHalfWidth + 20f);
            Assert.That(new CanyonHeightField(layout).Height(far.x, far.y), Is.EqualTo(new CanyonHeightField(Layout()).Height(far.x, far.y)));
        }

        [Test]
        public void AnotherSeedGivesAnotherCanyon()
        {
            var spec = CourseSpec.Default();
            var layout = CourseLayout.Compute(spec);
            var sample = MidConnector(layout);
            var far = Beside(sample, layout.RoadHalfWidth + 20f);
            var before = new CanyonHeightField(layout).Height(far.x, far.y);
            CourseTestHelper.Set(spec, "_seed", 99);
            Assert.That(new CanyonHeightField(CourseLayout.Compute(spec)).Height(far.x, far.y), Is.Not.EqualTo(before));
        }

        [Test]
        public void TheLayerWeightsAddUpToOne()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var sample = MidConnector(layout);
            foreach (var offset in new[] { 0f, 12f, 14f, 20f, 40f })
            {
                var point = Beside(sample, offset);
                var terrain = field.Sample(point.x, point.y);
                Assert.That(terrain.Sand + terrain.RockLight + terrain.RockMid + terrain.RockDark + terrain.Road, Is.EqualTo(1f).Within(0.001f), $"offset {offset}");
            }
        }

        [Test]
        public void TheRoadIsGroundAndTheWallIsRock()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var sample = MidConnector(layout);
            var road = field.Sample(sample.Position.x, sample.Position.z);
            var wallPoint = Beside(sample, layout.RoadHalfWidth + 30f);
            var wall = field.Sample(wallPoint.x, wallPoint.y);
            Assert.That(road.Sand + road.Road, Is.EqualTo(1f).Within(0.001f));
            Assert.That(wall.Sand + wall.Road, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void TheTrackRunsDownTheMiddleAndLeavesSandAtTheEdges()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var sample = MidConnector(layout);
            var middle = field.Sample(sample.Position.x, sample.Position.z);
            var edge = Beside(sample, layout.RoadHalfWidth - 0.5f);
            var side = field.Sample(edge.x, edge.y);
            Assert.That(middle.Road, Is.EqualTo(1f).Within(0.001f));
            Assert.That(side.Road, Is.EqualTo(0f).Within(0.001f));
            Assert.That(side.Sand, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void TheCutBottomIsDarkRock()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            var cut = layout.Cuts.First(c => c.Station == 3);
            Assert.That(field.Sample(cut.Center.x, cut.Center.z).RockDark, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void TheAreaCoversTheRoadWithMargin()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            foreach (var sample in layout.Path)
            {
                Assert.That(field.Area.Contains(new Vector2(sample.Position.x - layout.RoadHalfWidth, sample.Position.z - layout.RoadHalfWidth)), Is.True);
                Assert.That(field.Area.Contains(new Vector2(sample.Position.x + layout.RoadHalfWidth, sample.Position.z + layout.RoadHalfWidth)), Is.True);
            }
        }

        [Test]
        public void TheHeightRangeHoldsTheWholeTerrain()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            for (var i = 0; i < layout.Path.Count; i += 5)
            {
                foreach (var offset in new[] { 0f, 15f, 50f })
                {
                    var point = Beside(layout.Path[i], offset);
                    var height = field.Height(point.x, point.y);
                    Assert.That(height, Is.InRange(field.MinHeight - 0.01f, field.MaxHeight + 0.01f));
                }
            }
        }
    }
}
