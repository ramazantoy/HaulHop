using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class SkidRuleTests
    {
        private VehicleFxConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<VehicleFxConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void BelowTheThreshold_TheTyresAreQuiet_AtFullSlipTheyAreAsLoudAsTheyGet()
        {
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 10f, skid: 0.3f), _config), Is.EqualTo(0f));
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 10f, skid: 1f), _config), Is.EqualTo(1f));
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 10f, skid: 0.75f), _config), Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void ParkedOrInTheAirOrTooSlow_TheyAreQuiet()
        {
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 10f, skid: 1f, parked: true), _config), Is.EqualTo(0f));
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 10f, skid: 1f, grounded: 0), _config), Is.EqualTo(0f));
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: 1f, skid: 1f), _config), Is.EqualTo(0f));
        }

        [Test]
        public void ReversingSquealsLikeDrivingForwards()
        {
            Assert.That(SkidRule.Amount(FeelFixture.Feel(speed: -10f, skid: 1f), _config), Is.EqualTo(1f));
        }
    }
}
