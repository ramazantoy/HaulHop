using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// Shows and hides one screen of a UXML through USS classes: "screen--hidden" fades it out (Menu.uss), "screen--gone"
    /// takes it out of the layout once the fade is over, so a hidden screen never takes focus.
    /// </summary>
    internal sealed class ScreenView
    {
        private const string HIDDEN = "screen--hidden";
        private const string GONE = "screen--gone";

        /// <summary>The fade's length in Menu.uss (.screen transition-duration).</summary>
        private const long FadeMilliseconds = 180;

        private readonly VisualElement _element;

        public ScreenView(VisualElement element)
        {
            _element = element;
            IsOpen = !element.ClassListContains(HIDDEN);
        }

        public bool IsOpen { get; private set; }

        /// <param name="focus">Focused once the screen is in the layout again.</param>
        public void Show(Focusable focus = null)
        {
            if (IsOpen)
            {
                focus?.Focus();
                return;
            }

            IsOpen = true;
            _element.RemoveFromClassList(GONE);
            // A frame later: the transition does not run on an element that was out of the layout in the same frame.
            _element.schedule.Execute(() =>
            {
                if (!IsOpen)
                    return;
                _element.RemoveFromClassList(HIDDEN);
                focus?.Focus();
            });
        }

        public void Hide()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            _element.AddToClassList(HIDDEN);
            _element.schedule.Execute(() =>
            {
                if (!IsOpen)
                    _element.AddToClassList(GONE);
            }).ExecuteLater(FadeMilliseconds);
        }
    }
}
