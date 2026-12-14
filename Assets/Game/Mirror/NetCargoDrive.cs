using System.Collections.Generic;
using HaulHop.Cargo;
using HaulHop.Course;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>On the host: puts the cargo at its homes once it is on the network, then brings back what falls.</summary>
    internal sealed class NetCargoDrive : IFixedTickable
    {
        private readonly IReadOnlyList<NetCargo> _cargo;
        private readonly CargoYard _yard;
        private bool _placed;

        public NetCargoDrive(NetCargoRig rig, CourseRoot course, CargoConfig config)
        {
            _cargo = rig.Cargo;
            var markers = new List<CourseMarkerData>();
            foreach (var marker in course.GetComponentsInChildren<CourseMarker>(true))
            {
                markers.Add(new CourseMarkerData(marker.Kind, marker.transform.position, marker.transform.eulerAngles.y, marker.Radius,
                    marker.Size, marker.Station, marker.Link));
            }
            _yard = new CargoYard(CargoHomes.From(markers), _cargo, config.FallDepth);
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
            _yard.Step();
        }
    }
}
