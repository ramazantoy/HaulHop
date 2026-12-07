using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class WheelPackingTests
    {
        [Test]
        public void EveryWheelKeepsItsOwnValue()
        {
            var packed = 0UL;
            for (var i = 0; i < WheelPacking.MaxWheels; i++) packed = WheelPacking.Set(packed, i, i / 7f);

            for (var i = 0; i < WheelPacking.MaxWheels; i++)
                Assert.That(WheelPacking.Get(packed, i), Is.EqualTo(i / 7f).Within(0.003f), "wheel " + i);
        }

        [Test]
        public void SettingAWheelAgainReplacesItsValueOnly()
        {
            var packed = WheelPacking.Set(WheelPacking.Set(0UL, 1, 1f), 2, 1f);

            packed = WheelPacking.Set(packed, 1, 0f);

            Assert.That(WheelPacking.Get(packed, 1), Is.Zero);
            Assert.That(WheelPacking.Get(packed, 2), Is.EqualTo(1f));
        }

        [Test]
        public void ValuesOutOfRangeAreHeldToIt()
        {
            Assert.That(WheelPacking.Get(WheelPacking.Set(0UL, 0, 4f), 0), Is.EqualTo(1f));
            Assert.That(WheelPacking.Get(WheelPacking.Set(0UL, 0, -1f), 0), Is.Zero);
        }
    }
}
