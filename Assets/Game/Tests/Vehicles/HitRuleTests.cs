using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Vehicles
{
    public sealed class HitRuleTests
    {
        [Test]
        public void TooSoftAHitIsNone()
        {
            Assert.That(HitRule.Intensity(1.9f, 2f, 8f), Is.EqualTo(HitRule.None));
        }

        [Test]
        public void JustEnoughIsTheSoftestHeard_NotNone()
        {
            var soft = HitRule.Intensity(2f, 2f, 8f);

            Assert.That(soft, Is.EqualTo(0f));
            Assert.That(soft, Is.Not.EqualTo(HitRule.None));
        }

        [Test]
        public void HarderIsLouder_AndItStopsAtTheHardSpeed()
        {
            Assert.That(HitRule.Intensity(5f, 2f, 8f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(HitRule.Intensity(8f, 2f, 8f), Is.EqualTo(1f));
            Assert.That(HitRule.Intensity(40f, 2f, 8f), Is.EqualTo(1f));
        }
    }
}
