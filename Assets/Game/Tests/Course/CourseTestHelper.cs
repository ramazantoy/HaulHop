using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HaulHop.Course;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    /// <summary>Shared setup of the course tests: the placeholder vehicles and a way to change serialized settings.</summary>
    internal static class CourseTestHelper
    {
        internal static readonly VehicleBox Truck = new VehicleBox(3.44f, 3.3f, 6.3f, 0.6f);
        internal static readonly VehicleBox Buggy = new VehicleBox(2.52f, 1.9f, 3f, 0.45f);

        internal static T Station<T>(CourseSpec spec) where T : StationSettings => spec.Stations.OfType<T>().Single();

        internal static IReadOnlyList<CourseIssue> Validate(CourseSpec spec) => CourseRules.Validate(spec, Truck, Buggy, new CourseLimits());

        /// <summary>
        /// A plain stretch to try a road on: the course without its basin, its first two stations 26 m wide and walled, the road
        /// between them straight, 100 m long and with this profile.
        /// </summary>
        internal static CourseSpec WithConnector(RoadProfile profile, float length = 100f)
        {
            var spec = CourseSpec.Horseshoe();
            Set(spec, "_hasBasin", false);
            for (var i = 0; i < 2; i++) Set(spec.Stations[i], "_profile", new RoadProfile(26f));
            var connector = spec.Stations[1].Connector;
            Set(connector, "_profile", profile);
            Set(connector, "_length", length);
            Set(connector, "_turnDegrees", 0f);
            return spec;
        }

        /// <summary>The horseshoe with one station swapped for a square with a 5 m ramp: the course being built has none.</summary>
        internal static CourseSpec WithRampedSquare(int station)
        {
            var spec = CourseSpec.Horseshoe();
            var stations = spec.Stations.ToList();
            var old = stations[station];
            var square = new SquareSettings(5f);
            square.Configure("ramped", old.Length, old.Connector, old.Profile);
            stations[station] = square;
            Set(spec, "_stations", stations);
            return spec;
        }

        /// <summary>The samples of the road between the first and the second station.</summary>
        internal static PathSample[] Connector(CourseLayout layout) =>
            layout.Path.SkipWhile(s => s.Station == 0).TakeWhile(s => s.Station < 0).ToArray();

        /// <summary>The middle of the passage that leaves this station: narrow, and away from either station's width and edges.</summary>
        internal static PathSample MidPassage(CourseLayout layout, int after = 3)
        {
            var passage = layout.Path.SkipWhile(s => s.Station != after).SkipWhile(s => s.Station == after).TakeWhile(s => s.Station < 0).ToArray();
            return passage[passage.Length / 2];
        }

        /// <summary>A point beside the road, <paramref name="offset"/> metres to the right of a road sample.</summary>
        internal static Vector2 Beside(PathSample sample, float offset)
        {
            var right = Quaternion.Euler(0f, sample.Yaw, 0f) * Vector3.right;
            return new Vector2(sample.Position.x + right.x * offset, sample.Position.z + right.z * offset);
        }

        /// <summary>Sets a private serialized field, looking through the base classes.</summary>
        internal static void Set(object target, string field, object value)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                var info = type.GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
                if (info == null) continue;
                info.SetValue(target, value);
                return;
            }
            throw new ArgumentException($"{target.GetType().Name} has no field {field}.");
        }

        /// <summary>A point of a station's own frame (x right, y up from the entry floor, z forward), in world space.</summary>
        internal static Vector3 World(CourseLayout layout, int station, float x, float y, float z)
        {
            var frame = layout.Stations[station];
            return frame.Entry + Quaternion.Euler(0f, frame.Yaw, 0f) * new Vector3(x, y, z);
        }

        /// <summary>True if the point lies inside a piece of the given kind.</summary>
        internal static bool Inside(CourseLayout layout, PieceKind kind, Vector3 point) =>
            layout.Pieces.Any(piece => piece.Kind == kind && Contains(piece, point));

        internal static bool Contains(CoursePiece piece, Vector3 point)
        {
            var local = Quaternion.Inverse(piece.Rotation) * (point - piece.Center);
            var half = piece.Size * 0.5f;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
        }

        /// <summary>The top of the highest floor slab at or under a point, or null if there is none.</summary>
        internal static float? FloorTop(CourseLayout layout, Vector3 point)
        {
            float? best = null;
            foreach (var piece in layout.Pieces)
            {
                if (piece.Kind != PieceKind.Ground) continue;
                var local = Quaternion.Inverse(piece.Rotation) * (point - piece.Center);
                var half = piece.Size * 0.5f;
                if (Mathf.Abs(local.x) > half.x || Mathf.Abs(local.z) > half.z) continue;
                var top = piece.Center.y + half.y;
                if (top <= point.y + 0.05f && (best == null || top > best)) best = top;
            }
            return best;
        }
    }
}
