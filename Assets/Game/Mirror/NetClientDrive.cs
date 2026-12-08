using AF.Core;
using HaulHop.Crane;
using HaulHop.Vehicles;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>The client's side: nothing is simulated; this machine's input is sent to the host.</summary>
    internal sealed class NetClientDrive
    {
        private readonly NetRoom _room;
        private readonly ICoopPause _pause;
        private readonly IVehicleInput _input;
        private readonly ICraneInput _craneInput;
        private readonly IGameClock _clock;
        private readonly LatencySimulation _latency;
        private bool _readySent;
        private ushort _sequence;
        private byte _jumps;
        private byte _magnets;

        public NetClientDrive(NetRoom room, IVehicleInput input, ICraneInput craneInput, IGameClock clock, LatencySimulation latency, ICoopPause pause)
        {
            _pause = pause;
            _room = room;
            _input = input;
            _craneInput = craneInput;
            _clock = clock;
            _latency = latency;
        }

        /// <summary>From sending a command to hearing that the host has it.</summary>
        public LatencyProbe Probe { get; } = new LatencyProbe();

        // The room's identity is only set once the host's spawn message has opened the scene object.
        public bool Connected => NetworkClient.ready && _room.netIdentity != null && _room.isClient;

        public void Tick()
        {
            if (!Connected)
            {
                _readySent = false;
                return;
            }

            // The world is here: tell the host, once per connection.
            if (!_readySent)
            {
                _readySent = true;
                _room.ReportReady();
            }

            var now = _clock.Time;
            // The host sets the simulated delay; both directions get the same.
            _latency.latency = _room.Latency;
            Probe.Applied(_room.AppliedSequence, now);

            var vehicle = _input.Read();
            var crane = _craneInput.Read();
            if (_room.Seating.Client != Seat.Truck) crane = CraneControls.Idle;
            if (vehicle.Jump) _jumps = PressCounter.Press(_jumps);
            if (crane.ToggleMagnet) _magnets = PressCounter.Press(_magnets);

            _sequence = unchecked((ushort)(_sequence + 1));
            Probe.Sent(_sequence, now);
            _room.Send(ControlPacking.Pack(_sequence, vehicle, crane, _jumps, _magnets, _pause.IsOpen));
        }

        public void Reset()
        {
            if (Connected) _room.RequestReset();
        }
    }
}
