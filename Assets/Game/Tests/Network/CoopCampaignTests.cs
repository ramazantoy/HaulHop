using AF.Save;
using HaulHop.Network;
using Newtonsoft.Json;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class CoopCampaignTests
    {
        private CoopCampaign _campaign;

        [SetUp]
        public void Setup() => _campaign = new CoopCampaign();

        private static CoopCampaignData Capture(CoopCampaign campaign) => (CoopCampaignData)((ISavable)campaign).CaptureData();
        private static void Restore(CoopCampaign campaign, CoopCampaignData data) => ((ISavable)campaign).RestoreData(data);

        [Test]
        public void ItStartsEmpty()
        {
            Assert.That(_campaign.Station, Is.Zero);
            Assert.That(_campaign.Elapsed, Is.Zero);
            Assert.That(_campaign.HasProgress, Is.False);
        }

        [Test]
        public void ItLivesInTheGlobalDocument()
        {
            Assert.That(_campaign.Key, Is.EqualTo("coop.campaign"));
            Assert.That(_campaign.Document, Is.EqualTo(SaveDocument.Global));
        }

        [Test]
        public void AdvanceOnlyGoesForward()
        {
            Assert.That(_campaign.Advance(3, 120f), Is.True);
            Assert.That(_campaign.Advance(2, 200f), Is.False, "an earlier station is ignored");
            Assert.That(_campaign.Advance(3, 250f), Is.False, "the same station keeps its first time");
            Assert.That(_campaign.Station, Is.EqualTo(3));
            Assert.That(_campaign.Elapsed, Is.EqualTo(120f));
            Assert.That(_campaign.HasProgress, Is.True);
        }

        [Test]
        public void ResetForgetsTheProgress()
        {
            _campaign.Advance(2, 90f);
            _campaign.Reset();
            Assert.That(_campaign.HasProgress, Is.False);
            Assert.That(_campaign.Elapsed, Is.Zero);
            Assert.That(_campaign.Advance(1, 10f), Is.True, "a new run can advance again");
        }

        [Test]
        public void ItSurvivesAJsonRoundTrip()
        {
            _campaign.Advance(4, 301.5f);
            var json = JsonConvert.SerializeObject(Capture(_campaign));
            var loaded = new CoopCampaign();
            Restore(loaded, JsonConvert.DeserializeObject<CoopCampaignData>(json));
            Assert.That(loaded.Station, Is.EqualTo(4));
            Assert.That(loaded.Elapsed, Is.EqualTo(301.5f).Within(0.001f));
        }

        [Test]
        public void ABrokenFileIsClamped()
        {
            Restore(_campaign, new CoopCampaignData { station = -2, elapsed = 50f });
            Assert.That(_campaign.Station, Is.Zero);
            Assert.That(_campaign.Elapsed, Is.Zero);

            Restore(_campaign, new CoopCampaignData { station = 2, elapsed = float.NaN });
            Assert.That(_campaign.Station, Is.EqualTo(2));
            Assert.That(_campaign.Elapsed, Is.Zero);

            Restore(_campaign, new CoopCampaignData { station = 2, elapsed = -5f });
            Assert.That(_campaign.Elapsed, Is.Zero);
        }
    }
}
