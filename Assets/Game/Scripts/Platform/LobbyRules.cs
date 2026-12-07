using System.Collections.Generic;

namespace HaulHop.Platform
{
    public static class LobbyRules
    {
        /// <summary>
        /// The owner can start once every other member is ready. The owner starting is their own readiness, and a lobby of one
        /// can start (the friend then joins the running game by its server address).
        /// </summary>
        public static bool CanStart(IReadOnlyList<LobbyMember> members, bool isOwner)
        {
            if (!isOwner || members == null || members.Count == 0)
                return false;
            foreach (var member in members)
                if (!member.IsOwner && !member.Ready)
                    return false;
            return true;
        }
    }
}
