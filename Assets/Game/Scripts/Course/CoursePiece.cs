using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>One box of course geometry in world space, as the layout computed it.</summary>
    public readonly struct CoursePiece
    {
        public CoursePiece(PieceKind kind, CourseSurface surface, Vector3 center, Vector3 size, Quaternion rotation, int station)
        {
            Kind = kind;
            Surface = surface;
            Center = center;
            Size = size;
            Rotation = rotation;
            Station = station;
        }

        public PieceKind Kind { get; }
        public CourseSurface Surface { get; }
        public Vector3 Center { get; }

        /// <summary>Full size of the box along its own axes.</summary>
        public Vector3 Size { get; }

        public Quaternion Rotation { get; }

        /// <summary>Index of the station it belongs to, or -1 for the road between stations.</summary>
        public int Station { get; }

        public bool HasCollider => Kind != PieceKind.Water;
        public bool IsVisible => Kind != PieceKind.Bound;

        /// <summary>A point in the piece's own frame, in world space.</summary>
        public Vector3 ToWorld(Vector3 local) => Center + Rotation * local;
    }
}
