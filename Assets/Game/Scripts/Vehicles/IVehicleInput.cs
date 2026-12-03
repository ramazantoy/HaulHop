namespace HaulHop.Vehicles
{
    /// <summary>Where a vehicle's controls come from. Read once per frame.</summary>
    public interface IVehicleInput
    {
        VehicleControls Read();
    }
}
