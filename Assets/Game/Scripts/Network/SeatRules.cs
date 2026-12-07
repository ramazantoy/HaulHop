namespace HaulHop.Network
{
    /// <summary>
    /// Two players, two vehicles. The client takes the vehicle the host is not in; with nobody joined its vehicle stays
    /// parked, and the host may change vehicles alone.
    /// </summary>
    public static class SeatRules
    {
        /// <summary>The host alone, in the preferred vehicle (the truck when none is preferred).</summary>
        public static Seating Start(Seat preferred) =>
            new Seating(preferred == Seat.None ? Seat.Truck : preferred, Seat.None);

        public static Seating Join(in Seating seating) => new Seating(seating.Host, Other(seating.Host));

        public static Seating Leave(in Seating seating) => new Seating(seating.Host, Seat.None);

        /// <summary>The host moves to the other vehicle; a client that is there takes the one the host left.</summary>
        public static Seating Swap(in Seating seating)
        {
            var host = Other(seating.Host);
            return new Seating(host, seating.Client == Seat.None ? Seat.None : seating.Host);
        }

        private static Seat Other(Seat seat) => seat == Seat.Truck ? Seat.Buggy : Seat.Truck;
    }
}
