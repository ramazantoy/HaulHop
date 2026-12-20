using HaulHop.Stations;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Stations
{
    public sealed class SeesawZonesTests
    {
        private static readonly Vector3 Size = new Vector3(4f, 0.4f, 10f);

        [Test]
        public void TheLowEndIsTheFirstStretchOfTheBoard()
        {
            Assert.That(SeesawZones.OnLowEnd(new Vector3(0f, 1f, -4f), Size, 3.5f, 2.5f), Is.True);
            Assert.That(SeesawZones.OnLowEnd(new Vector3(0f, 1f, -1f), Size, 3.5f, 2.5f), Is.False, "the middle");
            Assert.That(SeesawZones.OnLowEnd(new Vector3(0f, 1f, 4f), Size, 3.5f, 2.5f), Is.False, "the other end");
        }

        [Test]
        public void TheHighEndIsTheLastStretchOfTheBoard()
        {
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0.5f, 1f, 4.5f), Size, 4f, 2.5f), Is.True);
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0f, 1f, 0.5f), Size, 4f, 2.5f), Is.False);
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0f, 1f, -4f), Size, 4f, 2.5f), Is.False);
        }

        [Test]
        public void SomethingBesideOrFarAboveOrBelowTheBoardIsNotOnIt()
        {
            Assert.That(SeesawZones.OnHighEnd(new Vector3(3f, 1f, 4.5f), Size, 4f, 2.5f), Is.False, "beside");
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0f, 4f, 4.5f), Size, 4f, 2.5f), Is.False, "above");
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0f, -1f, 4.5f), Size, 4f, 2.5f), Is.False, "below");
        }

        [Test]
        public void AnEdgeCountsALittleOver()
        {
            Assert.That(SeesawZones.OnHighEnd(new Vector3(2.2f, 1f, 5.2f), Size, 4f, 2.5f), Is.True);
            Assert.That(SeesawZones.OnHighEnd(new Vector3(0f, 1f, 5.4f), Size, 4f, 2.5f), Is.False);
        }
    }
}
