using AF.Core;
using HaulHop.Cargo;
using Mirror;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// A piece of cargo on the network. The host simulates it; a client's copy is a proxy that follows the host's transform,
    /// sent beside the vehicles' so that a hanging plank and the magnet are drawn from the same moment.
    /// </summary>
    public sealed class NetCargo : NetworkBehaviour, ICargo
    {
        [SerializeField, Required, Tooltip("The cargo.")]
        private CargoBody _body;

        [SerializeField, Required, Tooltip("What carries the cargo's transform to the client.")]
        private NetworkTransformUnreliable _sync;

        // Mirror keeps a scene object switched off until it is spawned, and until then it has no identity to ask.
        public bool Hosting => netIdentity != null && isServer;

        public CargoBody Body => _body;

        public Pose Pose => new Pose(_body.Body.position, _body.Body.rotation);

        public bool Held => _body.Held;

        public bool IsPlank => _body.Kind == CargoKind.Plank;

        public override void OnStartClient()
        {
            if (!isServer) _body.BecomeProxy();
        }

        /// <summary>On the host: the transform the client follows moves with it, so the slide shows there too.</summary>
        public void Slide(Pose pose) => _body.Slide(pose);

        public void Lock(Pose pose) => _body.Lock(pose);

        /// <summary>On the host: puts the cargo down here, and has the client jump there too.</summary>
        public void PutAt(Pose pose)
        {
            _body.PlaceAt(pose);
            _sync.ServerTeleport(pose.position, pose.rotation);
        }
    }
}
