using System.Collections.Generic;
using HaulHop.Course;

namespace HaulHop.Stations
{
    /// <summary>
    /// The course's mechanisms as the layout lists them: the plates that work something and the parts that move. The order is
    /// the order of the layout's markers, so both machines of a co-op session number them alike and a number is all they need to
    /// send to name one. A plate and a gate belong together when they are in the same station and share a link.
    /// </summary>
    public sealed class MechanismGraph
    {
        private readonly List<SwitchSpec> _switches = new List<SwitchSpec>();
        private readonly List<MoverSpec> _movers = new List<MoverSpec>();

        private MechanismGraph()
        {
        }

        public IReadOnlyList<SwitchSpec> Switches => _switches;

        public IReadOnlyList<MoverSpec> Movers => _movers;

        public static MechanismGraph From(IReadOnlyList<CourseMarkerData> markers)
        {
            var graph = new MechanismGraph();
            foreach (var marker in markers)
            {
                if (marker.Link == CourseMarkerData.NoLink) continue;
                switch (marker.Kind)
                {
                    case MarkerKind.PlateTruck:
                    case MarkerKind.PlateBuggy:
                        graph._switches.Add(new SwitchSpec(marker.Station, marker.Link, marker.Position, marker.Radius,
                            marker.Kind == MarkerKind.PlateTruck));
                        break;
                    case MarkerKind.Lever:
                        graph._switches.Add(new SwitchSpec(marker.Station, marker.Link, marker.Position, marker.Radius, false, true));
                        break;
                    case MarkerKind.Gate:
                    case MarkerKind.Elevator:
                        graph._movers.Add(new MoverSpec(marker.Station, marker.Link, marker.Position, marker.Yaw, marker.Size,
                            marker.Kind == MarkerKind.Elevator));
                        break;
                }
            }
            return graph;
        }

        /// <summary>Whether one of the mover's switches is on, given which of all the switches are.</summary>
        public bool Wanted(int mover, IReadOnlyList<bool> switchesOn)
        {
            var target = _movers[mover];
            for (var i = 0; i < _switches.Count; i++)
            {
                if (switchesOn[i] && _switches[i].Station == target.Station && _switches[i].Link == target.Link) return true;
            }
            return false;
        }

        /// <summary>Every mover has a switch and every switch a mover, so no plate works nothing and no gate stays shut for good.</summary>
        public bool IsComplete()
        {
            foreach (var plate in _switches)
            {
                if (!HasMover(plate)) return false;
            }
            foreach (var mover in _movers)
            {
                if (!HasSwitch(mover)) return false;
            }
            return true;
        }

        private bool HasMover(SwitchSpec plate)
        {
            foreach (var mover in _movers)
            {
                if (mover.Station == plate.Station && mover.Link == plate.Link) return true;
            }
            return false;
        }

        private bool HasSwitch(MoverSpec mover)
        {
            foreach (var plate in _switches)
            {
                if (mover.Station == plate.Station && mover.Link == plate.Link) return true;
            }
            return false;
        }
    }
}
