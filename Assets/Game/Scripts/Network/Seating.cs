namespace HaulHop.Network
{
    /// <summary>Who sits where. The client's seat is <see cref="Seat.None"/> while nobody has joined.</summary>
    public readonly struct Seating
    {
        public readonly Seat Host;
        public readonly Seat Client;

        public Seating(Seat host, Seat client)
        {
            Host = host;
            Client = client;
        }
    }
}
