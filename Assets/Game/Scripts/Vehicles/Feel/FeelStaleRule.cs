using HaulHop.Network;

namespace HaulHop.Vehicles
{
    /// <summary>What a vehicle shown from another machine sounds like while that machine cannot be heard from.</summary>
    public static class FeelStaleRule
    {
        /// <summary>
        /// While the link is not fine the last values would be a lie that never changes: the vehicle idles instead (no throttle, no
        /// skid, no nitro, still). Counts stay as they are; the caller drops the events that would pass once the link is back.
        /// </summary>
        public static VehicleFeel Apply(LinkState link, in VehicleFeel feel) =>
            link == LinkState.Ok ? feel : feel.Idling();

        /// <summary>The link is gone for good: the looping sounds fade out rather than idle on.</summary>
        public static bool Silences(LinkState link) => link == LinkState.Lost || link == LinkState.Failed;
    }
}
