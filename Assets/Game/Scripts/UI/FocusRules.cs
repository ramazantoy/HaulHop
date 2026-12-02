using UnityEngine.UIElements;

namespace HaulHop.UI
{
    /// <summary>Where the focus goes when a panel opens, closes or loses it.</summary>
    internal static class FocusRules
    {
        /// <summary>
        /// What to focus when a panel shows again: <paramref name="remembered"/> if it is still a control inside the panel that can
        /// take the focus, else <paramref name="fallback"/>.
        /// </summary>
        public static Focusable Restore(Focusable remembered, VisualElement panelRoot, Focusable fallback)
        {
            if (remembered is VisualElement element && element.focusable && element.enabledInHierarchy && IsInside(panelRoot, element))
                return remembered;
            return fallback;
        }

        /// <summary>
        /// Whether the open panel should take the focus before a navigation key moves it: nothing is focused, or the focus sits on
        /// a hidden screen of the same document. Focus outside the document (a dropdown's popup) is left alone.
        /// </summary>
        public static bool NeedsTakeover(Focusable focused, VisualElement topRoot, VisualElement documentRoot)
        {
            if (topRoot == null)
                return false;
            if (!(focused is VisualElement element))
                return true;
            return IsInside(documentRoot, element) && !IsInside(topRoot, element);
        }

        /// <summary>True when <paramref name="element"/> is <paramref name="root"/> or below it.</summary>
        internal static bool IsInside(VisualElement root, VisualElement element)
        {
            for (var current = element; current != null; current = current.parent)
            {
                if (current == root)
                    return true;
            }

            return false;
        }
    }
}
