using System;
using System.Collections.Generic;

namespace HaulHop.Menu
{
    internal enum SettingsTab
    {
        Display,
        Audio,
        General,
    }

    /// <summary>Which tab Left and Right lead to on the settings screen.</summary>
    internal static class SettingsTabRule
    {
        /// <summary>
        /// The tab <paramref name="step"/> places from <paramref name="current"/> among the <paramref name="available"/> ones, in
        /// their order, without wrapping around. A current tab that is not available (no display on this platform) gives the
        /// first available one.
        /// </summary>
        public static SettingsTab Step(IReadOnlyList<SettingsTab> available, SettingsTab current, int step)
        {
            if (available.Count == 0)
                throw new ArgumentException("There is no tab to show.", nameof(available));

            var index = IndexOf(available, current);
            if (index < 0)
                return available[0];
            return available[Math.Max(0, Math.Min(available.Count - 1, index + step))];
        }

        private static int IndexOf(IReadOnlyList<SettingsTab> available, SettingsTab tab)
        {
            for (var i = 0; i < available.Count; i++)
            {
                if (available[i] == tab)
                    return i;
            }

            return -1;
        }
    }
}
