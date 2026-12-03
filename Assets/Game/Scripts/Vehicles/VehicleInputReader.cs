using UnityEngine.InputSystem;

namespace HaulHop.Vehicles
{
    /// <summary>Reads the vehicle controls from the Gameplay map.</summary>
    public sealed class VehicleInputReader : IVehicleInput
    {
        private const string THROTTLE = "Gameplay/Throttle";
        private const string STEER = "Gameplay/Steer";
        private const string HANDBRAKE = "Gameplay/Handbrake";
        private const string JUMP = "Gameplay/Jump";
        private const string NITRO = "Gameplay/Nitro";

        private readonly InputAction _throttle;
        private readonly InputAction _steer;
        private readonly InputAction _handbrake;
        private readonly InputAction _jump;
        private readonly InputAction _nitro;

        public VehicleInputReader(InputActionAsset actions)
        {
            _throttle = actions.FindAction(THROTTLE, throwIfNotFound: true);
            _steer = actions.FindAction(STEER, throwIfNotFound: true);
            _handbrake = actions.FindAction(HANDBRAKE, throwIfNotFound: true);
            _jump = actions.FindAction(JUMP, throwIfNotFound: true);
            _nitro = actions.FindAction(NITRO, throwIfNotFound: true);
        }

        public VehicleControls Read() => new VehicleControls(
            _throttle.ReadValue<float>(),
            _steer.ReadValue<float>(),
            _handbrake.IsPressed(),
            _jump.WasPressedThisFrame(),
            _nitro.IsPressed());
    }
}
