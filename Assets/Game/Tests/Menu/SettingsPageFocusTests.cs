using HaulHop.Menu;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace HaulHop.Tests.Menu
{
    public sealed class SettingsPageFocusTests
    {
        [Test]
        public void TheFirstControlIsTheFirstOneThatCanTakeTheFocus()
        {
            var page = new VisualElement();
            var row = new VisualElement();
            var label = new Label("Window mode");
            var dropdown = new DropdownField();
            var toggle = new Toggle();
            row.Add(label);
            row.Add(dropdown);
            page.Add(row);
            page.Add(toggle);

            Assert.That(SettingsPageFocus.FirstControl(page), Is.SameAs(dropdown));
        }

        [Test]
        public void ADisabledControlIsSkipped()
        {
            var page = new VisualElement();
            var disabled = new Slider();
            var enabled = new Slider();
            disabled.SetEnabled(false);
            page.Add(disabled);
            page.Add(enabled);

            Assert.That(SettingsPageFocus.FirstControl(page), Is.SameAs(enabled));
        }

        [Test]
        public void APageWithNothingToFocus_GivesNull()
        {
            var page = new VisualElement();
            page.Add(new Label("Nothing here"));

            Assert.That(SettingsPageFocus.FirstControl(page), Is.Null);
        }
    }
}
