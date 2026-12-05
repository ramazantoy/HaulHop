using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The shape of a ledge: its top, the face towards the road, the back face and both ends, in world space. Every face has
    /// its own corners, so the edges stay hard.
    /// </summary>
    internal sealed class StripMesh
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<int> _top = new List<int>();
        private readonly List<int> _faces = new List<int>();

        private StripMesh() { }

        internal List<Vector3> Vertices => _vertices;
        internal List<int> Top => _top;
        internal List<int> Faces => _faces;

        internal static StripMesh Build(CourseStrip strip)
        {
            var mesh = new StripMesh();
            var side = strip.Side == RoadSide.Left ? -1f : 1f;
            var points = strip.Points;
            if (points.Count < 2) return mesh;
            for (var i = 0; i < points.Count - 1; i++)
            {
                var a = new Section(points[i], side);
                var b = new Section(points[i + 1], side);
                var away = a.Away + b.Away;
                mesh.Quad(mesh._top, a.InnerTop, b.InnerTop, b.OuterTop, a.OuterTop, Vector3.up);
                mesh.Quad(mesh._faces, a.InnerBottom, b.InnerBottom, b.InnerTop, a.InnerTop, -away);
                mesh.Quad(mesh._faces, a.OuterBottom, b.OuterBottom, b.OuterTop, a.OuterTop, away);
            }
            mesh.End(new Section(points[0], side), -Forward(points[0]));
            mesh.End(new Section(points[points.Count - 1], side), Forward(points[points.Count - 1]));
            return mesh;
        }

        private static Vector3 Forward(StripPoint point) => Quaternion.Euler(0f, point.Yaw, 0f) * Vector3.forward;

        private void End(Section s, Vector3 outward) => Quad(_faces, s.InnerBottom, s.OuterBottom, s.OuterTop, s.InnerTop, outward);

        /// <summary>Two triangles over the four corners, wound so that they face <paramref name="outward"/>.</summary>
        private void Quad(List<int> into, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(c - a, d - b), outward) < 0f) (b, d) = (d, b);
            var first = _vertices.Count;
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            _vertices.Add(d);
            into.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }

        private readonly struct Section
        {
            internal Section(StripPoint point, float side)
            {
                Away = Quaternion.Euler(0f, point.Yaw, 0f) * Vector3.right * side;
                var inner = point.Road + Away * point.Inner;
                var outer = point.Road + Away * point.Outer;
                var bottom = point.Road.y - StationBuilder.FloorThickness;
                InnerTop = new Vector3(inner.x, point.Top, inner.z);
                OuterTop = new Vector3(outer.x, point.Top, outer.z);
                InnerBottom = new Vector3(inner.x, bottom, inner.z);
                OuterBottom = new Vector3(outer.x, bottom, outer.z);
            }

            internal Vector3 Away { get; }
            internal Vector3 InnerTop { get; }
            internal Vector3 OuterTop { get; }
            internal Vector3 InnerBottom { get; }
            internal Vector3 OuterBottom { get; }
        }
    }
}
