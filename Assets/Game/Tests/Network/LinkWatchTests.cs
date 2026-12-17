using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class LinkWatchTests
    {
        private const float Stall = 1f;

        [Test]
        public void ItIsFineWhileThingsArriveAndStalledAfterTheThreshold()
        {
            var watch = new LinkWatch(Stall);
            Assert.That(watch.Update(true, true, 0.2f), Is.EqualTo(LinkState.Ok));
            Assert.That(watch.Update(true, true, 0.99f), Is.EqualTo(LinkState.Ok));
            Assert.That(watch.Update(true, true, 1f), Is.EqualTo(LinkState.Stalled));
        }

        [Test]
        public void ItRecoversWhenTheSilenceEnds()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, true, 3f);
            Assert.That(watch.Update(true, true, 0.01f), Is.EqualTo(LinkState.Ok));
        }

        [Test]
        public void SilenceWhileStillConnectingIsNotAStall()
        {
            var watch = new LinkWatch(Stall);
            Assert.That(watch.Update(true, false, 30f), Is.EqualTo(LinkState.Ok));
        }

        [Test]
        public void ALinkThatWasUpAndStoppedIsLost()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, true, 0f);
            Assert.That(watch.Update(false, false, 0f), Is.EqualTo(LinkState.Lost));
        }

        [Test]
        public void ALinkThatNeverCameUpHasFailed()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, false, 0f);
            Assert.That(watch.Update(false, false, 0f), Is.EqualTo(LinkState.Failed));
        }

        [Test]
        public void TheEndIsFinal()
        {
            var lost = new LinkWatch(Stall);
            lost.Update(true, true, 0f);
            lost.Update(false, false, 0f);
            Assert.That(lost.Update(true, true, 0f), Is.EqualTo(LinkState.Lost), "a new connection is a new session, not this link");

            var failed = new LinkWatch(Stall);
            failed.Update(false, false, 0f);
            Assert.That(failed.Update(true, true, 0f), Is.EqualTo(LinkState.Failed));
        }

        [Test]
        public void AStalledLinkThatDropsIsLostNotFine()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, true, 5f);
            Assert.That(watch.Update(false, false, 5f), Is.EqualTo(LinkState.Lost));
        }

        [Test]
        public void AbandoningALinkThatNeverGotItsWorldIsFinalAndFailed()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, true, 0f);
            watch.Abandon();
            Assert.That(watch.State, Is.EqualTo(LinkState.Failed));
            Assert.That(watch.Update(true, true, 0f), Is.EqualTo(LinkState.Failed));
            Assert.That(watch.Update(false, false, 0f), Is.EqualTo(LinkState.Failed), "stopping the network afterwards does not turn it into Lost");
        }

        [Test]
        public void AbandoningDoesNotHideALostLink()
        {
            var watch = new LinkWatch(Stall);
            watch.Update(true, true, 0f);
            watch.Update(false, false, 0f);
            watch.Abandon();
            Assert.That(watch.State, Is.EqualTo(LinkState.Lost));
        }
    }
}
