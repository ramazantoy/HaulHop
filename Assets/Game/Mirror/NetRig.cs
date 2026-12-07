namespace HaulHop.Network
{
    /// <summary>The trial's two vehicles and the crane, by seat.</summary>
    internal sealed class NetRig
    {
        public readonly NetVehicle Truck;
        public readonly NetVehicle Buggy;
        public readonly NetCrane Crane;

        public NetRig(NetVehicle truck, NetVehicle buggy, NetCrane crane)
        {
            Truck = truck;
            Buggy = buggy;
            Crane = crane;
        }

        public NetVehicle Of(Seat seat) => seat == Seat.Buggy ? Buggy : Truck;
    }
}
