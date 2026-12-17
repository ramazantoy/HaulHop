using HaulHop.Menu;

namespace HaulHop.Network
{
    /// <summary>Where a joining player is between the scene opening and the game starting.</summary>
    public enum ClientStage
    {
        Connecting,
        FindingRoute,
        World,
        Starting,
        Done,
    }

    public static class ClientStageRule
    {
        /// <param name="linked">The connection to the host is up.</param>
        /// <param name="findingRoute">The store's network layer is still looking for a path to the host (Steam).</param>
        /// <param name="worldHere">The host's world has arrived on this machine.</param>
        public static ClientStage Of(bool linked, bool worldHere, RoomPhase phase, bool findingRoute = false)
        {
            if (!linked)
                return findingRoute ? ClientStage.FindingRoute : ClientStage.Connecting;
            if (!worldHere)
                return ClientStage.World;
            // A game that has already finished is not waited for either.
            return phase != RoomPhase.Waiting ? ClientStage.Done : ClientStage.Starting;
        }

        /// <summary>The loading screen's line for the stage (an entry of the UI string table).</summary>
        public static string TextKey(ClientStage stage) =>
            stage == ClientStage.Connecting ? UiText.LOADING_CONNECTING
            : stage == ClientStage.FindingRoute ? UiText.LOADING_ROUTE
            : stage == ClientStage.World ? UiText.LOADING_WORLD
            : UiText.LOADING_STARTING;

        /// <summary>The loading bar's value: the scene itself fills the first half.</summary>
        public static float Progress(ClientStage stage)
        {
            switch (stage)
            {
                case ClientStage.Connecting: return 0.55f;
                case ClientStage.FindingRoute: return 0.65f;
                case ClientStage.World: return 0.75f;
                case ClientStage.Starting: return 0.92f;
                default: return 1f;
            }
        }
    }
}
