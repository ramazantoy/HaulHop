namespace HaulHop.Vehicles
{
    /// <summary>One vehicle's continuous effects: the dust each wheel kicks up and the nitro flame.</summary>
    internal sealed class VehicleParticles
    {
        private readonly VehicleFxView _view;

        public VehicleParticles(VehicleFxView view) => _view = view;

        public void Tick(in VehicleFeel feel)
        {
            for (var wheel = 0; wheel < _view.WheelCount; wheel++) _view.SetDust(wheel, DustRule.Rate(feel, wheel, _view.Config));
            _view.SetFlame(feel.Boosting);
        }
    }
}
