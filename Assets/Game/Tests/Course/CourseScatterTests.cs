using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CourseScatterTests
    {
        private static readonly DecorRule Boulders = new DecorRule(4f, 0.5f, 3f, 1f, 4f, 0.5f, 0.3f);

        private CourseLayout _layout;
        private CanyonHeightField _field;

        [SetUp]
        public void SetUp()
        {
            _layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            _field = new CanyonHeightField(_layout);
        }

        private DecorPlacement[] Strew(DecorRule rule, int seed = 1) =>
            CourseScatter.Compute(_layout, _field, new[] { rule }, seed).ToArray();

        [Test]
        public void NothingReachesFurtherIntoTheRoadThanItsRuleAllows()
        {
            var rule = new DecorRule(2f, -4f, 1f, 1f, 4f, 0.5f, 0.3f);
            var placements = Strew(rule);
            Assert.That(placements, Is.Not.Empty);
            foreach (var placement in placements)
            {
                var spot = _field.Nearest(placement.Position.x, placement.Position.z);
                var reach = spot.Reach - (spot.Distance - placement.Size * 0.5f);
                Assert.That(reach, Is.LessThanOrEqualTo(rule.Intrusion + 0.001f));
            }
        }

        [Test]
        public void NothingHangsOverACut()
        {
            foreach (var placement in Strew(new DecorRule(1f, -1f, 3f, 0.5f, 2f, 2f, 0.3f)))
            {
                Assert.That(_layout.Cuts.Any(c => c.Contains(placement.Position.x, placement.Position.z)), Is.False);
            }
        }

        [Test]
        public void NoneHangsOverTheLowSideOfASlope()
        {
            foreach (var placement in Strew(Boulders))
            {
                var reach = placement.Size * 0.5f * CourseScatter.FootprintShare;
                var buried = placement.Position.y + Boulders.Sink * placement.Size;
                foreach (var offset in new[] { Vector2.zero, Vector2.left, Vector2.right, Vector2.up, Vector2.down })
                {
                    var ground = _field.SurfaceHeight(placement.Position.x + offset.x * reach, placement.Position.z + offset.y * reach);
                    Assert.That(buried, Is.LessThanOrEqualTo(ground + 0.001f));
                }
            }
        }

        [Test]
        public void AnUprightRuleHardlyLeans()
        {
            var rule = Boulders;
            rule.Upright = true;
            Assert.That(Strew(rule).Select(p => Vector3.Angle(p.Rotation * Vector3.up, Vector3.up)), Is.All.LessThan(5f));
            Assert.That(Strew(Boulders).Max(p => Vector3.Angle(p.Rotation * Vector3.up, Vector3.up)), Is.GreaterThan(5f));
        }

        [Test]
        public void AClimbLimitKeepsShapesNearTheRoadsFloor()
        {
            var rule = new DecorRule(3f, 4f, 20f, 1f, 2f, 0f, 0f, false, 2f);
            var free = rule;
            free.MaxClimb = 0f;
            var limited = Strew(rule);
            Assert.That(limited, Is.Not.Empty);
            Assert.That(limited.Length, Is.LessThan(Strew(free).Length));
            foreach (var placement in limited)
            {
                Assert.That(placement.Position.y - _field.RoadFloor(placement.Position.x, placement.Position.z), Is.LessThanOrEqualTo(2.001f));
            }
        }

        [Test]
        public void NothingStandsOnAMarker()
        {
            var placements = Strew(new DecorRule(0.5f, -12f, 0f, 0.5f, 1.5f, 14f, 0f));
            Assert.That(placements, Is.Not.Empty);
            foreach (var marker in _layout.Markers)
            {
                var keep = Mathf.Max(marker.Radius, Mathf.Max(marker.Size.x, marker.Size.z) * 0.5f);
                foreach (var placement in placements)
                {
                    var apart = Vector2.Distance(new Vector2(placement.Position.x, placement.Position.z), new Vector2(marker.Position.x, marker.Position.z));
                    Assert.That(apart, Is.GreaterThanOrEqualTo(keep + placement.Size * 0.5f - 0.001f));
                }
            }
        }

        [Test]
        public void AStationFloorIsGroundToStandOnNotTheTerrainSunkUnderIt()
        {
            var middle = CourseTestHelper.World(_layout, 1, 0f, 0f, 20f);
            Assert.That(_field.SurfaceHeight(middle.x, middle.z), Is.EqualTo(middle.y).Within(0.01f));
        }

        [Test]
        public void SizesStayWithinTheRule()
        {
            Assert.That(Strew(Boulders).Select(p => p.Size), Is.All.InRange(Boulders.SizeMin, Boulders.SizeMax));
        }

        [Test]
        public void ASparserRuleGivesFewer()
        {
            var sparse = Boulders;
            sparse.Spacing = 16f;
            Assert.That(Strew(sparse).Length, Is.LessThan(Strew(Boulders).Length / 2));
        }

        [Test]
        public void BothSidesOfTheRoadAreDressed()
        {
            var sample = CourseTestHelper.MidPassage(_layout);
            var right = Quaternion.Euler(0f, sample.Yaw, 0f) * Vector3.right;
            var near = Strew(Boulders).Where(p => Vector2.Distance(new Vector2(p.Position.x, p.Position.z),
                new Vector2(sample.Position.x, sample.Position.z)) < 30f).ToArray();
            Assert.That(near.Any(p => Vector3.Dot(p.Position - sample.Position, right) > 0f), Is.True);
            Assert.That(near.Any(p => Vector3.Dot(p.Position - sample.Position, right) < 0f), Is.True);
        }

        /// <summary>Sideways positions (right positive) of what is strewn beside the middle of a 100 m connector.</summary>
        private static float[] BesideAConnector(RoadProfile profile, DecorRule rule)
        {
            var layout = CourseLayout.Compute(CourseTestHelper.WithConnector(profile));
            var samples = CourseTestHelper.Connector(layout);
            var middle = samples[samples.Length / 2];
            var back = Quaternion.Inverse(Quaternion.Euler(0f, middle.Yaw, 0f));
            return CourseScatter.Compute(layout, new CanyonHeightField(layout), new[] { rule }, 1)
                .Select(p => (local: back * (p.Position - middle.Position), p.Size))
                .Where(p => Mathf.Abs(p.local.z) < 20f && Mathf.Abs(p.local.x) < 40f)
                .Select(p => p.local.x - Mathf.Sign(p.local.x) * p.Size * 0.5f)
                .ToArray();
        }

        [Test]
        public void AnOpenSideIsLeftBare()
        {
            var sides = BesideAConnector(new RoadProfile(26f, RoadSide.Right), Boulders);
            Assert.That(sides, Is.Not.Empty);
            Assert.That(sides, Is.All.LessThan(0f));
        }

        [Test]
        public void BesideALedgeTheDecorationStandsBeyondIt()
        {
            var rule = new DecorRule(2f, 0.5f, 3f, 1f, 2f, 0f, 0f, false, 2f);
            var sides = BesideAConnector(new RoadProfile(26f, ledgeSide: RoadSide.Left), rule);
            var left = sides.Where(x => x < 0f).ToArray();
            Assert.That(left, Is.Not.Empty, "the climb limit counts from the ledge's top");
            Assert.That(left, Is.All.LessThanOrEqualTo(-21f + 0.001f));
        }

        [Test]
        public void TheSameSeedGivesTheSamePlacesAndAnotherSeedOthers()
        {
            var first = Strew(Boulders).Select(p => p.Position).ToArray();
            Assert.That(Strew(Boulders).Select(p => p.Position), Is.EqualTo(first));
            Assert.That(Strew(Boulders, 2).Select(p => p.Position), Is.Not.EqualTo(first));
        }
    }
}
