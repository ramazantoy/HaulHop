using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Platform
{
    public sealed class LobbyRulesTests
    {
        private static LobbyMember Member(ulong id, bool ready, bool owner, LobbyVehicle vehicle = LobbyVehicle.None) =>
            new LobbyMember(id, "p" + id, null, ready, owner, vehicle);

        [Test]
        public void TheOwnerAloneCanStartOnceTheyHoldAVehicle()
        {
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true) }, true), Is.False);
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true, LobbyVehicle.Truck) }, true), Is.True);
        }

        [Test]
        public void TheOwnerWaitsForTheOtherToBeReady()
        {
            var truck = LobbyVehicle.Truck;
            var buggy = LobbyVehicle.Buggy;
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true, truck), Member(2, false, false, buggy) }, true), Is.False);
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true, truck), Member(2, true, false, buggy) }, true), Is.True);
        }

        [Test]
        public void TheOtherMustHoldADifferentVehicle()
        {
            var truck = LobbyVehicle.Truck;
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true, truck), Member(2, true, false) }, true), Is.False);
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true, truck), Member(2, true, false, truck) }, true), Is.False);
        }

        [Test]
        public void OnlyTheOwnerStarts()
        {
            var members = new[] { Member(1, true, true, LobbyVehicle.Truck), Member(2, true, false, LobbyVehicle.Buggy) };

            Assert.That(LobbyRules.CanStart(members, false), Is.False);
        }

        [Test]
        public void NoLobbyCannotStart()
        {
            Assert.That(LobbyRules.CanStart(new LobbyMember[0], true), Is.False);
            Assert.That(LobbyRules.CanStart(null, true), Is.False);
        }
    }
}
