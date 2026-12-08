using System.Collections.Generic;

namespace HaulHop.Platform
{
    /// <summary>
    /// Two players, two vehicles, and nobody drives the same one. The lobby owner (the host) wins a clash: the vehicle is theirs
    /// and the guest's pick is dropped. Both sides read the same lobby data, so both reach the same answer without a message.
    /// </summary>
    public static class VehiclePickRules
    {
        /// <summary>The vehicle the other member holds; <see cref="LobbyVehicle.None"/> when alone.</summary>
        public static LobbyVehicle HeldByOther(IReadOnlyList<LobbyMember> members, bool localIsOwner)
        {
            var other = Other(members, localIsOwner);
            return other == null ? LobbyVehicle.None : other.Vehicle;
        }

        /// <summary>A vehicle can be picked unless the other player holds it. Picking none (letting go) always works.</summary>
        public static bool CanPick(IReadOnlyList<LobbyMember> members, bool localIsOwner, LobbyVehicle vehicle) =>
            vehicle == LobbyVehicle.None || HeldByOther(members, localIsOwner) != vehicle;

        /// <summary>
        /// True when the local guest holds the vehicle the owner holds, so the guest must let go. Never true for the owner:
        /// the owner keeps theirs.
        /// </summary>
        public static bool GuestMustYield(IReadOnlyList<LobbyMember> members, bool localIsOwner)
        {
            if (localIsOwner || members == null || members.Count < 2)
                return false;
            var owner = Other(members, false);
            var guest = Other(members, true);
            return owner != null && guest != null && guest.Vehicle != LobbyVehicle.None && guest.Vehicle == owner.Vehicle;
        }

        /// <summary>Both players hold a vehicle and they differ.</summary>
        public static bool BothChosen(IReadOnlyList<LobbyMember> members)
        {
            if (members == null || members.Count < 2)
                return false;
            return members[0].Vehicle != LobbyVehicle.None && members[1].Vehicle != LobbyVehicle.None &&
                   members[0].Vehicle != members[1].Vehicle;
        }

        // The members list has the owner first; "other" is the one that is not the local player.
        private static LobbyMember Other(IReadOnlyList<LobbyMember> members, bool localIsOwner)
        {
            if (members == null || members.Count < 2)
                return null;
            return members[localIsOwner ? 1 : 0];
        }
    }
}
