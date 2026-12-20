using System;
using System.Collections.Generic;

namespace HaulHop.Course
{
    /// <summary>The checks of <see cref="CourseRules"/> that belong to one kind of station.</summary>
    internal static class StationRules
    {
        private const float TunnelBuggyClearance = 0.3f;
        private const float TunnelBuggySideClearance = 0.5f;
        private const float GateTruckClearance = 1f;
        private const float ElevatorLengthClearance = 0.5f;
        private const float MaxRampAngle = 25f;
        private const float PlankLength = 11f;
        private const float PlankReach = 2f;
        private const float LaneClearance = 0.5f;
        private const float SeesawCrateSize = 1.6f;
        private const float SeesawBoardThickness = 0.4f;

        /// <summary>The ramp that stands in for the crane carries only the buggy, so it may be steeper than a road.</summary>
        private const float MaxBuggyRampGrade = 0.25f;

        private const float GradeTolerance = 0.001f;

        internal static void Check(StationSettings station, int index, float halfWidth, Vehicles vehicles, CourseLimits limits,
            List<CourseIssue> issues)
        {
            var context = new Context(index, halfWidth, vehicles, issues);
            switch (station)
            {
                case GateTunnelSettings s: GateTunnel(s, context); break;
                case HighLedgeSettings s: HighLedge(s, limits, context); break;
                case RavineSettings s: Ravine(s, limits, context); break;
                case SeesawSettings s: Seesaw(s, limits, context); break;
                case MineSettings s: Mine(s, limits, context); break;
            }
        }

        private static void HighLedge(HighLedgeSettings s, CourseLimits limits, Context c)
        {
            c.Gate(s.GateWidth, s.GateHeight);
            if (s.GateWidth * 0.5f > c.HalfWidth - s.LedgeWidth) c.Add(CourseIssueKind.ObjectOutsideRoad, "The gate reaches into the ledge.");
            c.Elevator(s.ElevatorWidth, s.ElevatorLength);
            if (s.LedgeWidth < limits.MinLedgeWidth)
            {
                c.Add(CourseIssueKind.LedgeTooNarrow, $"The ledge is {s.LedgeWidth} m wide, at least {limits.MinLedgeWidth} m.");
            }
            c.OnLedge("plate", s.PlateRadius, s.LedgeWidth, Vehicles.Footprint(c.Vehicles.Buggy));
            c.OnLedge("lever", s.LeverRadius, s.LedgeWidth, Vehicles.Footprint(c.Vehicles.Buggy));

            var ordered = s.GateBack < s.LedgeZ && s.BuggyRampZ < s.LedgeZ && s.LedgeZ <= s.PlateZ - s.PlateRadius
                          && s.PlateZ + s.PlateRadius <= s.LedgeRampZ && s.LedgeRampZ < s.CliffZ && s.CliffZ <= s.LeverZ - s.LeverRadius
                          && s.LedgeHeight <= s.CliffHeight;
            if (!ordered)
            {
                c.Add(CourseIssueKind.LedgeOutOfOrder, "Along the station: gate, start of the ledge, plate on it, where it climbs, cliff, lever; the ledge no higher than the cliff.");
                return;
            }
            c.TruckRamp(s.CliffHeight, s.CliffZ - s.GateBack, limits);
            c.BuggyRamp(s.LedgeHeight, s.LedgeZ - s.BuggyRampZ);
            c.BuggyRamp(s.CliffHeight - s.LedgeHeight, s.CliffZ - s.LedgeRampZ);
            if (!s.Working) return;
            if (s.LedgeHeight > limits.MaxCraneLift)
            {
                c.Add(CourseIssueKind.LedgeOutOfCraneReach, $"The ledge is {s.LedgeHeight} m high, the crane sets the buggy down up to {limits.MaxCraneLift} m.");
            }
            if (s.LedgeHeight < limits.MinUnjumpable)
            {
                c.Add(CourseIssueKind.LedgeJumpable, $"The ledge is {s.LedgeHeight} m high, the buggy jumps onto anything under {limits.MinUnjumpable} m.");
            }
        }

