using System;
using AF.Core;
using AF.Input;
using HaulHop.Crane;
using HaulHop.Vehicles;
using MessagePipe;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.VehicleLab
{
    /// <summary>
    /// Runs the vehicle lab: the player drives one vehicle while the other stays parked, switches vehicle, and puts a vehicle
    /// back at its start. A vehicle that falls off the lab goes back by itself.
    /// </summary>
    internal sealed class VehicleLab : IStartable, ITickable, IDisposable
    {
        private const string SWITCH_VEHICLE = "Gameplay/SwitchVehicle";
        private const string RESET_VEHICLE = "Gameplay/ResetVehicle";

        /// <summary>A vehicle below this height (m) has fallen off the lab.</summary>
        private const float FallHeight = -30f;

        private readonly VehicleRoster _vehicles;
        private readonly IVehicleInput _input;
        private readonly TruckCrane _crane;
        private readonly ICraneInput _craneInput;
        private readonly ChaseCamera _camera;
        private readonly IInputModeService _modes;
        private readonly InputAction _switchVehicle;
        private readonly InputAction _resetVehicle;
        private IDisposable _subscriptions;
        private IDisposable _mode;

        public VehicleLab(VehicleRoster vehicles, IVehicleInput input, TruckCrane crane, ICraneInput craneInput, ChaseCamera camera,
            InputActionAsset actions, IInputModeService modes)
        {
            _vehicles = vehicles;
            _input = input;
            _crane = crane;
            _craneInput = craneInput;
            _camera = camera;
            _modes = modes;
            _switchVehicle = actions.FindAction(SWITCH_VEHICLE, throwIfNotFound: true);
            _resetVehicle = actions.FindAction(RESET_VEHICLE, throwIfNotFound: true);
        }

        public void Start()
        {
            _mode = _modes.Request(InputModes.Drive);
            var bag = DisposableBag.CreateBuilder();
            _switchVehicle.Subscribe(_ => _camera.Follow(_vehicles.Next())).AddTo(bag);
            _resetVehicle.Subscribe(_ => _vehicles.Active.ResetToSpawn()).AddTo(bag);
            _subscriptions = bag.Build();
            _camera.Follow(_vehicles.Active);
        }

        public void Tick()
        {
            var controls = _input.Read();
            _crane.Operate(_vehicles.Active.gameObject == _crane.gameObject ? _craneInput.Read() : CraneControls.Idle);
            foreach (var vehicle in _vehicles.All)
            {
                vehicle.Drive(vehicle == _vehicles.Active ? controls : VehicleControls.Parked);
                if (vehicle.transform.position.y < FallHeight) vehicle.ResetToSpawn();
            }
        }

        public void Dispose()
        {
            _subscriptions?.Dispose();
            _mode?.Dispose();
        }
    }
}
