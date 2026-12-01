using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class MenuBackRuleTests
    {
        [Test]
        public void QuitPromptClosesFirst() =>
            Assert.That(MenuBackRule.Decide(quitPromptOpen: true, panelOpen: true), Is.EqualTo(MenuBack.CloseQuitPrompt));

        [Test]
        public void OpenPanelCloses() =>
            Assert.That(MenuBackRule.Decide(quitPromptOpen: false, panelOpen: true), Is.EqualTo(MenuBack.ClosePanel));

        [Test]
        public void NothingOpenAsksToQuit() =>
            Assert.That(MenuBackRule.Decide(quitPromptOpen: false, panelOpen: false), Is.EqualTo(MenuBack.OpenQuitPrompt));
    }
}
