using System.Linq;
using HaulHop.Editor;
using NUnit.Framework;

namespace HaulHop.Tests.UI
{
    public sealed class HardcodedTextValidatorTests
    {
        private const string BOUND = "<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:Button text=\"Quit\"><Bindings>" +
                                     "<UnityEngine.Localization.LocalizedString property=\"text\" table=\"UI\" entry=\"menu.quit\" />" +
                                     "</Bindings></ui:Button></ui:UXML>";

        [Test]
        public void Uxml_BoundText_IsClean() => Assert.That(HardcodedTextValidator.CheckUxml(BOUND), Is.Empty);

        [Test]
        public void Uxml_LiteralWithoutBinding_IsReported()
        {
            var issues = HardcodedTextValidator.CheckUxml("<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:Label name=\"title\" text=\"Settings\" /></ui:UXML>").ToList();
            Assert.That(issues, Has.Count.EqualTo(1));
            StringAssert.Contains("title", issues[0]);
        }

        [Test]
        public void Uxml_EmptyOrSymbolText_IsClean() =>
            Assert.That(HardcodedTextValidator.CheckUxml("<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:Label text=\"\" /><ui:Label text=\"×\" /></ui:UXML>"), Is.Empty);

        [Test]
        public void Code_LiteralAssignedToText_IsReported() =>
            Assert.That(HardcodedTextValidator.CheckCode("label.text = \"Hello\";").Count(), Is.EqualTo(1));

        [Test]
        public void Code_LocalizedOrFormattedOnly_IsClean() =>
            Assert.That(HardcodedTextValidator.CheckCode("a.text = UiText.Get(K); b.text = $\"v{version}\"; c.text = \"\";"), Is.Empty);
    }
}
