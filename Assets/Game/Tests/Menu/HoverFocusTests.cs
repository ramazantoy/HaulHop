using HaulHop.Menu;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace HaulHop.Tests.Menu
{
    public sealed class HoverFocusTests
    {
        [Test]
        public void TextInsideAButtonFocusesTheButton()
        {
            var root = new VisualElement();
            var button = new Button();
            var inner = new Label();
            button.Add(inner);
            root.Add(button);

            Assert.That(HoverFocus.FocusTarget(inner), Is.SameAs(button));
        }

        [Test]
        public void AControlIsItsOwnTarget()
        {
            var slider = new Slider();
            new VisualElement().Add(slider);

            Assert.That(HoverFocus.FocusTarget(slider), Is.SameAs(slider));
        }

        [Test]
        public void ADisabledButtonIsNotFocused()
        {
            var root = new VisualElement();
            var button = new Button();
            root.Add(button);
            button.SetEnabled(false);

            Assert.That(HoverFocus.FocusTarget(button), Is.Null);
        }

        [Test]
        public void ChildrenOfADisabledGroupAreNotFocused()
        {
            var group = new VisualElement();
            var button = new Button();
            group.Add(button);
            group.SetEnabled(false);

            Assert.That(HoverFocus.FocusTarget(button), Is.Null);
        }

        [Test]
        public void TextInAScrollViewIsNotAControl()
        {
            // Focusable on purpose: some scroll view modes take the focus, and hovering text must not pull it from a dropdown.
            var scroll = new ScrollView { focusable = true };
            var label = new Label();
            scroll.Add(label);

            Assert.That(HoverFocus.FocusTarget(label), Is.Null);
        }

        [Test]
        public void ADropdownInsideAScrollViewIsStillFocused()
        {
            var scroll = new ScrollView();
            var dropdown = new DropdownField();
            scroll.Add(dropdown);

            Assert.That(HoverFocus.FocusTarget(dropdown), Is.SameAs(dropdown));
        }

        [Test]
        public void NothingUnderThePointerGivesNoTarget() => Assert.That(HoverFocus.FocusTarget(null), Is.Null);
    }
}
