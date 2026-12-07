using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class SteamChannelsTests
    {
        [Test]
        public void TheReliableChannelSendsReliably()
        {
            Assert.That(SteamChannels.SendFlags(SteamChannels.Reliable), Is.EqualTo(SteamChannels.SendReliable));
            Assert.That(SteamChannels.SendReliable, Is.EqualTo(8), "k_nSteamNetworkingSend_Reliable");
        }

        [Test]
        public void TheUnreliableChannelSendsUnreliably()
        {
            Assert.That(SteamChannels.SendFlags(SteamChannels.Unreliable), Is.EqualTo(SteamChannels.SendUnreliable));
            Assert.That(SteamChannels.SendUnreliable, Is.EqualTo(0), "k_nSteamNetworkingSend_Unreliable");
        }

        [Test]
        public void UnreliablePacketsStayInsideOneDatagram()
        {
            Assert.That(SteamChannels.MaxPacketSize(SteamChannels.Unreliable), Is.LessThanOrEqualTo(1200));
            Assert.That(SteamChannels.MaxPacketSize(SteamChannels.Reliable),
                Is.GreaterThan(SteamChannels.MaxPacketSize(SteamChannels.Unreliable)));
        }

        [Test]
        public void AnUnknownChannelIsTreatedAsReliable()
        {
            Assert.That(SteamChannels.SendFlags(5), Is.EqualTo(SteamChannels.SendReliable));
        }
    }
}
