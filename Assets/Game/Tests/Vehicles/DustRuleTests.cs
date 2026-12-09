using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class DustRuleTests
    {
        private VehicleFxConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<VehicleFxConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void OnlyAWheelOnTheGroundKicksUpDust()
        {
            var feel = FeelFixture.Feel(speed: 14f, grounded: 0b0101u);

            Assert.That(DustRule.Rate(feel, 0, _config), Is.GreaterThan(0f));
            Assert.That(DustRule.Rate(feel, 1, _config), Is.EqualTo(0f));
            Assert.That(DustRule.Rate(feel, 2, _config), Is.GreaterThan(0f));
            Assert.That(DustRule.Rate(feel, 3, _config), Is.EqualTo(0f));
        }

        [Test]
        public void DustGrowsWithSpeed_FromNothingAtAStandstillToTheFullRate()
        {
            Assert.That(DustRule.Rate(FeelFixture.Feel(speed: 0f), 0, _config), Is.EqualTo(0f));
            Assert.That(DustRule.Rate(FeelFixture.Feel(speed: 14f), 0, _config), Is.EqualTo(_config.DustRate).Within(0.001f));
            Assert.That(DustRule.Rate(FeelFixture.Feel(speed: 30f), 0, _config), Is.EqualTo(_config.DustRate).Within(0.001f));
            var half = DustRule.Rate(FeelFixture.Feel(speed: 7.75f), 0, _config);
            Assert.That(half, Is.GreaterThan(0f).And.LessThan(_config.DustRate));
        }

        [Test]
        public void SlippingAddsDust_UnlessParked()
        {
            var rolling = DustRule.Rate(FeelFixture.Feel(speed: 14f), 0, _config);
            var slipping = DustRule.Rate(FeelFixture.Feel(speed: 14f, skid: 1f), 0, _config);
            var parked = DustRule.Rate(FeelFixture.Feel(speed: 14f, skid: 1f, parked: true), 0, _config);

            Assert.That(slipping, Is.EqualTo(rolling + _config.DustSkidRate).Within(0.001f));
            Assert.That(parked, Is.EqualTo(rolling).Within(0.001f));
        }

        [Test]
        public void ReversingKicksUpAsMuchDustAsDrivingForwards()
        {
            Assert.That(DustRule.Rate(FeelFixture.Feel(speed: -14f), 0, _config), Is.EqualTo(_config.DustRate).Within(0.001f));
        }
    }
}
