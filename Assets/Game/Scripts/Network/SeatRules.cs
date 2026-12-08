using HaulHop.Platform;

namespace HaulHop.Network
{
    /// <summary>
    /// Two players, two vehicles. The client takes the vehicle the host is not in; with nobody joined its vehicle stays
    /// parked. Who drives which is chosen in the lobby and does not change during the game.
    /// </summary>
    public static class SeatRules
    {
        /// <summary>The host alone, in the preferred vehicle (the truck when none is preferred).</summary>
        public static Seating Start(Seat preferred) =>
            new Seating(preferred == Seat.None ? Seat.Truck : preferred, Seat.None);

        public static Seating Join(in Seating seating) => new Seating(seating.Host, Other(seating.Host));

        public static Seating Leave(in Seating seating) => new Seating(seating.Host, Seat.None);

        /// <summary>The seat of a lobby pick; <see cref="Seat.None"/> for none.</summary>
        public static Seat Of(LobbyVehicle vehicle) =>
            vehicle == LobbyVehicle.Truck ? Seat.Truck : vehicle == LobbyVehicle.Buggy ? Seat.Buggy : Seat.None;

        private static Seat Other(Seat seat) => seat == Seat.Truck ? Seat.Buggy : Seat.Truck;
    }
}
