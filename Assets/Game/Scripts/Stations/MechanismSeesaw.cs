using AF.Core;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// A seesaw the course builds at its marker: a kinematic board on a post, turned by the host with the physics step so that the
    /// vehicles and the crate meet it as a solid. At rest the low end is towards the entry; tipped, the high end is.
    /// </summary>
    public sealed class MechanismSeesaw : MonoBehaviour
    {
        [SerializeField, Required, Tooltip("The board's body; its middle is the pivot.")]
        private Rigidbody _body;

        [SerializeField, Tooltip("The board's width, thickness and length (m).")]
        private Vector3 _size;

        [SerializeField, Tooltip("How far the board leans at rest, and the same to the other side when tipped (degrees).")]
        private float _angle;

        /// <summary>The board, which the network moves by hand on a client.</summary>
        public Transform Board => _body.transform;

        public Vector3 Size => _size;

        /// <summary>From 0 (at rest) to 1 (tipped).</summary>
        public float Tip { get; private set; }

        /// <summary>The board's pivot in the world: where it turns, a little above its marker.</summary>
        public Vector3 Pivot => _body.transform.position;

        internal void Configure(Rigidbody body, Vector3 size, float angle)
        {
            _body = body;
            _size = size;
            _angle = angle;
        }

        /// <summary>
        /// Turns the board to this tip, from 0 (at rest) to 1 (tipped). It starts and ends gently: a board that jerks up under the
        /// buggy would add to the launch a push that depends on where the buggy stands.
        /// </summary>
        public void SetTip(float tip)
        {
            Tip = tip;
            var eased = tip * tip * (3f - 2f * tip);
            _body.MoveRotation(transform.rotation * Quaternion.Euler(Mathf.Lerp(-_angle, _angle, eased), 0f, 0f));
        }

        /// <summary>A world point in the board's frame, in metres: the middle of the board at the origin, its length along z.</summary>
        public Vector3 ToBoard(Vector3 world) => _body.transform.InverseTransformPoint(world);
    }
}
