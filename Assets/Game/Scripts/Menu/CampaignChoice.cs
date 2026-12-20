namespace HaulHop.Menu
{
    /// <summary>What the lobby offers about a saved run: only the host has one, and only once it is past the start square.</summary>
    internal static class CampaignChoice
    {
        /// <summary>The "start over" button shows for the owner while a saved run exists.</summary>
        public static bool ShowFresh(bool owner, bool hasProgress) => owner && hasProgress;

        /// <summary>The saved-run line shows under the same condition, once the lobby is up.</summary>
        public static bool ShowProgress(bool owner, bool hasProgress, bool inLobby) => inLobby && ShowFresh(owner, hasProgress);

        /// <summary>The text of the saved-run line: the status, then the station the run continues at.</summary>
        public static string WithProgress(string status, string progressFormat, int station) =>
            string.IsNullOrEmpty(status) ? string.Format(progressFormat, station) : status + "\n" + string.Format(progressFormat, station);
    }
}
