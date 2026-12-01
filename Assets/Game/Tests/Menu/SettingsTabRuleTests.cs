using System;
using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class SettingsTabRuleTests
    {
        private static readonly SettingsTab[] _all = { SettingsTab.Display, SettingsTab.Audio, SettingsTab.General };
        private static readonly SettingsTab[] _withoutDisplay = { SettingsTab.Audio, SettingsTab.General };

        [Test]
        public void RightGoesToTheNextTab() =>
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.Display, 1), Is.EqualTo(SettingsTab.Audio));

        [Test]
        public void LeftGoesToThePreviousTab() =>
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.General, -1), Is.EqualTo(SettingsTab.Audio));

        [Test]
        public void ItStopsAtTheEndsInsteadOfWrapping()
        {
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.General, 1), Is.EqualTo(SettingsTab.General));
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.Display, -1), Is.EqualTo(SettingsTab.Display));
        }

        [Test]
        public void ATabThatIsNotAvailableIsSkipped() =>
            Assert.That(SettingsTabRule.Step(_withoutDisplay, SettingsTab.Audio, -1), Is.EqualTo(SettingsTab.Audio));

        [Test]
        public void ACurrentTabThatIsNotAvailableGivesTheFirstOne() =>
            Assert.That(SettingsTabRule.Step(_withoutDisplay, SettingsTab.Display, 0), Is.EqualTo(SettingsTab.Audio));

        [Test]
        public void NoTabsIsAnError() =>
            Assert.Throws<ArgumentException>(() => SettingsTabRule.Step(new SettingsTab[0], SettingsTab.Audio, 1));
    }
}
