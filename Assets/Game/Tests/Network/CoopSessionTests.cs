using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class CoopSessionTests
    {
        [Test]
        public void NothingIsAskedAtFirst()
        {
            var session = new CoopSession();

            Assert.That(session.IsActive, Is.False);
            Assert.That(session.HasRequest, Is.False);
            Assert.That(session.Role, Is.EqualTo(CoopRole.None));
            Assert.That(session.TakeRequest(), Is.Null);
        }

        [Test]
        public void HostingKeepsTheTransportAndNoAddress()
        {
            var session = new CoopSession();

            session.Host(NetTransportKind.Steam);

            Assert.That(session.IsActive, Is.True);
            Assert.That(session.Role, Is.EqualTo(CoopRole.Host));
            var request = session.TakeRequest().Value;
            Assert.That(request.Role, Is.EqualTo(CoopRole.Host));
            Assert.That(request.Transport, Is.EqualTo(NetTransportKind.Steam));
            Assert.That(request.Address, Is.Empty);
        }

        [Test]
        public void JoiningKeepsTheAddress()
        {
            var session = new CoopSession();

            session.Join(NetTransportKind.Steam, "76561198000000000");

            var request = session.TakeRequest().Value;
            Assert.That(request.Role, Is.EqualTo(CoopRole.Client));
            Assert.That(request.Address, Is.EqualTo("76561198000000000"));
        }

        [Test]
        public void ARequestIsTakenOnceButTheSessionStaysActive()
        {
            var session = new CoopSession();
            session.Host(NetTransportKind.Kcp);

            session.TakeRequest();

            Assert.That(session.HasRequest, Is.False);
            Assert.That(session.TakeRequest(), Is.Null);
            Assert.That(session.IsActive, Is.True);
            Assert.That(session.Role, Is.EqualTo(CoopRole.Host));
        }

        [Test]
        public void EndingForgetsEverything()
        {
            var session = new CoopSession();
            session.Join(NetTransportKind.Steam, "1");
            session.TakeRequest();

            session.End();

            Assert.That(session.IsActive, Is.False);
            Assert.That(session.Role, Is.EqualTo(CoopRole.None));
            Assert.That(session.Transport, Is.EqualTo(NetTransportKind.Kcp));
            Assert.That(session.Address, Is.Empty);
        }

        [Test]
        public void EndingBeforeTheSceneTookTheRequestDropsIt()
        {
            var session = new CoopSession();
            session.Host(NetTransportKind.Steam);

            session.End();

            Assert.That(session.HasRequest, Is.False);
            Assert.That(session.TakeRequest(), Is.Null);
        }

        [Test]
        public void ARoleIsNotCarriedFromOneSessionToTheNext()
        {
            // The player who left as a client hosts the next game.
            var session = new CoopSession();
            session.Join(NetTransportKind.Steam, "1");
            session.TakeRequest();
            session.End();

            session.Host(NetTransportKind.Steam);

            var request = session.TakeRequest().Value;
            Assert.That(request.Role, Is.EqualTo(CoopRole.Host));
            Assert.That(request.Address, Is.Empty);
        }

        [Test]
        public void AnInterruptionDropsAPendingRequestButKeepsTheRoleAndAddress()
        {
            var session = new CoopSession();
            session.Join(NetTransportKind.Steam, "42");

            session.Interrupt();

            Assert.That(session.HasRequest, Is.False);
            Assert.That(session.IsActive, Is.True);
            Assert.That(session.Role, Is.EqualTo(CoopRole.Client));
            Assert.That(session.Transport, Is.EqualTo(NetTransportKind.Steam));
            Assert.That(session.Address, Is.EqualTo("42"));
        }
    }
}
