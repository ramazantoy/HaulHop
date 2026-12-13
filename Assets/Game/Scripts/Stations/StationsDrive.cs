using System.Collections.Generic;
using AF.Core;
using HaulHop.Course;
using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// Works the course's mechanisms. On the host it reads where the vehicles are, works out which plates are held and moves
    /// the gates; the result is a short byte array (<see cref="StationsPacking"/>). On a client it reads that array and shows it:
    /// the plates light up and the gates follow. The mechanisms are the course's own markers, so both ends find them in the same
    /// order and a number names one.
    /// </summary>
    public sealed class StationsDrive
    {
        /// <summary>A client's gate catches up with the host's this much faster than the host's moves, so it is never behind for long.</summary>
        private const float CatchUp = 2f;

        /// <summary>A gate open more than this has left shut.</summary>
        private const float DoorMoving = 0.01f;

        private readonly StationsConfig _config;
        private readonly MechanismGraph _graph;
        private readonly ISwitchView[] _plates;
        private readonly MechanismLift[] _doors;
        private readonly LeverRule[] _levers;
        private readonly Transform _truck;
        private readonly Transform _buggy;
        private readonly SwitchHold[] _holds;
        private readonly bool[] _on;
        private readonly float[] _open;
        private readonly byte[] _data;
        private float _rideMin = float.NaN;
        private float _rideMax = float.NaN;
        private float _plateSeenAt;
        private bool _timing;
        private bool _anyPressed;

        /// <summary>The roster has to hold the truck first and the buggy second.</summary>
        public StationsDrive(CourseRoot course, VehicleRoster vehicles, StationsConfig config)
        {
            _config = config;
            _truck = vehicles.All[0].transform;
            _buggy = vehicles.All[1].transform;

            var markers = new List<CourseMarkerData>();
            var plates = new List<ISwitchView>();
            var doors = new List<MechanismLift>();
            foreach (var marker in course.GetComponentsInChildren<CourseMarker>(true))
            {
                if (marker.Link == CourseMarkerData.NoLink) continue;
                var data = new CourseMarkerData(marker.Kind, marker.transform.position, marker.transform.eulerAngles.y, marker.Radius,
                    marker.Size, marker.Station, marker.Link);
                switch (marker.Kind)
                {
                    case MarkerKind.PlateTruck:
                    case MarkerKind.PlateBuggy:
                        if (!Take<MechanismPlate, ISwitchView>(marker, plates)) continue;
                        break;
                    case MarkerKind.Lever:
                        if (!Take<MechanismLever, ISwitchView>(marker, plates)) continue;
                        break;
                    case MarkerKind.Gate:
                    case MarkerKind.Elevator:
                        if (!Take(marker, doors)) continue;
                        break;
                    default: continue;
                }
                markers.Add(data);
            }

            _graph = MechanismGraph.From(markers);
            _plates = plates.ToArray();
            _doors = doors.ToArray();
            _holds = new SwitchHold[_plates.Length];
            _levers = new LeverRule[_plates.Length];
            foreach (var plate in _plates)
            {
                if (plate is MechanismLever lever) lever.Setup(config.LeverAngle, config.LeverSwingSeconds);
            }
            _on = new bool[_plates.Length];
            _open = new float[_doors.Length];
            _data = new byte[StationsPacking.Size(_plates.Length, _doors.Length)];
            if (!_graph.IsComplete()) Log.Error("A plate or a gate of the course has nothing to work with: check the markers' links.");
        }

        public int SwitchCount => _on.Length;
        public int MoverCount => _open.Length;

        public bool IsOn(int switchIndex) => _on[switchIndex];

        public float Open(int moverIndex) => _open[moverIndex];

        /// <summary>The state to send to the other player, as the last <see cref="Step"/> left it.</summary>
        public byte[] Data => _data;

        /// <summary>
        /// On a client: how long the gate took to start moving after a vehicle was seen on a plate (s), as the player saw both; negative
        /// until measured.
        /// </summary>
        public float DoorDelaySeconds { get; private set; } = -1f;

        /// <summary>On the host, once per physics step.</summary>
        public void Step(float now, float deltaTime)
        {
            for (var i = 0; i < _on.Length; i++)
            {
                var plate = _graph.Switches[i];
                var vehicle = (plate.Truck ? _truck : _buggy).position;
                var pressed = PlateRule.Pressed(plate, vehicle, _config.PlateMinHeight, _config.PlateMaxHeight);
                _on[i] = plate.Latching ? _levers[i].Step(pressed, now, _config.HoldSeconds) : _holds[i].Step(pressed, now, _config.HoldSeconds);
                _plates[i].Show(_on[i]);
            }
            for (var i = 0; i < _open.Length; i++)
            {
                var wanted = _graph.Wanted(i, _on);
                var lift = _doors[i].TravelOr(_config.GateLift);
                var blocked = !wanted && _doors[i].IsBlocked(lift, _config.GateClearance);
                _open[i] = MoverRule.Step(_open[i], wanted, blocked, deltaTime, TravelSeconds(i));
                _doors[i].SetOpen(_open[i], lift);
            }
            StationsPacking.Write(_data, _on, _open);
            MeasureRide();
        }

        /// <summary>On a client, every frame: shows what the host sent. Until it has sent something the mechanisms stay as built.</summary>
        public void View(byte[] state, float deltaTime)
        {
            if (state == null || state.Length != _data.Length) return;
            for (var i = 0; i < _on.Length; i++)
            {
                _on[i] = StationsPacking.SwitchOn(state, i);
                _plates[i].Show(_on[i]);
            }
            var wasShut = true;
            for (var i = 0; i < _open.Length; i++) wasShut &= _open[i] <= DoorMoving || _doors[i].Carries;
            for (var i = 0; i < _open.Length; i++)
            {
                var step = deltaTime / Mathf.Max(0.01f, TravelSeconds(i)) * CatchUp;
                _open[i] = Mathf.MoveTowards(_open[i], StationsPacking.MoverOpen(state, _on.Length, i), step);
                // An elevator's platform is placed by the network, with the vehicles, so that both are drawn from the same moment.
                if (!_doors[i].Carries) _doors[i].SetOpen(_open[i], _doors[i].TravelOr(_config.GateLift));
            }
            Measure(wasShut);
            MeasureRide();
        }

        /// <summary>Times from a vehicle on a plate to the gates leaving shut, as this machine draws them.</summary>
        private void Measure(bool wasShut)
        {
            var pressed = false;
            for (var i = 0; i < _on.Length && !pressed; i++)
            {
                var plate = _graph.Switches[i];
                pressed = PlateRule.Pressed(plate, (plate.Truck ? _truck : _buggy).position, _config.PlateMinHeight, _config.PlateMaxHeight);
            }
            var now = Time.realtimeSinceStartup;
            if (pressed && !_anyPressed && wasShut)
            {
                _plateSeenAt = now;
                _timing = true;
            }
            _anyPressed = pressed;
            if (!_timing) return;
            for (var i = 0; i < _open.Length; i++)
            {
                if (_open[i] <= DoorMoving || _doors[i].Carries) continue;
                DoorDelaySeconds = now - _plateSeenAt;
                _timing = false;
                return;
            }
        }

        /// <summary>
        /// Lowest and highest the truck's origin has been above an elevator's platform (m) while the truck rode one that was moving, as
        /// this machine draws both; NaN before it has. A truck that bounces or sinks into the platform shows as a spread.
        /// </summary>
        public float RideMin => _rideMin;

        public float RideMax => _rideMax;

        private void MeasureRide()
        {
            for (var i = 0; i < _doors.Length; i++)
            {
                var lift = _doors[i];
                if (!lift.Carries || _open[i] <= DoorMoving || _open[i] >= 1f - DoorMoving) continue;
                var local = lift.transform.InverseTransformPoint(_truck.position);
                if (Mathf.Abs(local.x) > lift.Size.x * 0.5f || Mathf.Abs(local.z) > lift.Size.z * 0.5f) continue;
                var above = _truck.position.y - lift.Body.position.y;
                _rideMin = float.IsNaN(_rideMin) ? above : Mathf.Min(_rideMin, above);
                _rideMax = float.IsNaN(_rideMax) ? above : Mathf.Max(_rideMax, above);
            }
        }

        /// <summary>The elevators' platforms in order, for the network to move on a client.</summary>
        public IReadOnlyList<MechanismLift> Lifts => _doors;

        private float TravelSeconds(int mover) => _graph.Movers[mover].Elevator ? _config.ElevatorTravelSeconds : _config.GateTravelSeconds;

        private static bool Take<T>(CourseMarker marker, List<T> into) where T : Component =>
            Take<T, T>(marker, into);

        private static bool Take<TPart, TItem>(CourseMarker marker, List<TItem> into) where TPart : Component, TItem
        {
            var part = marker.GetComponent<TPart>();
            if (part == null)
            {
                Log.Error($"The course's {marker.Kind} in station {marker.Station} has no {typeof(TPart).Name}: rebuild the course.");
                return false;
            }
            into.Add(part);
            return true;
        }
    }
}
