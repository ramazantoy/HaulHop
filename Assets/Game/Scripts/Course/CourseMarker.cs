using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A spot on the course the later milestones hook into. Checkpoints and plates are drawn by the builder; anchors only show
    /// as gizmos in the Scene view.
    /// </summary>
    public sealed class CourseMarker : MonoBehaviour
    {
        private const int CircleSegments = 32;

        [SerializeField] private MarkerKind _kind;
        [SerializeField] private int _station;
        [SerializeField] private float _radius;
        [SerializeField] private Vector3 _size;
        [SerializeField] private int _link = CourseMarkerData.NoLink;

        public MarkerKind Kind => _kind;
        public int Station => _station;
        public float Radius => _radius;
        public Vector3 Size => _size;

        /// <summary>The mechanism of the station this marker belongs to, or <see cref="CourseMarkerData.NoLink"/>.</summary>
        public int Link => _link;

        internal void Set(MarkerKind kind, int station, float radius, Vector3 size, int link)
        {
            _link = link;
            _kind = kind;
            _station = station;
            _radius = radius;
            _size = size;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = GizmoColor(_kind);
            Gizmos.matrix = transform.localToWorldMatrix;
            if (_size != Vector3.zero) Gizmos.DrawWireCube(Vector3.up * (_size.y * 0.5f), _size);
            if (_radius > 0f) DrawCircle(_radius);
            Gizmos.matrix = Matrix4x4.identity;
        }

        private static void DrawCircle(float radius)
        {
            var previous = new Vector3(radius, 0f, 0f);
            for (var i = 1; i <= CircleSegments; i++)
            {
                var angle = i * Mathf.PI * 2f / CircleSegments;
                var next = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }

        private static Color GizmoColor(MarkerKind kind)
        {
            switch (kind)
            {
                case MarkerKind.CheckpointTruck:
                case MarkerKind.MidpointTruck:
                case MarkerKind.FinishTruck:
                case MarkerKind.PlateTruck: return new Color(1f, 0.55f, 0.1f);
                case MarkerKind.CheckpointBuggy:
                case MarkerKind.MidpointBuggy:
                case MarkerKind.FinishBuggy:
                case MarkerKind.PlateBuggy: return new Color(0.2f, 0.65f, 1f);
                case MarkerKind.Lever: return Color.yellow;
                default: return new Color(0.8f, 0.8f, 0.8f);
            }
        }
    }
}
