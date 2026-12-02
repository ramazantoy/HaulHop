using System;
using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class SettingsTabRuleTests
    {
        private static readonly SettingsTab[] _all = { SettingsTab.General, SettingsTab.Display, SettingsTab.Audio };
        private static readonly SettingsTab[] _withoutDisplay = { SettingsTab.General, SettingsTab.Audio };

        [Test]
        public void RightGoesToTheNextTab() =>
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.General, 1), Is.EqualTo(SettingsTab.Display));

        [Test]
        public void LeftGoesToThePreviousTab() =>
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.Audio, -1), Is.EqualTo(SettingsTab.Display));

        [Test]
        public void ItStopsAtTheEndsInsteadOfWrapping()
        {
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.Audio, 1), Is.EqualTo(SettingsTab.Audio));
            Assert.That(SettingsTabRule.Step(_all, SettingsTab.General, -1), Is.EqualTo(SettingsTab.General));
        }

        [Test]
        public void ATabThatIsNotAvailableIsSkipped() =>
            Assert.That(SettingsTabRule.Step(_withoutDisplay, SettingsTab.General, 1), Is.EqualTo(SettingsTab.Audio));

        [Test]
        public void ACurrentTabThatIsNotAvailableGivesTheFirstOne() =>
            Assert.That(SettingsTabRule.Step(_withoutDisplay, SettingsTab.Display, 0), Is.EqualTo(SettingsTab.General));

        [Test]
        public void NoTabsIsAnError() =>
            Assert.Throws<ArgumentException>(() => SettingsTabRule.Step(new SettingsTab[0], SettingsTab.Audio, 1));
    }
}
