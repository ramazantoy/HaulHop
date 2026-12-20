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
        private readonly NetRoom _room;
        private readonly ICoopPause _pause;
        private readonly NetRig _rig;
        private readonly IRespawn _respawn;
        private readonly NetLabNetworkManager _manager;
        private readonly IVehicleInput _input;
        private readonly ICraneInput _craneInput;
        private readonly IGameClock _clock;
        private readonly LatencySimulation _latency;
        private readonly CommandInbox _inbox;
        private readonly IFinishLine _finish;
        private readonly ICoopCampaign _campaign;
        private readonly RunClock _run = new RunClock();
        private Seating _seating;
        private bool _resumed;
        private bool _listening;
        private bool _clientReady;
        private bool _finished;

        public NetHostDrive(NetRoom room, NetRig rig, NetLabNetworkManager manager, IVehicleInput input, ICraneInput craneInput,
            IGameClock clock, LatencySimulation latency, NetLabConfig config, NetSession session, ICoopPause pause, IRespawn respawn,
            IFinishLine finish, ICoopCampaign campaign)
        {
            _campaign = campaign;
            _finish = finish;
            _respawn = respawn;
            _room = room;
            _pause = pause;
            _rig = rig;
            _manager = manager;
            _input = input;
            _craneInput = craneInput;
            _clock = clock;
            _latency = latency;
            _inbox = new CommandInbox(config.CommandTimeout);
            _seating = SeatRules.Start(session.HostSeat != Seat.None ? session.HostSeat : config.HostSeat);
        }

        public Seat Seat => _seating.Host;

        /// <summary>Both players are in the world: until then every vehicle stands still, the host's too.</summary>
        public RoomPhase Phase => _finished ? RoomPhase.Finished : RoomPhaseRule.Of(_seating.Client != Seat.None, _clientReady);

        /// <summary>The run's time so far (s); it stops when the course is finished.</summary>
        public float Elapsed => _run.Elapsed;

        public void Start()
        {
            _listening = true;
            _manager.ClientJoined += OnJoined;
            _manager.ClientLeft += OnLeft;
            _room.CommandReceived += OnCommand;
            _room.ResetRequested += OnResetRequested;
            _room.ClientReady += OnClientReady;
        }

        public void Dispose()
        {
            if (!_listening) return;
            _listening = false;
            _manager.ClientJoined -= OnJoined;
            _manager.ClientLeft -= OnLeft;
            _room.CommandReceived -= OnCommand;
            _room.ResetRequested -= OnResetRequested;
            _room.ClientReady -= OnClientReady;
        }

        /// <summary>Puts the host's own vehicle back.</summary>
        public void Reset() => PutBack(_seating.Host);

        public void Tick()
        {
            if (!_room.isServer) return;
            if (!_resumed)
            {
                _resumed = true;
                ResumeCampaign();
            }
            var now = _clock.Time;
            var running = Phase == RoomPhase.Running;
            _run.Step(Phase, _clock.DeltaTime);
            // Once finished it stays so, even if the other player leaves: the result is theirs to see.
            if (running && _finish.Step(_rig.Of(Seat.Truck).Body.transform.position, _rig.Of(Seat.Buggy).Body.transform.position, _clock.DeltaTime))
            {
                _finished = true;
                running = false;
                // The course is done: the next run starts from the beginning.
                _campaign.Reset();
                _campaign.Save();
            }

            var local = _input.Read();
            var localCrane = _craneInput.Read();
            Drive(Seat.Truck, local, now, running);
            Drive(Seat.Buggy, local, now, running);
            if (!_finished && _campaign.Advance(_respawn.StationsCleared, _run.Elapsed)) _campaign.Save();
            var truckPaused = _seating.Host == Seat.Truck ? _pause.IsOpen : _seating.Client == Seat.Truck && _inbox.Paused;
            var crane = _seating.Host == Seat.Truck ? localCrane
                : _seating.Client == Seat.Truck ? _inbox.TakeCrane(now)
                : CraneControls.Idle;
            crane = SeatControlRule.Crane(running, truckPaused, crane);
            _rig.Crane.Crane.Operate(crane);
            _room.Publish(_seating, _inbox.Sequence, _latency.latency, Phase, _pause.IsOpen, _inbox.Paused, _run.Elapsed, _finish.Plates);
        }

        private void Drive(Seat seat, in VehicleControls local, float now, bool running)
        {
            var vehicle = _rig.Of(seat);
            var paused = _seating.Host == seat ? _pause.IsOpen : _seating.Client == seat && _inbox.Paused;
            var controls = _seating.Host == seat ? local
                : _seating.Client == seat ? _inbox.TakeVehicle(now)
                : VehicleControls.Parked;
            controls = SeatControlRule.Vehicle(running, paused, controls);
            vehicle.Body.Drive(controls);
            var position = vehicle.Body.transform.position;
            _respawn.Watch(seat, position);
            if (_respawn.Fallen(seat, position)) PutBack(seat);
        }

        /// <summary>A saved run: both vehicles go to the entry of the saved station and the clock takes up its time. They wait there until both players are in.</summary>
        private void ResumeCampaign()
        {
            if (!_campaign.HasProgress) return;
            _respawn.Resume(_campaign.Station);
            _run.Resume(_campaign.Elapsed);
            PutBack(Seat.Truck);
            PutBack(Seat.Buggy);
        }

        private void PutBack(Seat seat)
        {
            if (!_room.isServer || seat == Seat.None) return;
            var pose = _respawn.PutBackAt(seat);
            if (pose.HasValue) _rig.Of(seat).PlaceAt(pose.Value);
            else _rig.Of(seat).ResetToSpawn();
            if (seat == Seat.Truck) _rig.Crane.TeleportMagnet();
        }

        private void OnJoined()
        {
            _seating = SeatRules.Join(_seating);
            _clientReady = false;
            _inbox.Clear();
        }

        private void OnLeft()
        {
            _seating = SeatRules.Leave(_seating);
            _clientReady = false;
            _inbox.Clear();
        }

        private void OnClientReady() => _clientReady = true;

        private void OnCommand(SeatCommand command) => _inbox.Receive(command, _clock.Time);

        private void OnResetRequested() => PutBack(_seating.Client);
    }
}
