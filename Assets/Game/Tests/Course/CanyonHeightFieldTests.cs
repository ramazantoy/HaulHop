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
            var edge = Beside(sample, CourseTestHelper.HalfWidth - 0.05f);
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
        public void TheTerrainHugsAStationFloorAtBothOfItsSeams()
        {
            var spec = CourseSpec.Horseshoe();
            var layout = CourseLayout.Compute(spec);
            var field = new CanyonHeightField(layout);
            var length = spec.Stations[1].Length;
            // A heightmap triangle reaches under two metres past the seam: anything deeper in there shows the slab's side.
            foreach (var into in new[] { 0.1f, 1f, 2f })
            {
                foreach (var z in new[] { into, length - into })
                {
                    var point = CourseTestHelper.World(layout, 1, 0f, 0f, z);
                    Assert.That(point.y - field.Height(point.x, point.z), Is.InRange(0f, StationBuilder.SeamCarve + 0.001f), $"z {z}");
                }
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
                var far = Beside(sample, side * (CourseTestHelper.HalfWidth + 30f));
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
            var far = Beside(sample, CourseTestHelper.HalfWidth + 20f);
            Assert.That(new CanyonHeightField(layout).Height(far.x, far.y), Is.EqualTo(new CanyonHeightField(Layout()).Height(far.x, far.y)));
        }

        [Test]
        public void AnotherSeedGivesAnotherCanyon()
        {
            var spec = CourseSpec.Default();
            var layout = CourseLayout.Compute(spec);
            var sample = MidConnector(layout);
            var far = Beside(sample, CourseTestHelper.HalfWidth + 20f);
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
            var wallPoint = Beside(sample, CourseTestHelper.HalfWidth + 30f);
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
            var edge = Beside(sample, CourseTestHelper.HalfWidth - 0.5f);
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

        private static (CourseLayout layout, CanyonHeightField field, PathSample middle) Course(RoadProfile connector)
        {
            var layout = CourseLayout.Compute(CourseTestHelper.WithConnector(connector));
            var samples = CourseTestHelper.Connector(layout);
            return (layout, new CanyonHeightField(layout), samples[samples.Length / 2]);
        }

        private static float HeightBeside(CanyonHeightField field, PathSample sample, float offset)
        {
            var point = CourseTestHelper.Beside(sample, offset);
            return field.Height(point.x, point.y);
        }

        [Test]
        public void AnOpenSideDropsToTheBasinBeyondItsLip()
        {
            var (layout, field, middle) = Course(new RoadProfile(26f, RoadSide.Right));
            Assert.That(HeightBeside(field, middle, 13f + OpenEdge.LipWidth - 0.1f), Is.EqualTo(middle.Position.y).Within(0.01f));
            Assert.That(HeightBeside(field, middle, 13f + OpenEdge.FullDrop + 0.5f), Is.EqualTo(layout.BasinFloor).Within(0.01f));
            Assert.That(HeightBeside(field, middle, -43f) - middle.Position.y, Is.GreaterThan(layout.WallHeightMin - 2f), "the closed side");
            Assert.That(field.MinHeight, Is.LessThanOrEqualTo(layout.BasinFloor));
        }

        [Test]
        public void TheLeftSideCanBeTheOpenOne()
        {
            var (layout, field, middle) = Course(new RoadProfile(26f, RoadSide.Left));
            Assert.That(HeightBeside(field, middle, -25f), Is.EqualTo(layout.BasinFloor).Within(0.01f));
            Assert.That(HeightBeside(field, middle, 43f), Is.GreaterThan(middle.Position.y));
        }

        [Test]
        public void TheBasinIsDarkRock()
        {
            var (_, field, middle) = Course(new RoadProfile(26f, RoadSide.Right));
            var point = CourseTestHelper.Beside(middle, 30f);
            Assert.That(field.Sample(point.x, point.y).RockDark, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void TheTerrainHidesUnderALedgeAndTheWallStartsOnIt()
        {
            var (layout, field, middle) = Course(new RoadProfile(26f, ledgeSide: RoadSide.Left));
            var floor = middle.Position.y;
            var top = floor + layout.LedgeHeight;
            Assert.That(HeightBeside(field, middle, -(13f + CanyonHeightField.LedgeFront - 0.1f)), Is.EqualTo(floor).Within(0.01f), "behind the face");
            Assert.That(HeightBeside(field, middle, -17f), Is.EqualTo(top - StationBuilder.StationCarve).Within(0.01f), "under the top");
            Assert.That(HeightBeside(field, middle, -21.05f), Is.EqualTo(top).Within(0.1f), "behind the ledge");
            Assert.That(HeightBeside(field, middle, -51f) - top, Is.GreaterThan(layout.WallHeightMin - 2f), "the wall");
            var ledge = CourseTestHelper.Beside(middle, -17f);
            Assert.That(field.SurfaceHeight(ledge.x, ledge.y), Is.EqualTo(top).Within(0.01f));
        }

        /// <summary>The horseshoe, with a sample from the middle of its longest passage.</summary>
        private static (CourseLayout layout, CanyonHeightField field, PathSample middle) Horseshoe()
        {
            var layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            var passage = layout.Path.SkipWhile(s => s.Station != 3).SkipWhile(s => s.Station == 3).TakeWhile(s => s.Station < 0).ToArray();
            return (layout, new CanyonHeightField(layout), passage[passage.Length / 2]);
        }

        [Test]
        public void TheMiddleOfTheBasinLiesAtItsFloor()
        {
            var (layout, field, _) = Horseshoe();
            var center = layout.Basin.Bounds.center;
            Assert.That(field.Height(center.x, center.y), Is.EqualTo(layout.Basin.Floor).Within(layout.Basin.Relief + 0.01f));
            Assert.That(field.MinHeight, Is.LessThanOrEqualTo(layout.Basin.Floor - layout.Basin.Relief));
        }

        [Test]
        public void ARidgeStandsBetweenAPassageAndTheBasin()
        {
            var (layout, field, middle) = Horseshoe();
            Assert.That(HeightBeside(field, middle, 17f) - middle.Position.y, Is.InRange(3f, layout.Basin.Rim + 1f), "the ridge");
            Assert.That(HeightBeside(field, middle, 48f), Is.LessThan(layout.Basin.Floor + layout.Basin.Relief + 0.01f), "behind it");
            Assert.That(HeightBeside(field, middle, -48f) - middle.Position.y, Is.GreaterThan(layout.WallHeightMin - 2f), "the outer wall");
        }

        [Test]
        public void TheMouthIsClosedByARidge()
        {
            var (layout, field, _) = Horseshoe();
            var middle = (layout.Basin.MouthStart + layout.Basin.MouthEnd) * 0.5f;
            Assert.That(field.Height(middle.x, middle.y), Is.GreaterThan(layout.Basin.Floor + 10f));
        }

        [Test]
        public void TheBasinLeavesTheRoadAlone()
        {
            var (layout, field, _) = Horseshoe();
            foreach (var sample in layout.Path.Where(s => s.Station < 0))
            {
                Assert.That(field.Height(sample.Position.x, sample.Position.z), Is.EqualTo(sample.Position.y).Within(0.05f));
            }
        }

        [Test]
        public void TheAreaCoversTheRoadWithMargin()
        {
            var layout = Layout();
            var field = new CanyonHeightField(layout);
            foreach (var sample in layout.Path)
            {
                Assert.That(field.Area.Contains(new Vector2(sample.Position.x - CourseTestHelper.HalfWidth, sample.Position.z - CourseTestHelper.HalfWidth)), Is.True);
                Assert.That(field.Area.Contains(new Vector2(sample.Position.x + CourseTestHelper.HalfWidth, sample.Position.z + CourseTestHelper.HalfWidth)), Is.True);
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
