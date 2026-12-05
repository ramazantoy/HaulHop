using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class StripMeshTests
    {
        /// <summary>A straight ledge along +z, climbing one metre.</summary>
        private static CourseStrip Strip(RoadSide side) => new CourseStrip(side, new[]
        {
            new StripPoint(new Vector3(0f, 0f, 0f), 0f, 8f, 16f, 5f),
            new StripPoint(new Vector3(0f, 0.5f, 4f), 0f, 8f, 16f, 5.5f),
            new StripPoint(new Vector3(0f, 1f, 8f), 0f, 8f, 16f, 6f),
        });

        [Test]
        public void ItHasATopTwoFacesAndTwoEnds()
        {
            var mesh = StripMesh.Build(Strip(RoadSide.Right));
            Assert.That(mesh.Top.Count, Is.EqualTo(2 * 6));
            Assert.That(mesh.Faces.Count, Is.EqualTo((2 * 2 + 2) * 6));
        }

        [Test]
        public void ItStandsOnTheSideItNames()
        {
            var right = StripMesh.Build(Strip(RoadSide.Right)).Vertices;
            var left = StripMesh.Build(Strip(RoadSide.Left)).Vertices;
            Assert.That(right.Select(v => v.x), Is.All.InRange(7.999f, 16.001f));
            Assert.That(left.Select(v => v.x), Is.All.InRange(-16.001f, -7.999f));
        }

        [Test]
        public void TheTopFollowsTheRoadAtTheLedgesHeight()
        {
            var mesh = StripMesh.Build(Strip(RoadSide.Right));
            foreach (var index in mesh.Top)
            {
                var vertex = mesh.Vertices[index];
                Assert.That(vertex.y, Is.EqualTo(5f + vertex.z / 8f).Within(0.001f));
            }
        }

        [TestCase(RoadSide.Left)]
        [TestCase(RoadSide.Right)]
        public void EveryTriangleFacesOutwards(RoadSide side)
        {
            var mesh = StripMesh.Build(Strip(side));
            var middle = new Vector3(side == RoadSide.Left ? -12f : 12f, 0f, 4f);
            var triangles = mesh.Top.Concat(mesh.Faces).ToArray();
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var a = mesh.Vertices[triangles[i]];
                var b = mesh.Vertices[triangles[i + 1]];
                var c = mesh.Vertices[triangles[i + 2]];
                var center = (a + b + c) / 3f;
                // Out from the ledge's own middle at this height along the road.
                var inside = new Vector3(middle.x, 2.5f + center.z / 8f, middle.z);
                Assert.That(Vector3.Dot(Vector3.Cross(b - a, c - a), center - inside), Is.GreaterThan(0f), $"triangle {i / 3}");
            }
        }
    }
}
