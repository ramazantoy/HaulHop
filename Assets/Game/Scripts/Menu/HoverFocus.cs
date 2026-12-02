using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// Moves the focus to the control the mouse moves over, so one highlight (the focus style) serves the mouse and the gamepad:
    /// the gamepad walks the focus, the mouse drags it along. It reacts to movement only, so a resting mouse never takes the focus
    /// back from the gamepad. Attach once on a document root.
    /// </summary>
    internal static class HoverFocus
    {
        // The control the hover itself focused; only that one is released when the pointer leaves, a focus the gamepad set stays.
        private static VisualElement _hoverFocused;

        public static void Attach(VisualElement root)
        {
            root.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            root.RegisterCallback<PointerLeaveEvent>(OnPointerLeave);
        }

        public static void Detach(VisualElement root)
        {
            root.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            root.UnregisterCallback<PointerLeaveEvent>(OnPointerLeave);
            _hoverFocused = null;
        }

        /// <summary>
        /// The control to focus for a pointer over <paramref name="start"/>: the nearest enabled focusable ancestor (or itself), or
        /// null. Scroll views are not controls: hovering the text inside one must not pull the focus off a dropdown.
        /// </summary>
        internal static VisualElement FocusTarget(VisualElement start)
        {
            for (var element = start; element != null; element = element.parent)
            {
                if (element is ScrollView || element is Scroller)
                    return null;
                if (element.focusable && element.enabledInHierarchy)
                    return element;
            }

            return null;
        }

        private static void OnPointerMove(PointerMoveEvent move)
        {
            var target = FocusTarget(move.target as VisualElement);
            if (target == null)
            {
                Release();
                return;
            }

            if (target.panel != null && target.panel.focusController.focusedElement != target)
            {
                target.Focus();
                _hoverFocused = target;
            }
        }

        private static void OnPointerLeave(PointerLeaveEvent leave) => Release();

        private static void Release()
        {
            var element = _hoverFocused;
            _hoverFocused = null;
            if (element?.panel != null && element.panel.focusController.focusedElement == element)
                element.Blur();
        }
    }
}
