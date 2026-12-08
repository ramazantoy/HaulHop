using System.Collections.Generic;

namespace HaulHop.Platform
{
    public static class LobbyRules
    {
        /// <summary>
        /// The owner can start once they hold a vehicle and every other member is ready, with a vehicle of their own. The owner
        /// starting is their own readiness, and a lobby of one can start (the friend then joins the running game by its server
        /// address and takes the other vehicle).
        /// </summary>
        public static bool CanStart(IReadOnlyList<LobbyMember> members, bool isOwner)
        {
            if (!isOwner || members == null || members.Count == 0)
                return false;
            if (members[0].Vehicle == LobbyVehicle.None)
                return false;
            foreach (var member in members)
                if (!member.IsOwner && !member.Ready)
                    return false;
            return members.Count < 2 || VehiclePickRules.BothChosen(members);
        }
    }
}
