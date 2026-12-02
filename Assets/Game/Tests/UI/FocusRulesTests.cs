using HaulHop.UI;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace HaulHop.Tests.UI
{
    public sealed class FocusRulesTests
    {
        private VisualElement _document;
        private VisualElement _top;
        private VisualElement _hidden;
        private Button _inTop;
        private Button _inHidden;

        [SetUp]
        public void SetUp()
        {
            _document = new VisualElement();
            _top = new VisualElement();
            _hidden = new VisualElement();
            _inTop = new Button();
            _inHidden = new Button();
            _top.Add(_inTop);
            _hidden.Add(_inHidden);
            _document.Add(_top);
            _document.Add(_hidden);
        }

        [Test]
        public void NothingFocused_TakesOver() =>
            Assert.That(FocusRules.NeedsTakeover(null, _top, _document), Is.True);

        [Test]
        public void FocusInsideTheTopPanel_StaysPut() =>
            Assert.That(FocusRules.NeedsTakeover(_inTop, _top, _document), Is.False);

        [Test]
        public void FocusOnAHiddenScreenOfTheDocument_TakesOver() =>
            Assert.That(FocusRules.NeedsTakeover(_inHidden, _top, _document), Is.True);

        [Test]
        public void FocusOutsideTheDocument_IsLeftAlone()
        {
            // A dropdown's popup list lives beside the document, not in it.
            var popupItem = new Label();
            new VisualElement().Add(popupItem);

            Assert.That(FocusRules.NeedsTakeover(popupItem, _top, _document), Is.False);
        }

        [Test]
        public void NoPanelOpen_NeverTakesOver() =>
            Assert.That(FocusRules.NeedsTakeover(null, null, _document), Is.False);

        [Test]
        public void RememberedControlInsideThePanel_IsRestored()
        {
            var fallback = new Button();

            Assert.That(FocusRules.Restore(_inTop, _top, fallback), Is.SameAs(_inTop));
        }

        [Test]
        public void RememberedControlOutsideThePanel_FallsBack()
        {
            var fallback = new Button();

            Assert.That(FocusRules.Restore(_inHidden, _top, fallback), Is.SameAs(fallback));
        }

        [Test]
        public void RememberedControlThatIsDisabled_FallsBack()
        {
            var fallback = new Button();
            _inTop.SetEnabled(false);

            Assert.That(FocusRules.Restore(_inTop, _top, fallback), Is.SameAs(fallback));
        }

        [Test]
        public void NothingRemembered_FallsBack()
        {
            var fallback = new Button();

            Assert.That(FocusRules.Restore(null, _top, fallback), Is.SameAs(fallback));
        }
    }
}
