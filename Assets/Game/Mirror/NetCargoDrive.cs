using System.Collections.Generic;
using HaulHop.Cargo;
using HaulHop.Course;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// The course's planks. The host puts them at their homes once they are on the network, brings back what falls and takes
    /// what is let go of near a seat into it. Both machines light the seats' frames from where the planks are, so nothing about
    /// the seats is sent.
    /// </summary>
    internal sealed class NetCargoDrive : IFixedTickable, ITickable
    {
        /// <summary>A plank this close to a seat lies in it (m).</summary>
        private const float SeatedWithin = 0.1f;

        private readonly IReadOnlyList<NetCargo> _cargo;
        private readonly NetRig _rig;
        private readonly CargoConfig _config;
        private readonly CargoYard _yard;
        private readonly List<Pose> _seats;
        private readonly List<PlankSeatView> _views = new List<PlankSeatView>();
        private bool _placed;

        public NetCargoDrive(NetCargoRig rig, NetRig vehicles, CourseRoot course, CargoConfig config)
        {
            _cargo = rig.Cargo;
            _rig = vehicles;
            _config = config;
            var markers = new List<CourseMarkerData>();
            foreach (var marker in course.GetComponentsInChildren<CourseMarker>(true))
            {
                markers.Add(new CourseMarkerData(marker.Kind, marker.transform.position, marker.transform.eulerAngles.y, marker.Radius,
                    marker.Size, marker.Station, marker.Link));
                // In the order of the seats CargoHomes lists.
                if (marker.Kind == MarkerKind.PlankSeat && marker.Link != CourseMarkerData.NoLink)
                {
                    _views.Add(marker.GetComponent<PlankSeatView>());
                }
            }
            _seats = CargoHomes.Seats(markers);
            _yard = new CargoYard(CargoHomes.From(markers), _seats, _cargo, config.FallDepth, config.Capture, config.SlideSpeed);
        }

        public void FixedTick()
        {
            // Mirror spawns a scene's objects together: if the first is up, all are.
            if (_cargo.Count == 0 || !_cargo[0].Hosting) return;
            if (!_placed)
            {
                _yard.PutAllHome();
                _placed = true;
            }
            _yard.Step(Time.fixedDeltaTime);
        }

        public void Tick()
        {
            var load = _rig.Crane.Crane.Load;
            var held = load == null ? null : load.GetComponent<CargoBody>();
            for (var s = 0; s < _views.Count; s++)
            {
                var filled = false;
                foreach (var piece in _cargo)
                {
                    filled |= Vector3.Distance(piece.Body.transform.position, _seats[s].position) < SeatedWithin;
                }
                var ready = held != null && PlankSeatRule.Captures(new Pose(held.transform.position, held.transform.rotation), _seats[s],
                    _config.Capture);
                _views[s].Show(!filled, ready ? _config.ReadyColor : _config.SeatColor);
            }
        }
    }
}