        private static void Ravine(RavineSettings s, CourseLimits limits, Context c)
        {
            if (s.GapWidth > limits.MaxJumpGap)
            {
                c.Add(CourseIssueKind.GapTooWide, $"The ravine is {s.GapWidth} m wide, the buggy jumps {limits.MaxJumpGap} m.");
            }
            var landing = s.Length - s.GapEnd;
            if (landing < limits.MinJumpLanding)
            {
                c.Add(CourseIssueKind.LandingTooShort, $"{landing} m of road past the ravine, at least {limits.MinJumpLanding} m.");
            }
            c.Bridged(s.GapWidth - 2f * s.PierLength, s.PlankSize.z);
            if (s.PierWidth < c.Vehicles.Truck.width + GateTruckClearance) c.Add(CourseIssueKind.RoadTooNarrow, "The truck does not fit on the piers.");
            c.Within("pier", s.PierX, s.PierWidth * 0.5f);
            c.Within("plank stack", s.StackX, s.PlankSize.x * 0.5f);
            c.Within("launch lip", s.JumpX, s.LipWidth * 0.5f);
            if (s.JumpX + s.LipWidth * 0.5f > s.PierX - s.PierWidth * 0.5f) c.Add(CourseIssueKind.OpeningsOverlap, "The launch lip lies in the truck's lane.");
            c.Lip(s.LipAngle);
            if (s.LipLength > s.GapZ) c.Add(CourseIssueKind.RampOutsideStation, "The launch lip starts before the station does.");
            if (s.LeverZ - s.LeverRadius < s.GapEnd) c.Add(CourseIssueKind.LedgeOutOfOrder, "The lever must lie past the ravine.");
            c.Plate("lever", s.LeverX, s.LeverRadius, Vehicles.Footprint(c.Vehicles.Buggy));
            if (s.Working) Depot(s, c);
        }

        private static void Depot(RavineSettings s, Context c)
        {
            var truck = c.Vehicles.Truck;
            if (s.GateWidth < truck.width + GateTruckClearance || s.GateHeight < truck.height + GateTruckClearance)
            {
                c.Add(CourseIssueKind.GateTooSmallForTruck, $"The depot's gate is {s.GateWidth} x {s.GateHeight} m.");
            }
            c.Within("depot", s.DepotX, s.DepotWidth * 0.5f + s.DepotWall);
            var near = s.StackZ - s.DepotLength * 0.5f - s.DepotWall;
            var far = s.StackZ + s.DepotLength * 0.5f + s.DepotWall;
            if (near < 0f || far > s.GapZ) c.Add(CourseIssueKind.RampOutsideStation, "The depot does not lie between the entry and the ravine.");
            var left = s.DepotX - s.DepotWidth * 0.5f;
            if (left - s.DepotWall < s.JumpX + s.LipWidth * 0.5f) c.Add(CourseIssueKind.OpeningsOverlap, "The depot stands on the launch lip.");
            var lane = s.StackX - s.PlankSize.x * 0.5f - left;
            var inside = s.StackX + s.PlankSize.x * 0.5f <= s.DepotX + s.DepotWidth * 0.5f && s.DepotLength > s.PlankSize.z;
            if (!inside || lane < truck.width + LaneClearance)
            {
                c.Add(CourseIssueKind.RoadTooNarrow, "No room in the depot for the plank stack and the truck beside it.");
            }
        }

        private static void Seesaw(SeesawSettings s, CourseLimits limits, Context c)
        {
            c.Elevator(s.ElevatorWidth, s.ElevatorLength);
            c.Within("elevator", s.TruckX, s.ElevatorWidth * 0.5f);
            c.Within("seesaw", s.BuggyX, s.SeesawWidth * 0.5f);
            c.Plate("lever", s.LeverX, s.LeverRadius, Vehicles.Footprint(c.Vehicles.Buggy));
            var ordered = s.SeesawZ + s.SeesawLength * 0.5f <= s.CliffZ && s.CliffZ < s.TargetZ && s.TargetZ < s.LeverZ - s.LeverRadius
                          && s.BuggyRampZ < s.CliffZ && s.TruckRampZ < s.CliffZ;
            if (!ordered)
            {
                c.Add(CourseIssueKind.LedgeOutOfOrder, "Along the station: seesaw, cliff, where the buggy lands, lever.");
                return;
            }
            if (s.Working) SeesawCrate(s, limits, c);
            c.TruckRamp(s.CliffHeight, s.CliffZ - s.TruckRampZ, limits);
            c.BuggyRamp(s.CliffHeight, s.CliffZ - s.BuggyRampZ);
        }

