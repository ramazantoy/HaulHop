using UnityEngine.Localization.Settings;

namespace HaulHop.Menu
{
    /// <summary>
    /// Keys of the UI string table for text that code builds (dropdown choices). Static text is bound in the UXML instead.
    /// The UI table is preloaded, so a lookup after the boot returns at once. A test checks each key is in the table.
    /// </summary>
    internal static class UiText
    {
        public const string TABLE = "UI";
        public const string WINDOW_WINDOWED = "settings.window.windowed";
        public const string WINDOW_BORDERLESS = "settings.window.borderless";
        public const string WINDOW_EXCLUSIVE = "settings.window.exclusive";
        public const string FPS_UNLIMITED = "settings.fps.unlimited";

        public static string Get(string key) => LocalizationSettings.StringDatabase.GetLocalizedString(TABLE, key);
    }
}
