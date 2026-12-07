using AF.Core;
using HaulHop.Crane;
using Mirror;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// The truck's crane on the network. The turret, boom and magnet travel as transforms beside the vehicles', so that all of
    /// them are drawn from the same moment; what is left of the crane's state travels here.
    /// </summary>
    public sealed class NetCrane : NetworkBehaviour
    {
        [SerializeField, Required, Tooltip("The crane.")]
        private TruckCrane _crane;

        [SerializeField, Required, Tooltip("What carries the magnet's transform to the client.")]
        private NetworkTransformUnreliable _magnetSync;

        [SyncVar] private float _yaw;
        [SyncVar] private float _pitch;
        [SyncVar] private float _cable;
        [SyncVar] private bool _magnetOn;
        [SyncVar] private NetworkIdentity _load;

        public TruckCrane Crane => _crane;

        public override void OnStartClient()
        {
            if (!isServer) _crane.BecomeProxy();
        }

        /// <summary>On the host: has the client's magnet jump to where the host's has been put.</summary>
        public void TeleportMagnet()
        {
            var magnet = _crane.Magnet.transform;
            _magnetSync.ServerTeleport(magnet.position, magnet.rotation);
        }

        private void Update()
        {
            if (isServer) Collect();
            else if (isClient) Show();
        }

        private void Collect()
        {
            var state = _crane.State;
            _yaw = state.Yaw;
            _pitch = state.Pitch;
            _cable = state.CableLength;
            _magnetOn = state.MagnetOn;
            var load = _crane.Load;
            _load = load == null ? null : load.GetComponent<NetworkIdentity>();
        }

        private void Show()
        {
            var load = _load == null ? null : _load.GetComponent<Magnetic>();
            _crane.Show(new CraneState(_yaw, _pitch, _cable, _magnetOn), load);
        }
    }
}
