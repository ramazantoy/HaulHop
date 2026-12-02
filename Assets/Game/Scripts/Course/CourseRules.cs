using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Checks a course against the vehicles it is meant for: the tunnel has to stop the truck and let the buggy by, the plates have
    /// to hold their vehicle, the road must not run into itself. When the vehicles change, this says what no longer fits.
    /// </summary>
    public static class CourseRules
    {
        private const float MinConnectorLength = 10f;
        private const float MaxConnectorTurn = 90f;
        private const float MaxConnectorGrade = 0.3f;
        private const float FoldPathDistance = 60f;
        private const float FoldClearance = 10f;

        public static IReadOnlyList<CourseIssue> Validate(CourseSpec spec, VehicleBox truck, VehicleBox buggy)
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
                if (i > 0) CheckConnector(station.Connector, i, issues);
                StationRules.Check(station, i, spec.RoadHalfWidth, new Vehicles(truck, buggy), issues);
            }

            var layout = CourseLayout.Compute(spec);
            CheckFolds(layout, issues);
            CheckCheckpoints(layout, issues);
            return issues;
        }

        private static void CheckFinish(IReadOnlyList<StationSettings> stations, List<CourseIssue> issues)
        {
            var finishes = 0;
            foreach (var station in stations)
            {
                if (station.Kind == StationKind.Finish) finishes++;
            }
            if (finishes == 0) issues.Add(new CourseIssue(CourseIssueKind.NoFinish, -1, "No Finish station."));
            else if (stations[stations.Count - 1].Kind != StationKind.Finish || finishes > 1)
            {
                issues.Add(new CourseIssue(CourseIssueKind.FinishNotLast, -1, "There must be exactly one Finish, and it must be last."));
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
            if (Mathf.Abs(connector.Climb) > connector.Length * MaxConnectorGrade)
            {
                issues.Add(new CourseIssue(CourseIssueKind.ConnectorTooSteep, station, $"Connector climbs {connector.Climb} m over {connector.Length} m."));
            }
        }

        /// <summary>The road must not come back within reach of its own walls further along.</summary>
        private static void CheckFolds(CourseLayout layout, List<CourseIssue> issues)
        {
            var path = layout.Path;
            var along = new float[path.Count];
            for (var i = 1; i < path.Count; i++) along[i] = along[i - 1] + Flat(path[i].Position - path[i - 1].Position).magnitude;

            var clearance = 2f * (layout.RoadHalfWidth + FoldClearance);
            for (var i = 0; i < path.Count; i++)
            {
                for (var j = i + 1; j < path.Count; j++)
                {
                    if (along[j] - along[i] < FoldPathDistance) continue;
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
