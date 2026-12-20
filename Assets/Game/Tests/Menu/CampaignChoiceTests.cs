using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class CampaignChoiceTests
    {
        [Test]
        public void StartingOverIsOfferedOnlyToTheOwnerWithASavedRun()
        {
            Assert.That(CampaignChoice.ShowFresh(true, true), Is.True);
            Assert.That(CampaignChoice.ShowFresh(true, false), Is.False, "nothing saved");
            Assert.That(CampaignChoice.ShowFresh(false, true), Is.False, "a guest has no save to drop");
        }

        [Test]
        public void TheSavedRunLineWaitsForTheLobby()
        {
            Assert.That(CampaignChoice.ShowProgress(true, true, true), Is.True);
            Assert.That(CampaignChoice.ShowProgress(true, true, false), Is.False);
            Assert.That(CampaignChoice.ShowProgress(false, true, true), Is.False);
        }

        [Test]
        public void TheLineNamesTheStationUnderTheStatus()
        {
            Assert.That(CampaignChoice.WithProgress("Waiting", "Saved: station {0}", 3), Is.EqualTo("Waiting\nSaved: station 3"));
            Assert.That(CampaignChoice.WithProgress("", "Saved: station {0}", 2), Is.EqualTo("Saved: station 2"));
        }
    }
}
