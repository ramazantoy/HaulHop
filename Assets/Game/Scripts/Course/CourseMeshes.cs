using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The unit cube and cylinder every piece of the course is a scaled copy of.</summary>
    internal static class CourseMeshes
    {
        private static Mesh _cube;
        private static Mesh _cylinder;

        internal static Mesh Cube => _cube != null ? _cube : _cube = Primitive(PrimitiveType.Cube);

        /// <summary>One unit across and two units tall (Unity's cylinder), so a scale of (d, h / 2, d) makes one d wide and h tall.</summary>
        internal static Mesh Cylinder => _cylinder != null ? _cylinder : _cylinder = Primitive(PrimitiveType.Cylinder);

        private static Mesh Primitive(PrimitiveType type)
        {
            var temporary = GameObject.CreatePrimitive(type);
            var mesh = temporary.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(temporary);
            return mesh;
        }
    }
}
