using HaulHop.Stations;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Stations
{
    public sealed class PlateRuleTests
    {
        private static readonly SwitchSpec Plate = new SwitchSpec(2, 0, new Vector3(10f, 3.5f, 20f), 2f, false);

        private static bool Pressed(Vector3 vehicle) => PlateRule.Pressed(Plate, vehicle, -0.5f, 2f);

        [Test]
        public void AVehicleOnThePlateIsOn() => Assert.That(Pressed(new Vector3(10f, 4.4f, 20f)), Is.True);

        [Test]
        public void TheEdgeCounts() => Assert.That(Pressed(new Vector3(12f, 4.4f, 20f)), Is.True);

        [Test]
        public void AVehicleBesideThePlateIsNot() => Assert.That(Pressed(new Vector3(12.1f, 4.4f, 20f)), Is.False);

        [Test]
        public void DistanceIsSeenFromAboveInBothAxes()
        {
            Assert.That(Pressed(new Vector3(11.5f, 4.4f, 21.5f)), Is.False, "1.5 m each way is 2.1 m away");
            Assert.That(Pressed(new Vector3(11.4f, 4.4f, 21.4f)), Is.True, "1.4 m each way is 1.98 m away");
        }

        [Test]
        public void ARoadBeneathTheLedgeIsNotThePlate() => Assert.That(Pressed(new Vector3(10f, 1f, 20f)), Is.False);

        [Test]
        public void AVehicleHungHighOverThePlateIsNot() => Assert.That(Pressed(new Vector3(10f, 7f, 20f)), Is.False);

        [Test]
        public void TheHeightBoundsAreInclusive()
        {
            Assert.That(Pressed(new Vector3(10f, 3f, 20f)), Is.True);
            Assert.That(Pressed(new Vector3(10f, 5.5f, 20f)), Is.True);
            Assert.That(Pressed(new Vector3(10f, 2.99f, 20f)), Is.False);
            Assert.That(Pressed(new Vector3(10f, 5.51f, 20f)), Is.False);
        }
    }
}
