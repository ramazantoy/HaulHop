using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Checks a course against the vehicles it is meant for: the tunnel has to stop the truck and let the buggy by, the plates have
    /// to hold their vehicle, the road must not be steeper than they drive or run into itself. When the vehicles change, this says
    /// what no longer fits.
    /// </summary>
    public static class CourseRules
    {
        private const float MinConnectorLength = 10f;
        private const float MaxConnectorTurn = 90f;
        private const float FoldPathDistance = 60f;
        private const float FoldPathSlack = 14f;
        private const float FoldClearance = 10f;
        private const float MaxStepRun = 0.05f;
        private const float StepMatch = 0.1f;
        private const float GradeTolerance = 0.001f;

        public static IReadOnlyList<CourseIssue> Validate(CourseSpec spec, VehicleBox truck, VehicleBox buggy, CourseLimits limits)
        {
            var issues = new List<CourseIssue>();
            var stations = spec.Stations;
            if (stations.Count == 0)
            {
                issues.Add(new CourseIssue(CourseIssueKind.NoStations, -1, "The course has no stations."));
                return issues;
            }

            CheckFinish(stations, issues);
            for (var i = 0; i < stations.Count; i++)
            {
                var station = stations[i];
                if (station.Length < StationShapes.RequiredLength(station))
                {
                    issues.Add(new CourseIssue(CourseIssueKind.StationTooShort, i,
                        $"Length {station.Length} m, but its contents need {StationShapes.RequiredLength(station)} m."));
                }
                if (i > 0)
                {
                    CheckConnector(station.Connector, i, issues);
                    CheckProfile(station.Connector.Profile, "connector", i, limits, issues);
                }
                CheckProfile(station.Profile, "station", i, limits, issues);
                StationRules.Check(station, i, station.Profile.HalfWidth, new Vehicles(truck, buggy), limits, issues);
            }

            var layout = CourseLayout.Compute(spec);
            CheckGrades(layout, limits, issues);
            CheckSteps(layout.Rises, truck, buggy, limits, issues);
            CheckLedgeHeight(layout, truck, buggy, limits, issues);
            CheckOpenEdges(layout, limits, issues);
            CheckBasinSides(layout, issues);
            CheckFolds(layout, issues);
            CheckCheckpoints(layout, issues);
            CheckPlanks(layout, issues);
            return issues;
        }

        private static void CheckFinish(IReadOnlyList<StationSettings> stations, List<CourseIssue> issues)
        {
            var finishes = 0;
            foreach (var station in stations)
            {
                if (station.Finishes) finishes++;
            }
            if (finishes == 0) issues.Add(new CourseIssue(CourseIssueKind.NoFinish, -1, "No station ends the course."));
            else if (!stations[stations.Count - 1].Finishes || finishes > 1)
            {
                issues.Add(new CourseIssue(CourseIssueKind.FinishNotLast, -1, "Exactly one station must end the course, and it must be last."));
            }
        }

        private static void CheckConnector(ConnectorSettings connector, int station, List<CourseIssue> issues)
        {
            if (connector.Length < MinConnectorLength)
            {
                issues.Add(new CourseIssue(CourseIssueKind.ConnectorTooShort, station, $"Connector {connector.Length} m, at least {MinConnectorLength} m."));
            }
            if (Mathf.Abs(connector.TurnDegrees) > MaxConnectorTurn)
            {
                issues.Add(new CourseIssue(CourseIssueKind.ConnectorTooSharp, station, $"Connector turns {connector.TurnDegrees} degrees, at most {MaxConnectorTurn}."));
            }
        }

        private static void CheckProfile(RoadProfile profile, string name, int station, CourseLimits limits, List<CourseIssue> issues)
        {
            if (profile.Width < limits.MinRoadWidth)
            {
                issues.Add(new CourseIssue(CourseIssueKind.RoadTooNarrow, station, $"The {name}'s road is {profile.Width} m wide, at least {limits.MinRoadWidth} m."));
            }
            if (profile.LedgeSide != RoadSide.None && profile.LedgeWidth < limits.MinLedgeWidth)
            {
                issues.Add(new CourseIssue(CourseIssueKind.LedgeTooNarrow, station, $"The {name}'s ledge is {profile.LedgeWidth} m wide, at least {limits.MinLedgeWidth} m."));
            }
        }

        /// <summary>The steepest piece of road counts, not a connector's average. Declared steps are not slopes.</summary>
        private static void CheckGrades(CourseLayout layout, CourseLimits limits, List<CourseIssue> issues)
        {
            var path = layout.Path;
            var last = -1;
            for (var i = 0; i < path.Count - 1; i++)
            {
                var along = path[i + 1].Position - path[i].Position;
                var run = Flat(along).magnitude;
                var climb = Mathf.Abs(along.y);
                if (climb <= run * limits.MaxGrade + GradeTolerance) continue;
                if (run <= MaxStepRun && IsStep(layout, path[i + 1].Position)) continue;

                var station = StationAhead(path, i + 1);
                if (station == last) continue;
                last = station;
                issues.Add(new CourseIssue(CourseIssueKind.RoadTooSteep, station, $"The road changes {climb:0.00} m over {run:0.00} m, at most {limits.MaxGrade} per metre."));
            }
        }

        /// <summary>The station a sample is in, or the one its connector leads into.</summary>
        private static int StationAhead(IReadOnlyList<PathSample> path, int index)
        {
            for (var i = index; i < path.Count; i++)
            {
                if (path[i].Station >= 0) return path[i].Station;
            }
            return -1;
        }

        private static bool IsStep(CourseLayout layout, Vector3 point)
        {
            foreach (var rise in layout.Rises)
            {
                if (Flat(rise.Position - point).magnitude <= StepMatch) return true;
            }
            return false;
        }

        /// <summary>A step up has to be drivable for exactly the vehicles it says.</summary>
        internal static void CheckSteps(IReadOnlyList<CourseRise> rises, VehicleBox truck, VehicleBox buggy, CourseLimits limits, List<CourseIssue> issues)
        {
            foreach (var rise in rises)
            {
                if (rise.Delta <= 0f) continue;
                CheckStep(rise, Climbers.Truck, "truck", limits.MaxStep(truck), issues);
                CheckStep(rise, Climbers.Buggy, "buggy", limits.MaxStep(buggy), issues);
            }
        }

        private static void CheckStep(CourseRise rise, Climbers vehicle, string name, float reach, List<CourseIssue> issues)
        {
            var meant = (rise.Climbers & vehicle) != 0;
            if (meant == rise.Delta <= reach) return;
            var found = meant ? "is meant to drive up" : "is meant to be stopped by";
            issues.Add(new CourseIssue(CourseIssueKind.StepMismatch, rise.Station, $"The {name} {found} a step of {rise.Delta} m; it drives up {reach:0.00} m."));
        }

        private static void CheckLedgeHeight(CourseLayout layout, VehicleBox truck, VehicleBox buggy, CourseLimits limits, List<CourseIssue> issues)
        {
            if (layout.Strips.Count == 0) return;
            var reach = Mathf.Max(limits.MaxStep(truck), limits.MaxStep(buggy));
            if (layout.LedgeHeight > reach) return;
            issues.Add(new CourseIssue(CourseIssueKind.LedgeClimbable, -1, $"The ledges are {layout.LedgeHeight} m high, a vehicle drives up {reach:0.00} m."));
        }

        private static void CheckOpenEdges(CourseLayout layout, CourseLimits limits, List<CourseIssue> issues)
        {
            var path = layout.Path;
            for (var i = 0; i < path.Count; i++)
            {
                if (Mathf.Max(path[i].Left.Open, path[i].Right.Open) < CourseLayout.OpenFromShare) continue;
                var drop = path[i].Position.y - layout.BasinFloor;
                if (drop >= limits.MinOpenDrop) continue;
                issues.Add(new CourseIssue(CourseIssueKind.OpenEdgeTooLow, StationAhead(path, i), $"The open edge drops {drop:0.0} m to the basin, at least {limits.MinOpenDrop} m."));
                return;
            }
        }

        /// <summary>A course with a basin drops only into it: an open side facing away would be walled up again.</summary>
        private static void CheckBasinSides(CourseLayout layout, List<CourseIssue> issues)
        {
            if (layout.Basin == null) return;
            var path = layout.Path;
            for (var i = 0; i < path.Count; i++)
            {
                if (DropsInside(layout.Basin, path[i], path[i].Left, -1f) && DropsInside(layout.Basin, path[i], path[i].Right, 1f)) continue;
                issues.Add(new CourseIssue(CourseIssueKind.OpenEdgeOutsideBasin, StationAhead(path, i), "An open edge faces away from the basin."));
                return;
            }
        }

        private static bool DropsInside(CourseBasin basin, PathSample sample, RoadEdge edge, float sign)
        {
            if (edge.Open < CourseLayout.OpenFromShare) return true;
            var reach = sample.HalfWidth + edge.Ledge + OpenEdge.FullDrop;
            var point = sample.Position + Quaternion.Euler(0f, sample.Yaw, 0f) * Vector3.right * (sign * reach);
            return basin.Contains(point.x, point.z);
        }

        /// <summary>The road must not come back within reach of its own walls further along.</summary>
        private static void CheckFolds(CourseLayout layout, List<CourseIssue> issues)
        {
            var path = layout.Path;
            var along = new float[path.Count];
            for (var i = 1; i < path.Count; i++) along[i] = along[i - 1] + Flat(path[i].Position - path[i - 1].Position).magnitude;

            for (var i = 0; i < path.Count; i++)
            {
                for (var j = i + 1; j < path.Count; j++)
                {
                    var clearance = path[i].Reach + path[j].Reach + 2f * FoldClearance;
                    // A wide road stays within its own clearance for longer, even running straight.
                    if (along[j] - along[i] < Mathf.Max(FoldPathDistance, clearance + FoldPathSlack)) continue;
                    if (Flat(path[j].Position - path[i].Position).magnitude >= clearance) continue;
                    issues.Add(new CourseIssue(CourseIssueKind.ConnectorFolds, path[j].Station, "The road comes back within reach of itself."));
                    return;
                }
            }
        }

        /// <summary>Each station has both checkpoints, and they follow the road in the order of the stations.</summary>
        private static void CheckCheckpoints(CourseLayout layout, List<CourseIssue> issues)
        {
            var lastProgress = -1;
            for (var i = 0; i < layout.Stations.Count; i++)
            {
                var truck = FindMarker(layout, MarkerKind.CheckpointTruck, i);
                var buggy = FindMarker(layout, MarkerKind.CheckpointBuggy, i);
                if (truck == null || buggy == null)
                {
                    issues.Add(new CourseIssue(CourseIssueKind.MissingCheckpoint, i, "The station has no truck and buggy checkpoint."));
                    continue;
                }
                var progress = NearestSample(layout.Path, truck.Value.Position);
                if (progress <= lastProgress) issues.Add(new CourseIssue(CourseIssueKind.CheckpointOrder, i, "The checkpoint is not further along the road than the previous one."));
                lastProgress = progress;
            }
        }

        /// <summary>All the course's planks are one prefab, so every plank marker asks for the same size.</summary>
        private static void CheckPlanks(CourseLayout layout, List<CourseIssue> issues)
        {
            CourseMarkerData? first = null;
            foreach (var marker in layout.Markers)
            {
                if (marker.Kind != MarkerKind.Plank) continue;
                if (first == null)
                {
                    first = marker;
                    continue;
                }
                if (marker.Size == first.Value.Size) continue;
                issues.Add(new CourseIssue(CourseIssueKind.PlanksDiffer, marker.Station,
                    $"A plank of {marker.Size} where station {first.Value.Station} has {first.Value.Size}: the course has one plank prefab."));
                return;
            }
        }

        private static CourseMarkerData? FindMarker(CourseLayout layout, MarkerKind kind, int station)
        {
            foreach (var marker in layout.Markers)
            {
                if (marker.Kind == kind && marker.Station == station) return marker;
            }
            return null;
        }

        private static int NearestSample(IReadOnlyList<PathSample> path, Vector3 point)
        {
            var best = 0;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < path.Count; i++)
            {
                var distance = Flat(path[i].Position - point).sqrMagnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }
            return best;
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
