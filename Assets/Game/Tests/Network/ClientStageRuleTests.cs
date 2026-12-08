using HaulHop.Menu;
using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class ClientStageRuleTests
    {
        [Test]
        public void TheStagesFollowTheConnectionTheWorldAndThePhase()
        {
            Assert.That(ClientStageRule.Of(false, false, RoomPhase.Waiting), Is.EqualTo(ClientStage.Connecting));
            Assert.That(ClientStageRule.Of(true, false, RoomPhase.Waiting), Is.EqualTo(ClientStage.World));
            Assert.That(ClientStageRule.Of(true, true, RoomPhase.Waiting), Is.EqualTo(ClientStage.Starting));
            Assert.That(ClientStageRule.Of(true, true, RoomPhase.Running), Is.EqualTo(ClientStage.Done));
        }

        [Test]
        public void ARunningPhaseWithoutTheWorldIsNotDone()
        {
            // A stale phase from before the connection must not lift the curtain.
            Assert.That(ClientStageRule.Of(true, false, RoomPhase.Running), Is.EqualTo(ClientStage.World));
        }

        [Test]
        public void ProgressOnlyGrowsAndEndsFull()
        {
            var last = 0.5f;
            foreach (var stage in new[] { ClientStage.Connecting, ClientStage.World, ClientStage.Starting, ClientStage.Done })
            {
                var progress = ClientStageRule.Progress(stage);
                Assert.That(progress, Is.GreaterThan(last));
                last = progress;
            }

            Assert.That(last, Is.EqualTo(1f));
        }

        [Test]
        public void EveryStageBeforeDoneHasItsOwnLine()
        {
            Assert.That(ClientStageRule.TextKey(ClientStage.Connecting), Is.EqualTo(UiText.LOADING_CONNECTING));
            Assert.That(ClientStageRule.TextKey(ClientStage.World), Is.EqualTo(UiText.LOADING_WORLD));
            Assert.That(ClientStageRule.TextKey(ClientStage.Starting), Is.EqualTo(UiText.LOADING_STARTING));
        }
    }
}
