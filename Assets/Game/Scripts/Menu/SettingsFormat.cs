using System.Globalization;
using AF.Settings;
using UnityEngine;

namespace HaulHop.Menu
{
    /// <summary>How the settings screen writes its choices.</summary>
    internal static class SettingsFormat
    {
        public static string Resolution(Vector2Int size) => $"{size.x} × {size.y}";

        public static string WindowModeKey(WindowMode mode) => mode switch
        {
            WindowMode.Windowed => UiText.WINDOW_WINDOWED,
            WindowMode.Borderless => UiText.WINDOW_BORDERLESS,
            _ => UiText.WINDOW_EXCLUSIVE,
        };

        /// <summary>A language in its own name, starting with a capital letter in its own casing rules ("Türkçe", "English").</summary>
        public static string Language(CultureInfo culture, string fallback)
        {
            var name = culture?.NativeName;
            if (string.IsNullOrEmpty(name))
                return fallback;
            return char.ToUpper(name[0], culture) + name.Substring(1);
        }
    }
}
