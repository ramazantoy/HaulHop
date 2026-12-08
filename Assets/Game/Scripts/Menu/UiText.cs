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
        public const string QUALITY_LOW = "settings.quality.low";
        public const string QUALITY_MEDIUM = "settings.quality.medium";
        public const string QUALITY_HIGH = "settings.quality.high";
        public const string LOBBY_START = "lobby.start";
        public const string LOBBY_SET_READY = "lobby.set_ready";
        public const string LOBBY_UNSET_READY = "lobby.unset_ready";
        public const string LOBBY_HOST_BADGE = "lobby.host_badge";
        public const string LOBBY_READY_BADGE = "lobby.ready_badge";
        public const string LOBBY_NOT_READY_BADGE = "lobby.not_ready_badge";
        public const string LOBBY_EMPTY_CARD = "lobby.empty_card";
        public const string LOBBY_NO_STEAM = "lobby.no_steam";
        public const string LOBBY_CONNECTING = "lobby.connecting";
        public const string LOBBY_WAITING_HOST = "lobby.waiting_host";
        public const string LOBBY_WAITING_READY = "lobby.waiting_ready";
        public const string LOBBY_JOINING = "lobby.joining";
        public const string FRIENDS_INVITE = "friends.invite";
        public const string FRIENDS_INVITED = "friends.invited";
        public const string FRIENDS_JOIN = "friends.join";

        public static string Get(string key) => LocalizationSettings.StringDatabase.GetLocalizedString(TABLE, key);
    }
}
