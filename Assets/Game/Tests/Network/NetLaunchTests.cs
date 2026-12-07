using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class NetLaunchTests
    {
        [Test]
        public void NothingIsAskedAtFirst()
        {
            var launch = new NetLaunch();

            Assert.That(launch.IsSet, Is.False);
            Assert.That(launch.Mode, Is.EqualTo(NetLaunchMode.None));
        }

        [Test]
        public void HostingKeepsTheTransportAndNoAddress()
        {
            var launch = new NetLaunch();

            launch.Host(NetTransportKind.Steam);

            Assert.That(launch.IsSet, Is.True);
            Assert.That(launch.Mode, Is.EqualTo(NetLaunchMode.Host));
            Assert.That(launch.Transport, Is.EqualTo(NetTransportKind.Steam));
            Assert.That(launch.Address, Is.Empty);
        }

        [Test]
        public void JoiningKeepsTheAddress()
        {
            var launch = new NetLaunch();

            launch.Join(NetTransportKind.Steam, "76561198000000000");

            Assert.That(launch.Mode, Is.EqualTo(NetLaunchMode.Client));
            Assert.That(launch.Address, Is.EqualTo("76561198000000000"));
        }

        [Test]
        public void ClearingForgetsEverything()
        {
            var launch = new NetLaunch();
            launch.Join(NetTransportKind.Steam, "1");

            launch.Clear();

            Assert.That(launch.IsSet, Is.False);
            Assert.That(launch.Transport, Is.EqualTo(NetTransportKind.Kcp));
            Assert.That(launch.Address, Is.Empty);
        }
    }
}