        /// <summary>A working seesaw: the crate stands clear of it and the crane can reach the high end.</summary>
        private static void SeesawCrate(SeesawSettings s, CourseLimits limits, Context c)
        {
            c.Within("crate", s.CrateX, SeesawCrateSize * 0.5f);
            if (s.CrateZ + SeesawCrateSize * 0.5f > s.SeesawZ - s.SeesawLength * 0.5f && Math.Abs(s.CrateX - s.BuggyX) < s.SeesawWidth)
            {
                c.Add(CourseIssueKind.OpeningsOverlap, "The crate waits on the seesaw.");
            }
            var highEnd = s.SeesawLength * (float)Math.Sin(s.RestAngle * Math.PI / 180.0) + SeesawBoardThickness;
            if (highEnd > limits.MaxCraneLift)
            {
                c.Add(CourseIssueKind.LedgeOutOfCraneReach, $"The seesaw's high end is {highEnd} m up, the crane reaches {limits.MaxCraneLift} m.");
            }
        }

        private static void Mine(MineSettings s, CourseLimits limits, Context c)
        {
            c.Gate(s.GateWidth, s.GateHeight);
            if (s.GateWidth * 0.5f > c.HalfWidth - s.LedgeWidth) c.Add(CourseIssueKind.ObjectOutsideRoad, "The gate reaches into the ledge.");
            c.Elevator(s.ElevatorWidth, s.ElevatorLength);
            if (s.LedgeWidth < limits.MinLedgeWidth)
            {
                c.Add(CourseIssueKind.LedgeTooNarrow, $"The ledge is {s.LedgeWidth} m wide, at least {limits.MinLedgeWidth} m.");
            }
            if (s.JumpGap > limits.MaxJumpGap)
            {
                c.Add(CourseIssueKind.GapTooWide, $"The gap in the ledge is {s.JumpGap} m, the buggy jumps {limits.MaxJumpGap} m.");
            }
            var landing = s.CliffZ - s.LandingZ;
            if (landing < limits.MinJumpLanding)
            {
                c.Add(CourseIssueKind.LandingTooShort, $"{landing} m of ledge past the gap, at least {limits.MinJumpLanding} m.");
            }
            c.Bridged(s.TrenchWidth, s.PlankSize.z);
            c.Lip(s.LipAngle);
            c.OnLedge("plate", s.PlateRadius, s.LedgeWidth, Vehicles.Footprint(c.Vehicles.Buggy));
            c.OnLedge("lever", s.LeverRadius, s.LedgeWidth, Vehicles.Footprint(c.Vehicles.Buggy));
            c.Plate("truck plate", s.TruckPlateX, s.TruckPlateRadius, Vehicles.Footprint(c.Vehicles.Truck));
            c.Plate("buggy plate", s.BuggyPlateX, s.BuggyPlateRadius, Vehicles.Footprint(c.Vehicles.Buggy));
            c.PlatesApart(s.TruckPlateX, s.TruckPlateRadius, s.BuggyPlateX, s.BuggyPlateRadius);
            c.Within("plank stack", s.StackX, s.PlankSize.x * 0.5f);
            c.Within("planks over the trench", s.SeatX, s.PlankSize.x);
            if (s.SeatX - s.PlankSize.x < -c.HalfWidth + s.LedgeWidth) c.Add(CourseIssueKind.OpeningsOverlap, "The planks lie over the ledge.");
            var half = s.PlankSize.z * 0.5f;
            var ordered = s.GateBack <= s.LedgeZ && s.BuggyRampZ < s.LedgeZ && s.LedgeZ <= s.JumpZ - s.LipLength
                          && s.GateBack <= s.StackZ - half && s.StackZ + half <= s.TrenchZ && s.TrenchEnd <= s.JumpZ
                          && s.LandingZ <= s.PlateZ - s.PlateRadius && s.PlateZ + s.PlateRadius <= s.LedgeRampZ
                          && s.LedgeRampZ < s.CliffZ && s.CliffZ <= s.LeverZ - s.LeverRadius
                          && s.CliffZ <= s.FinishZ - Math.Max(s.TruckPlateRadius, s.BuggyPlateRadius)
                          && s.TrenchEnd <= s.CliffZ - s.ElevatorLength - ElevatorLengthClearance
                          && s.LedgeHeight <= s.CliffHeight;
            if (!ordered)
            {
                c.Add(CourseIssueKind.LedgeOutOfOrder,
                    "Along the station: gate, ledge, lip, gap, plate, where the ledge climbs, cliff, lever and finish plates; the plank stack, trench and elevator on the road between the gate and the cliff.");
                return;
            }
            c.TruckRamp(s.CliffHeight, s.CliffZ - s.GateBack, limits);
            c.BuggyRamp(s.LedgeHeight, s.LedgeZ - s.BuggyRampZ);
            c.BuggyRamp(s.CliffHeight - s.LedgeHeight, s.CliffZ - s.LedgeRampZ);
            if (!s.Working) return;
            if (s.LedgeHeight > limits.MaxCraneLift)
            {
                c.Add(CourseIssueKind.LedgeOutOfCraneReach, $"The ledge is {s.LedgeHeight} m high, the crane sets the buggy down up to {limits.MaxCraneLift} m.");
            }
            if (s.LedgeHeight < limits.MinUnjumpable)
            {
                c.Add(CourseIssueKind.LedgeJumpable, $"The ledge is {s.LedgeHeight} m high, the buggy jumps onto anything under {limits.MinUnjumpable} m.");
            }
        }

