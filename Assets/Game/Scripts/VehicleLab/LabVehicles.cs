using HaulHop.Vehicles;

namespace HaulHop.VehicleLab
{
    /// <summary>The lab's vehicles and which one the player drives.</summary>
    public sealed class LabVehicles
    {
        private readonly VehicleBody[] _all;
        private int _active;

        public LabVehicles(params VehicleBody[] all) => _all = all;

        public VehicleBody Active => _all[_active];
        public VehicleBody[] All => _all;

        /// <summary>Drives the next vehicle; returns it.</summary>
        public VehicleBody Next()
        {
            _active = (_active + 1) % _all.Length;
            return Active;
        }
    }
}
