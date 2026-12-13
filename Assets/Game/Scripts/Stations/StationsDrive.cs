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
        private readonly MechanismPlate[] _plates;
        private readonly MechanismDoor[] _doors;
        private readonly Transform _truck;
        private readonly Transform _buggy;
        private readonly SwitchHold[] _holds;
        private readonly bool[] _on;
        private readonly float[] _open;
        private readonly byte[] _data;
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
            var plates = new List<MechanismPlate>();
            var doors = new List<MechanismDoor>();
            foreach (var marker in course.GetComponentsInChildren<CourseMarker>(true))
            {
                if (marker.Link == CourseMarkerData.NoLink) continue;
                var data = new CourseMarkerData(marker.Kind, marker.transform.position, marker.transform.eulerAngles.y, marker.Radius,
                    marker.Size, marker.Station, marker.Link);
                switch (marker.Kind)
                {
                    case MarkerKind.PlateTruck:
                    case MarkerKind.PlateBuggy:
                        if (!Take(marker, plates)) continue;
                        break;
                    case MarkerKind.Gate:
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
                _on[i] = _holds[i].Step(pressed, now, _config.HoldSeconds);
                _plates[i].Show(_on[i]);
            }
            for (var i = 0; i < _open.Length; i++)
            {
                var wanted = _graph.Wanted(i, _on);
                var blocked = !wanted && _doors[i].IsBlocked(_config.GateLift, _config.GateClearance);
                _open[i] = MoverRule.Step(_open[i], wanted, blocked, deltaTime, _config.GateTravelSeconds);
                _doors[i].SetOpen(_open[i], _config.GateLift);
            }
            StationsPacking.Write(_data, _on, _open);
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
            var step = deltaTime / Mathf.Max(0.01f, _config.GateTravelSeconds) * CatchUp;
            var wasShut = true;
            for (var i = 0; i < _open.Length; i++) wasShut &= _open[i] <= DoorMoving;
            for (var i = 0; i < _open.Length; i++)
            {
                _open[i] = Mathf.MoveTowards(_open[i], StationsPacking.MoverOpen(state, _on.Length, i), step);
                _doors[i].SetOpen(_open[i], _config.GateLift);
            }
            Measure(wasShut);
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
                if (_open[i] <= DoorMoving) continue;
                DoorDelaySeconds = now - _plateSeenAt;
                _timing = false;
                return;
            }
        }

        private static bool Take<T>(CourseMarker marker, List<T> into) where T : Component
        {
            var part = marker.GetComponent<T>();
            if (part == null)
            {
                Log.Error($"The course's {marker.Kind} in station {marker.Station} has no {typeof(T).Name}: rebuild the course.");
                return false;
            }
            into.Add(part);
            return true;
        }
    }
}
