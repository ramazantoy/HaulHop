using AF.Core;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// The leaf of a gate the course builds at a gate marker: a kinematic body that lifts out of the way. The host moves it with the
    /// physics step, so the vehicles meet it as a solid; the client moves it the same way to see it.
    /// </summary>
    public sealed class MechanismDoor : MonoBehaviour
    {
        private const int MaxHits = 16;
        private static readonly Collider[] _hits = new Collider[MaxHits];

        [SerializeField, Required, Tooltip("The leaf that lifts.")]
        private Rigidbody _leaf;

        [SerializeField, Tooltip("The leaf's width, height and thickness (m).")]
        private Vector3 _size;

        private float _open;

        public float Open => _open;

        internal void Configure(Rigidbody leaf, Vector3 size)
        {
            _leaf = leaf;
            _size = size;
        }

        /// <summary>Sets how far the leaf has lifted, from 0 (shut) to 1 (open), and by how much it lifts when open.</summary>
        public void SetOpen(float open, float lift)
        {
            _open = open;
            _leaf.MovePosition(transform.TransformPoint(Vector3.up * (_size.y * 0.5f + lift * open) + Vector3.forward * (_size.z * 0.5f)));
        }

        /// <summary>
        /// Whether something that is not part of the course stands in the gap under the lifted leaf, so that shutting would crush
        /// it. The gap is as wide as the leaf and as long as it is lifted, and a little more each way.
        /// </summary>
        public bool IsBlocked(float lift, float clearance)
        {
            var lifted = lift * _open;
            if (lifted <= 0f) return false;
            var half = new Vector3(_size.x * 0.5f + clearance, lifted * 0.5f + clearance, _size.z * 0.5f + clearance);
            var middle = transform.TransformPoint(new Vector3(0f, lifted * 0.5f, _size.z * 0.5f));
            var count = Physics.OverlapBoxNonAlloc(middle, half, _hits, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var body = _hits[i].attachedRigidbody;
                if (body != null && body != _leaf && !body.isKinematic) return true;
            }
            return false;
        }
    }
}
