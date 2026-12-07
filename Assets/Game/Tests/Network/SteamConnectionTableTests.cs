using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class SteamConnectionTableTests
    {
        [Test]
        public void IdsStartAtOneBecauseZeroIsMirrorsLocalConnection()
        {
            var table = new SteamConnectionTable();

            Assert.That(table.Add(900000u), Is.EqualTo(1));
            Assert.That(table.Add(4000000000u), Is.EqualTo(2), "a handle can be any unsigned value");
        }

        [Test]
        public void AddingTheSameHandleTwiceKeepsItsId()
        {
            var table = new SteamConnectionTable();
            var first = table.Add(77u);

            Assert.That(table.Add(77u), Is.EqualTo(first));
            Assert.That(table.Count, Is.EqualTo(1));
        }

        [Test]
        public void HandleAndIdFindEachOther()
        {
            var table = new SteamConnectionTable();
            var id = table.Add(77u);

            Assert.That(table.TryGetId(77u, out var foundId), Is.True);
            Assert.That(foundId, Is.EqualTo(id));
            Assert.That(table.TryGetHandle(id, out var foundHandle), Is.True);
            Assert.That(foundHandle, Is.EqualTo(77u));
            Assert.That(table.TryGetId(78u, out _), Is.False);
            Assert.That(table.TryGetHandle(99, out _), Is.False);
        }

        [Test]
        public void ARemovedIdIsNotReusedSoALateMessageCannotReachANewConnection()
        {
            var table = new SteamConnectionTable();
            var old = table.Add(10u);

            Assert.That(table.Remove(10u), Is.True);
            var fresh = table.Add(11u);

            Assert.That(fresh, Is.Not.EqualTo(old));
            Assert.That(table.TryGetHandle(old, out _), Is.False);
            Assert.That(table.Remove(10u), Is.False, "already gone");
        }

        [Test]
        public void ClearForgetsEverythingButNotTheIdCounter()
        {
            var table = new SteamConnectionTable();
            var old = table.Add(10u);

            table.Clear();

            Assert.That(table.Count, Is.EqualTo(0));
            Assert.That(table.Add(10u), Is.Not.EqualTo(old));
        }
    }
}
