using System.Collections.Generic;
using System.Globalization;
using AF.Settings;
using UnityEngine;

namespace HaulHop.Menu
{
    /// <summary>How the settings screen writes its choices.</summary>
    internal static class SettingsFormat
    {
        /// <summary>The frame rate limits offered; 0 is no limit.</summary>
        public static readonly IReadOnlyList<int> FrameRates = new[] { 0, 30, 60, 120, 144, 240 };

        public static string Resolution(Vector2Int size) => $"{size.x} × {size.y}";

        public static string FrameRate(int limit, string unlimited) =>
            limit == 0 ? unlimited : limit.ToString(CultureInfo.InvariantCulture);

        public static string WindowModeKey(WindowMode mode) => mode switch
        {
            WindowMode.Windowed => UiText.WINDOW_WINDOWED,
            WindowMode.Borderless => UiText.WINDOW_BORDERLESS,
            _ => UiText.WINDOW_EXCLUSIVE,
        };

        /// <summary>The text of a quality level; a level this game has no translation for shows under its project name.</summary>
        public static string Quality(string level) => level switch
        {
            "Low" => UiText.Get(UiText.QUALITY_LOW),
            "Medium" => UiText.Get(UiText.QUALITY_MEDIUM),
            "High" => UiText.Get(UiText.QUALITY_HIGH),
            _ => level,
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
