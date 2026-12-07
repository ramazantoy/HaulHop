using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Platform
{
    public sealed class LobbyRulesTests
    {
        private static LobbyMember Member(ulong id, bool ready, bool owner) => new LobbyMember(id, "p" + id, null, ready, owner);

        [Test]
        public void TheOwnerAloneCanStart()
        {
            var members = new[] { Member(1, false, true) };

            Assert.That(LobbyRules.CanStart(members, true), Is.True);
        }

        [Test]
        public void TheOwnerWaitsForTheOtherToBeReady()
        {
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true), Member(2, false, false) }, true), Is.False);
            Assert.That(LobbyRules.CanStart(new[] { Member(1, false, true), Member(2, true, false) }, true), Is.True);
        }

        [Test]
        public void OnlyTheOwnerStarts()
        {
            var members = new[] { Member(1, true, true), Member(2, true, false) };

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
