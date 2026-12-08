using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Platform
{
    public sealed class VehiclePickRulesTests
    {
        private const LobbyVehicle T = LobbyVehicle.Truck;
        private const LobbyVehicle B = LobbyVehicle.Buggy;
        private const LobbyVehicle N = LobbyVehicle.None;

        private static LobbyMember[] Pair(LobbyVehicle owner, LobbyVehicle guest) => new[]
        {
            new LobbyMember(1, "host", null, false, true, owner),
            new LobbyMember(2, "guest", null, false, false, guest),
        };

        [Test]
        public void AVehicleTheOtherPlayerHoldsCannotBePicked()
        {
            Assert.That(VehiclePickRules.CanPick(Pair(T, N), false, T), Is.False);
            Assert.That(VehiclePickRules.CanPick(Pair(T, N), false, B), Is.True);
            Assert.That(VehiclePickRules.CanPick(Pair(N, B), true, B), Is.False);
        }

        [Test]
        public void LettingGoAndPickingAloneAlwaysWork()
        {
            Assert.That(VehiclePickRules.CanPick(Pair(T, B), false, N), Is.True);
            Assert.That(VehiclePickRules.CanPick(new[] { new LobbyMember(1, "h", null, false, true) }, true, T), Is.True);
            Assert.That(VehiclePickRules.CanPick(null, true, T), Is.True);
        }

        [Test]
        public void TheGuestYieldsAClashAndTheOwnerNever()
        {
            Assert.That(VehiclePickRules.GuestMustYield(Pair(T, T), false), Is.True);
            Assert.That(VehiclePickRules.GuestMustYield(Pair(T, T), true), Is.False);
        }

        [Test]
        public void NoClashWhenTheyDifferOrNobodyHoldsOne()
        {
            Assert.That(VehiclePickRules.GuestMustYield(Pair(T, B), false), Is.False);
            Assert.That(VehiclePickRules.GuestMustYield(Pair(N, N), false), Is.False);
            Assert.That(VehiclePickRules.GuestMustYield(Pair(T, N), false), Is.False);
        }

        [Test]
        public void BothChosenNeedsTwoDifferentVehicles()
        {
            Assert.That(VehiclePickRules.BothChosen(Pair(T, B)), Is.True);
            Assert.That(VehiclePickRules.BothChosen(Pair(T, T)), Is.False);
            Assert.That(VehiclePickRules.BothChosen(Pair(T, N)), Is.False);
            Assert.That(VehiclePickRules.BothChosen(null), Is.False);
        }
    }
}
