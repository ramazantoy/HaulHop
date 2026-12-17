using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class ClientStageWatchTests
    {
        private const float Limit = 30f;

        [Test]
        public void ItWaitsOutTheWorldStageUpToTheLimit()
        {
            var watch = new ClientStageWatch(Limit);
            Assert.That(watch.Update(ClientStage.World, 29f), Is.False);
            Assert.That(watch.Update(ClientStage.World, 1f), Is.True);
        }

        [Test]
        public void TheWorldAndStartingStagesShareOneWait()
        {
            var watch = new ClientStageWatch(Limit);
            watch.Update(ClientStage.World, 20f);
            Assert.That(watch.Update(ClientStage.Starting, 10f), Is.True);
        }

        [Test]
        public void ConnectingDoesNotCountAndRestartsTheWait()
        {
            var watch = new ClientStageWatch(Limit);
            watch.Update(ClientStage.World, 25f);
            watch.Update(ClientStage.FindingRoute, 100f);
            Assert.That(watch.Update(ClientStage.World, 25f), Is.False, "a link that dropped and came back starts over");
        }

        [Test]
        public void DoneNeverTimesOut()
        {
            var watch = new ClientStageWatch(Limit);
            Assert.That(watch.Update(ClientStage.Done, 1000f), Is.False);
        }

        [Test]
        public void ATimeoutStays()
        {
            var watch = new ClientStageWatch(Limit);
            watch.Update(ClientStage.World, 31f);
            Assert.That(watch.Update(ClientStage.Done, 0f), Is.True);
        }
    }
}
