using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class SwitchHoldTests
    {
        private const float Hold = 0.5f;

        [Test]
        public void AnUntouchedSwitchIsOff()
        {
            var hold = new SwitchHold();
            Assert.That(hold.Step(false, 10f, Hold), Is.False);
        }

        [Test]
        public void APressedSwitchIsOn()
        {
            var hold = new SwitchHold();
            Assert.That(hold.Step(true, 10f, Hold), Is.True);
        }

        [Test]
        public void ItStaysOnForTheHoldTimeAfterTheWeightLeaves()
        {
            var hold = new SwitchHold();
            hold.Step(true, 10f, Hold);
            Assert.That(hold.Step(false, 10.3f, Hold), Is.True);
            Assert.That(hold.Step(false, 10.49f, Hold), Is.True);
            Assert.That(hold.Step(false, 10.5f, Hold), Is.False);
        }

        [Test]
        public void ABounceRestartsTheHold()
        {
            var hold = new SwitchHold();
            hold.Step(true, 10f, Hold);
            hold.Step(false, 10.4f, Hold);
            hold.Step(true, 10.45f, Hold);
            Assert.That(hold.Step(false, 10.9f, Hold), Is.True, "0.45 s after the second press");
            Assert.That(hold.Step(false, 11f, Hold), Is.False);
        }

        [Test]
        public void ZeroHoldFollowsThePlate()
        {
            var hold = new SwitchHold();
            hold.Step(true, 10f, 0f);
            Assert.That(hold.Step(false, 10f, 0f), Is.False);
        }
    }
}
