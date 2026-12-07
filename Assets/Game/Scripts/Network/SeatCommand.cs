namespace HaulHop.Network
{
    /// <summary>
    /// What one player asks of their seat, as it travels: axes as signed bytes, held buttons as flags, pressed buttons as
    /// counts. The fields are public and mutable so the network layer can serialize them.
    /// </summary>
    public struct SeatCommand
    {
        public ushort Sequence;
        public sbyte Throttle;
        public sbyte Steer;
        public sbyte Yaw;
        public sbyte Boom;
        public sbyte Winch;
        public byte Held;
        public byte JumpCount;
        public byte MagnetCount;
    }
}
