using AF.Core;
using HaulHop.Course;
using HaulHop.Network;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>The finish of the course: the two plates at its end, found among the course's markers. Both ends find the same two.</summary>
    public sealed class CourseFinishLine : IFinishLine
    {
        private const byte TruckBit = 1;
        private const byte BuggyBit = 2;

        private readonly StationsConfig _config;
        private readonly FinishRule _rule;
        private readonly MechanismPlate _truckView;
        private readonly MechanismPlate _buggyView;
        private readonly SwitchSpec _truck;
        private readonly SwitchSpec _buggy;
        private readonly bool _complete;

        public CourseFinishLine(CourseRoot course, StationsConfig config)
        {
            _config = config;
            _rule = new FinishRule(config.FinishHoldSeconds);
            foreach (var marker in course.GetComponentsInChildren<CourseMarker>(true))
            {
                if (marker.Kind != MarkerKind.FinishTruck && marker.Kind != MarkerKind.FinishBuggy) continue;
                var truck = marker.Kind == MarkerKind.FinishTruck;
                var view = marker.GetComponent<MechanismPlate>();
                var spec = new SwitchSpec(marker.Station, CourseMarkerData.NoLink, marker.transform.position, marker.Radius, truck);
                if (truck) (_truck, _truckView) = (spec, view);
                else (_buggy, _buggyView) = (spec, view);
            }

            _complete = _truckView != null && _buggyView != null;
            if (!_complete) Log.Error("The course has no finish plates for both vehicles: rebuild the course.");
        }

        public byte Plates { get; private set; }

        public bool Step(Vector3 truck, Vector3 buggy, float deltaSeconds)
        {
            if (!_complete) return false;
            var truckOn = PlateRule.Pressed(_truck, truck, _config.PlateMinHeight, _config.PlateMaxHeight);
            var buggyOn = PlateRule.Pressed(_buggy, buggy, _config.PlateMinHeight, _config.PlateMaxHeight);
            Plates = (byte)((truckOn ? TruckBit : 0) | (buggyOn ? BuggyBit : 0));
            Show(Plates);
            return _rule.Step(truckOn, buggyOn, deltaSeconds);
        }

        public void Show(byte plates)
        {
            if (!_complete) return;
            _truckView.Show((plates & TruckBit) != 0);
            _buggyView.Show((plates & BuggyBit) != 0);
        }
    }
}
