using System;
using AF.Core;
using HaulHop.Crane;
using HaulHop.Vehicles;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>
    /// The host's side: both vehicles and the crane are simulated here, each driven by whoever sits in it, from this
    /// machine's input or from the other player's commands.
    /// </summary>
    internal sealed class NetHostDrive : IDisposable
    {
        /// <summary>A vehicle below this height has fallen off the test ground (m).</summary>
        private const float FallHeight = -20f;

        private readonly NetRoom _room;
        private readonly NetRig _rig;
        private readonly NetLabNetworkManager _manager;
        private readonly IVehicleInput _input;
        private readonly ICraneInput _craneInput;
        private readonly IGameClock _clock;
        private readonly LatencySimulation _latency;
        private readonly CommandInbox _inbox;
        private Seating _seating;
        private bool _listening;

        public NetHostDrive(NetRoom room, NetRig rig, NetLabNetworkManager manager, IVehicleInput input, ICraneInput craneInput,
            IGameClock clock, LatencySimulation latency, NetLabConfig config)
        {
            _room = room;
            _rig = rig;
            _manager = manager;
            _input = input;
            _craneInput = craneInput;
            _clock = clock;
            _latency = latency;
            _inbox = new CommandInbox(config.CommandTimeout);
            _seating = SeatRules.Start(config.HostSeat);
        }

        public Seat Seat => _seating.Host;

        public void Start()
        {
            _listening = true;
            _manager.ClientJoined += OnJoined;
            _manager.ClientLeft += OnLeft;
            _room.CommandReceived += OnCommand;
            _room.ResetRequested += OnResetRequested;
        }

        public void Dispose()
        {
            if (!_listening) return;
            _listening = false;
            _manager.ClientJoined -= OnJoined;
            _manager.ClientLeft -= OnLeft;
            _room.CommandReceived -= OnCommand;
            _room.ResetRequested -= OnResetRequested;
        }

        public void Swap()
        {
            _seating = SeatRules.Swap(_seating);
            // What the client sent was for the vehicle they have just left.
            _inbox.Clear();
        }

        /// <summary>Puts the host's own vehicle back.</summary>
        public void Reset() => PutBack(_seating.Host);

        public void Tick()
        {
            if (!_room.isServer) return;
            var now = _clock.Time;
            var local = _input.Read();
            var localCrane = _craneInput.Read();
            Drive(Seat.Truck, local, now);
            Drive(Seat.Buggy, local, now);
            var crane = _seating.Host == Seat.Truck ? localCrane
                : _seating.Client == Seat.Truck ? _inbox.TakeCrane(now)
                : CraneControls.Idle;
            _rig.Crane.Crane.Operate(crane);
            _room.Publish(_seating, _inbox.Sequence, _latency.latency);
        }

        private void Drive(Seat seat, in VehicleControls local, float now)
        {
            var vehicle = _rig.Of(seat);
            var controls = _seating.Host == seat ? local
                : _seating.Client == seat ? _inbox.TakeVehicle(now)
                : VehicleControls.Parked;
            vehicle.Body.Drive(controls);
            if (vehicle.Body.transform.position.y < FallHeight) PutBack(seat);
        }

        private void PutBack(Seat seat)
        {
            if (!_room.isServer || seat == Seat.None) return;
            _rig.Of(seat).ResetToSpawn();
            if (seat == Seat.Truck) _rig.Crane.TeleportMagnet();
        }

        private void OnJoined()
        {
            _seating = SeatRules.Join(_seating);
            _inbox.Clear();
        }

        private void OnLeft()
        {
            _seating = SeatRules.Leave(_seating);
            _inbox.Clear();
        }

        private void OnCommand(SeatCommand command) => _inbox.Receive(command, _clock.Time);

        private void OnResetRequested() => PutBack(_seating.Client);
    }
}
