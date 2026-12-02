using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// Where Down from the tab bar and Up from the page lead. The focus ring walks by geometry, and a page's first row can sit beside
    /// its tab instead of below it (the display page: its controls start right of the first tab), which leaves the page unreachable.
    /// </summary>
    internal static class SettingsPageFocus
    {
        /// <summary>The first control of the page that can take the focus, in layout order; null when there is none.</summary>
        public static VisualElement FirstControl(VisualElement page)
        {
            foreach (var element in page.Query<VisualElement>().ToList())
            {
                if (element.focusable && element.enabledInHierarchy)
                    return element;
            }

            return null;
        }
    }
}
