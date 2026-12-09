using HaulHop.Network;
using HaulHop.Tests.Vehicles;
using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class FeelPackingTests
    {
        private static VehicleFeel RoundTrip(in VehicleFeel feel) => FeelPacking.Unpack(FeelPacking.Pack(feel), 3f, 0.4f);

        [Test]
        public void EveryFieldSurvivesTheTrip()
        {
            var feel = FeelFixture.Feel(throttle: 0.5f, skid: 0.25f, grounded: 0b1010_0101u, boosting: true, nitro: 0.6f, parked: true, jumps: 5,
                landings: 3, landingSpeed: 9.5f, impacts: 6, impactSpeed: 4f);

            var back = RoundTrip(feel);

            Assert.That(back.Throttle, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(back.Skid, Is.EqualTo(0.25f).Within(0.01f));
            Assert.That(back.GroundedMask, Is.EqualTo(0b1010_0101u));
            Assert.That(back.Boosting, Is.True);
            Assert.That(back.Nitro, Is.EqualTo(0.6f).Within(0.01f));
            Assert.That(back.Parked, Is.True);
            Assert.That(back.JumpCount, Is.EqualTo(5));
            Assert.That(back.LandingCount, Is.EqualTo(3));
            Assert.That(back.ImpactCount, Is.EqualTo(6));
            Assert.That(back.LandingSpeed, Is.EqualTo(9.5f).Within(0.1f));
            Assert.That(back.ImpactSpeed, Is.EqualTo(4f).Within(0.1f));
        }

        [Test]
        public void TheReceiverSuppliesSpeedAndEngineSpeed()
        {
            var back = RoundTrip(FeelFixture.Feel(speed: 20f, rpm: 0.9f));

            Assert.That(back.Speed, Is.EqualTo(3f));
            Assert.That(back.Rpm, Is.EqualTo(0.4f));
        }

        [Test]
        public void ReverseThrottleKeepsItsSign()
        {
            Assert.That(RoundTrip(FeelFixture.Feel(throttle: -1f)).Throttle, Is.EqualTo(-1f).Within(0.01f));
            Assert.That(RoundTrip(FeelFixture.Feel(throttle: -0.3f)).Throttle, Is.EqualTo(-0.3f).Within(0.01f));
        }

        [Test]
        public void NoNitroStaysNoNitro()
        {
            Assert.That(RoundTrip(FeelFixture.Feel(nitro: -1f)).Nitro, Is.LessThan(0f));
            Assert.That(RoundTrip(FeelFixture.Feel(nitro: 0f)).Nitro, Is.Zero, "an empty tank is not a missing one");
        }

        [Test]
        public void ValuesOutsideTheRangeAreHeldAtTheEdge()
        {
            var back = RoundTrip(FeelFixture.Feel(throttle: 4f, skid: 3f, landingSpeed: 500f, impactSpeed: -2f));

            Assert.That(back.Throttle, Is.EqualTo(1f).Within(0.01f));
            Assert.That(back.Skid, Is.EqualTo(1f).Within(0.01f));
            Assert.That(back.LandingSpeed, Is.EqualTo(255f / 8f).Within(0.01f));
            Assert.That(back.ImpactSpeed, Is.Zero);
        }

        [Test]
        public void TheFieldsDoNotBleedIntoEachOther()
        {
            var back = RoundTrip(FeelFixture.Feel(grounded: 0xFFu, jumps: 7, landings: 0, impacts: 0));

            Assert.That(back.JumpCount, Is.EqualTo(7));
            Assert.That(back.LandingCount, Is.Zero);
            Assert.That(back.ImpactCount, Is.Zero);
            Assert.That(back.Throttle, Is.Zero);
            Assert.That(back.Skid, Is.Zero);
            Assert.That(back.Boosting || back.Parked, Is.False);
        }

        [Test]
        public void ACountPastTheMaskWraps()
        {
            Assert.That(RoundTrip(FeelFixture.Feel(jumps: 9)).JumpCount, Is.EqualTo(1));
        }
    }
}
