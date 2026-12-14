using System;
using AF.Core;
using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>A loose body that the crane carries: a plank. The machine that simulates it can put it somewhere else.</summary>
    public sealed class CargoBody : MonoBehaviour
    {
        [SerializeField, Required, Tooltip("The cargo's body.")]
        private Rigidbody _body;

        [SerializeField, Required, Tooltip("The cargo's numbers.")]
        private CargoConfig _config;

        public Rigidbody Body => _body;

        /// <summary>Shown from another machine's physics: nothing here is simulated.</summary>
        public bool IsProxy { get; private set; }

        /// <summary>The cargo was put somewhere else, at rest.</summary>
        public event Action Placed;

        /// <summary>Puts the cargo at this pose, at rest.</summary>
        public void PlaceAt(Pose pose)
        {
            if (!_body.isKinematic)
            {
                _body.linearVelocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
            }
            _body.position = pose.position;
            _body.rotation = pose.rotation;
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            Placed?.Invoke();
        }

        /// <summary>Stops simulating this cargo for good: it goes where its transform is put. Call once it is awake.</summary>
        public void BecomeProxy()
        {
            if (IsProxy) return;
            IsProxy = true;
            _body.interpolation = RigidbodyInterpolation.None;
            _body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            _body.isKinematic = true;
        }

        private void Awake()
        {
            _body.mass = _config.PlankMass;
            _body.angularDamping = _config.PlankAngularDamping;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }
    }
}