        private static void GateTunnel(GateTunnelSettings s, Context c)
        {
            if (s.TunnelHeight >= c.Vehicles.Truck.height)
            {
                c.Add(CourseIssueKind.TunnelFitsTruck, $"Tunnel {s.TunnelHeight} m high, the truck is {c.Vehicles.Truck.height} m: it would fit.");
            }
            if (s.TunnelHeight < c.Vehicles.Buggy.height + TunnelBuggyClearance || s.TunnelWidth < c.Vehicles.Buggy.width + TunnelBuggySideClearance)
            {
                c.Add(CourseIssueKind.TunnelTooSmallForBuggy, "The buggy does not fit through the tunnel.");
            }
            if (s.GateWidth < c.Vehicles.Truck.width + GateTruckClearance || s.GateHeight < c.Vehicles.Truck.height + GateTruckClearance)
            {
                c.Add(CourseIssueKind.GateTooSmallForTruck, "The truck does not fit through the gate.");
            }
            c.Openings(new[] { (0f, s.GateWidth), (s.TunnelX, s.TunnelWidth) });
            c.Plate("lever", s.LeverX, s.LeverRadius, Vehicles.Footprint(c.Vehicles.Buggy));
        }

        private readonly struct Context
        {
            private readonly int _station;
            private readonly List<CourseIssue> _issues;

            internal Context(int station, float halfWidth, Vehicles vehicles, List<CourseIssue> issues)
            {
                _station = station;
                HalfWidth = halfWidth;
                Vehicles = vehicles;
                _issues = issues;
            }

            internal float HalfWidth { get; }
            internal Vehicles Vehicles { get; }

            internal void Add(CourseIssueKind kind, string message) => _issues.Add(new CourseIssue(kind, _station, message));

            /// <summary>A plate must hold its vehicle and lie inside the road.</summary>
            internal void Plate(string name, float x, float radius, float needed)
            {
                if (radius < needed) Add(CourseIssueKind.PlateTooSmall, $"The {name} has radius {radius} m, its vehicle needs {needed} m.");
                Inside(name, x, radius);
            }

            /// <summary>A plate in the middle of a ledge must hold its vehicle and not overhang it.</summary>
            internal void OnLedge(string name, float radius, float ledgeWidth, float needed)
            {
                if (radius < needed) Add(CourseIssueKind.PlateTooSmall, $"The {name} has radius {radius} m, its vehicle needs {needed} m.");
                if (radius * 2f > ledgeWidth) Add(CourseIssueKind.PlateOutsideRoad, $"The {name} overhangs the ledge.");
            }

            internal void Gate(float width, float height)
            {
                if (width < Vehicles.Truck.width + GateTruckClearance || height < Vehicles.Truck.height + GateTruckClearance)
                {
                    Add(CourseIssueKind.GateTooSmallForTruck, "The truck does not fit through the gate.");
                }
            }

            internal void Elevator(float width, float length)
            {
                if (width < Vehicles.Truck.width + GateTruckClearance || length < Vehicles.Truck.length + ElevatorLengthClearance)
                {
                    Add(CourseIssueKind.ElevatorTooSmall, "The truck does not fit on the elevator.");
                }
            }

            /// <summary>The ramp that stands in for the elevator is road: held to the grade limit.</summary>
            internal void TruckRamp(float rise, float run, CourseLimits limits)
            {
                if (rise / run > limits.MaxGrade + GradeTolerance)
                {
                    Add(CourseIssueKind.RampTooSteep, $"The truck's ramp climbs {rise / run:0.000} per metre, at most {limits.MaxGrade}.");
                }
            }

            internal void BuggyRamp(float rise, float run)
            {
                if (rise / run > MaxBuggyRampGrade + GradeTolerance)
                {
                    Add(CourseIssueKind.RampTooSteep, $"The buggy's ramp climbs {rise / run:0.000} per metre, at most {MaxBuggyRampGrade}.");
                }
            }

            internal void Lip(float degrees)
            {
                if (degrees > MaxRampAngle) Add(CourseIssueKind.RampTooSteep, $"Launch lip {degrees} degrees, at most {MaxRampAngle}.");
            }

            /// <summary>A gap the truck closes with a plank must be shorter than the plank by what it rests on.</summary>
            internal void Bridged(float gap, float plankLength = PlankLength)
            {
                if (gap > plankLength - PlankReach) Add(CourseIssueKind.GapTooWide, $"{gap} m is wider than a plank bridges ({plankLength - PlankReach} m).");
            }

            internal void Within(string name, float x, float halfExtent)
            {
                if (Math.Abs(x) + halfExtent > HalfWidth) Add(CourseIssueKind.ObjectOutsideRoad, $"The {name} reaches outside the road.");
            }

            internal void Inside(string name, float x, float halfExtent)
            {
                if (Math.Abs(x) + halfExtent > HalfWidth) Add(CourseIssueKind.PlateOutsideRoad, $"The {name} reaches outside the road.");
            }

            internal void PlatesApart(float x0, float r0, float x1, float r1)
            {
                if (Math.Abs(x0 - x1) < r0 + r1) Add(CourseIssueKind.PlatesOverlap, "The two plates overlap.");
            }

            /// <summary>Openings (centre, width) in a wall must lie inside the road and not touch each other.</summary>
            internal void Openings((float center, float width)[] openings)
            {
                var sorted = new List<(float center, float width)>(openings);
                sorted.Sort((a, b) => a.center.CompareTo(b.center));
                for (var i = 0; i < sorted.Count; i++)
                {
                    Inside("opening", sorted[i].center, sorted[i].width * 0.5f);
                    if (i == 0) continue;
                    var gap = (sorted[i].center - sorted[i].width * 0.5f) - (sorted[i - 1].center + sorted[i - 1].width * 0.5f);
                    if (gap <= 0f) Add(CourseIssueKind.OpeningsOverlap, "Two openings in a wall overlap.");
                }
            }
        }
    }
}
