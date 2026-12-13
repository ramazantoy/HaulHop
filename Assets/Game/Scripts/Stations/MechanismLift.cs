using AF.Core;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// A part the course builds at a gate or elevator marker that lifts straight up: a kinematic body the host moves with the
    /// physics step, so the vehicles meet it as a solid. A gate's leaf lifts out of the way; an elevator's platform lifts
    /// whatever stands on it, moving gently at both ends.
    /// </summary>
    public sealed class MechanismLift : MonoBehaviour
    {
        private const int MaxHits = 16;
        private static readonly Collider[] _hits = new Collider[MaxHits];

        [SerializeField, Required, Tooltip("The body that lifts.")]
        private Rigidbody _body;

        [SerializeField, Tooltip("The body's width, height and length (m).")]
        private Vector3 _size;

        [SerializeField, Tooltip("The middle of the body where it rests, from the marker (m).")]
        private Vector3 _rest;

        [SerializeField, Tooltip("How far it lifts (m); below zero the config says (a gate).")]
        private float _travel = -1f;

        [SerializeField, Tooltip("It carries vehicles on top: it moves gently, and only what is under it is in its way.")]
        private bool _carries;

        private float _open;

        public float Open => _open;

        /// <summary>The body, which the network moves by hand on a client.</summary>
        public Transform Body => _body.transform;

        public bool Carries => _carries;

        /// <summary>The body's width, height and length (m).</summary>
        public Vector3 Size => _size;

        /// <summary>How far it lifts when open: its own, or the given one for a part that has none of its own.</summary>
        public float TravelOr(float configured) => _travel >= 0f ? _travel : configured;

        internal void Configure(Rigidbody body, Vector3 size, Vector3 rest, float travel, bool carries)
        {
            _body = body;
            _size = size;
            _rest = rest;
            _travel = travel;
            _carries = carries;
        }

        /// <summary>Sets how far the body has lifted, from 0 (resting) to 1 (all the way), and how far that is.</summary>
        public void SetOpen(float open, float lift)
        {
            _open = open;
            var eased = _carries ? open * open * (3f - 2f * open) : open;
            _body.MovePosition(transform.TransformPoint(_rest + Vector3.up * (lift * eased)));
        }

        /// <summary>
        /// Whether something that is not part of the course stands in the gap under the lifted body, so that lowering it would crush
        /// it. The gap is as wide and long as the body and as high as it is lifted; a gate's leaf counts a little more each way.
        /// </summary>
        public bool IsBlocked(float lift, float clearance)
        {
            var lifted = lift * _open;
            if (lifted <= 0f) return false;
            var side = clearance;
            var up = _carries ? 0f : clearance;
            var half = new Vector3(_size.x * 0.5f + side, lifted * 0.5f + up, _size.z * 0.5f + side);
            var middle = transform.TransformPoint(new Vector3(_rest.x, lifted * 0.5f, _rest.z));
            var count = Physics.OverlapBoxNonAlloc(middle, half, _hits, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var body = _hits[i].attachedRigidbody;
                if (body != null && body != _body && !body.isKinematic) return true;
            }
            return false;
        }
    }
}
