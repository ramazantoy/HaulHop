using System;
using AF.Input;
using HaulHop.Vehicles;
using MessagePipe;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Drives the network trial as host or client: Backspace puts the player's vehicle back,
    /// Esc leaves the session for the menu, and the camera follows whichever vehicle the player sits in.
    /// </summary>
    internal sealed class NetLabDrive : IStartable, ITickable, IDisposable, HaulHop.UI.ISeatSource, HaulHop.UI.IRoomPhaseSource
    {
        private const string RESET_VEHICLE = "Gameplay/ResetVehicle";
        private const string PAUSE = "Gameplay/Pause";

        private readonly NetSession _session;
        private readonly CoopExit _exit;
        private readonly NetHostDrive _host;
        private readonly NetClientDrive _client;
        private readonly NetRoom _room;
        private readonly NetRig _rig;
        private readonly ChaseCamera _chase;
        private readonly IInputModeService _modes;
        private readonly InputAction _resetVehicle;
        private readonly InputAction _pause;
        private VehicleBody _followed;
        private IDisposable _subscriptions;
        private IDisposable _mode;

        public NetLabDrive(NetSession session, CoopExit exit, NetHostDrive host, NetClientDrive client, NetRoom room, NetRig rig,
            ChaseCamera chase, InputActionAsset actions, IInputModeService modes)
        {
            _session = session;
            _exit = exit;
            _host = host;
            _client = client;
            _room = room;
            _rig = rig;
            _chase = chase;
            _modes = modes;
            _resetVehicle = actions.FindAction(RESET_VEHICLE, throwIfNotFound: true);
            _pause = actions.FindAction(PAUSE, throwIfNotFound: true);
        }

        /// <summary>The vehicle this player sits in; <see cref="Seat.None"/> until connected.</summary>
        public Seat Seat => _session.Hosting ? _host.Seat : _client.Connected ? _room.Seating.Client : Seat.None;

        /// <summary>The host decides; the client reads what it published. Waiting until connected.</summary>
        public RoomPhase Phase => _session.Hosting ? _host.Phase : _client.Connected ? _room.Phase : RoomPhase.Waiting;

        public void Start()
        {
            if (_session.Hosting) _host.Start();
            _mode = _modes.Request(InputModes.Drive);
            var bag = DisposableBag.CreateBuilder();
            _resetVehicle.Subscribe(_ => Reset()).AddTo(bag);
            _pause.Subscribe(_ => _exit.ToMenu()).AddTo(bag);
            _subscriptions = bag.Build();
        }

        public void Tick()
        {
            if (_session.Hosting) _host.Tick();
            else _client.Tick();
            if (_session.Lost) _exit.ToMenu();
            Follow();
        }

        public void Dispose()
        {
            _subscriptions?.Dispose();
            _mode?.Dispose();
        }

        private void Follow()
        {
            var seat = Seat;
            if (seat == Seat.None) return;
            var vehicle = _rig.Of(seat).Body;
            // A vehicle sleeps until the network has spawned it.
            if (vehicle == _followed || !vehicle.gameObject.activeInHierarchy) return;
            _followed = vehicle;
            _chase.Follow(vehicle);
        }

        private void Reset()
        {
            if (_session.Hosting) _host.Reset();
            else _client.Reset();
        }
    }
}
