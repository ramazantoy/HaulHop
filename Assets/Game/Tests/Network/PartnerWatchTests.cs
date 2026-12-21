using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class PartnerWatchTests
    {
        [Test]
        public void ARoomThatNeverHadAPartnerIsJustWaiting()
        {
            var watch = new PartnerWatch();
            Assert.That(watch.Update(true, false, false), Is.False);
            Assert.That(watch.Update(true, false, false), Is.False);
        }

        [Test]
        public void ThePartnerIsNotGoneWhileConnected()
        {
            var watch = new PartnerWatch();
            Assert.That(watch.Update(true, true, false), Is.False);
        }

        [Test]
        public void ThePartnerIsGoneAfterBeingConnectedAndDropping()
        {
            var watch = new PartnerWatch();
            watch.Update(true, true, false);
            Assert.That(watch.Update(true, false, false), Is.True);
            Assert.That(watch.Gone, Is.True);
        }

        [Test]
        public void ThePartnerComingBackEndsIt()
        {
            var watch = new PartnerWatch();
            watch.Update(true, true, false);
            watch.Update(true, false, false);
            Assert.That(watch.Update(true, true, false), Is.False);
        }

        [Test]
        public void ASecondDropIsGoneAgain()
        {
            var watch = new PartnerWatch();
            watch.Update(true, true, false);
            watch.Update(true, false, false);
            watch.Update(true, true, false);
            Assert.That(watch.Update(true, false, false), Is.True);
        }

        [Test]
        public void NobodyIsGoneOnceTheCourseIsFinished()
        {
            var watch = new PartnerWatch();
            watch.Update(true, true, false);
            Assert.That(watch.Update(true, false, true), Is.False);
        }

        [Test]
        public void TheClientNeverSeesItsHostAsGone()
        {
            var watch = new PartnerWatch();
            watch.Update(false, true, false);
            Assert.That(watch.Update(false, false, false), Is.False);
        }
    }
}
