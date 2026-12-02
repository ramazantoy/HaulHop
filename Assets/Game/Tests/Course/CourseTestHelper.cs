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
        internal static readonly VehicleBox Truck = new VehicleBox(3.44f, 3.3f, 6.3f);
        internal static readonly VehicleBox Buggy = new VehicleBox(2.52f, 1.9f, 3f);

        internal static T Station<T>(CourseSpec spec) where T : StationSettings => spec.Stations.OfType<T>().Single();

        internal static IReadOnlyList<CourseIssue> Validate(CourseSpec spec) => CourseRules.Validate(spec, Truck, Buggy);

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
