using HaulHop.Crane;
using HaulHop.Vehicles;

namespace HaulHop.Network
{
    /// <summary>
    /// What a seat is allowed to do: nothing until the room runs, and nothing while its player has the pause open (the world goes
    /// on; the paused player's vehicle stands with the handbrake on and the crane holds still).
    /// </summary>
    public static class SeatControlRule
    {
        public static VehicleControls Vehicle(bool running, bool paused, in VehicleControls controls) =>
            running && !paused ? controls : VehicleControls.Parked;

        public static CraneControls Crane(bool running, bool paused, in CraneControls controls) =>
            running && !paused ? controls : CraneControls.Idle;
    }
}
