using HaulHop.Vehicles;

namespace HaulHop.Tests.Vehicles
{
    /// <summary>A <see cref="VehicleFeel"/> for a test, with only the values the test cares about.</summary>
    internal static class FeelFixture
    {
        public static VehicleFeel Feel(float speed = 0f, float throttle = 0f, float rpm = 0f, float skid = 0f, uint grounded = 0b1111u,
            bool boosting = false, float nitro = -1f, bool parked = false, int jumps = 0, int landings = 0, float landingSpeed = 0f,
            int impacts = 0, float impactSpeed = 0f) =>
            new VehicleFeel(speed, throttle, rpm, skid, grounded, boosting, nitro, parked, jumps, landings, landingSpeed, impacts, impactSpeed);
    }
}
