using AF.Core;
using HaulHop.Vehicles;
using Mirror;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// A vehicle on the network. The host simulates it; a client's copy is a proxy whose body follows the host's transform
    /// and whose wheels show the host's suspension and steering.
    /// </summary>
    public sealed class NetVehicle : NetworkBehaviour
    {
        [SerializeField, Required, Tooltip("The vehicle.")]
        private VehicleBody _body;

        [SerializeField, Required, Tooltip("What carries the body's transform to the client.")]
        private NetworkTransformUnreliable _bodySync;

        [SyncVar] private ulong _wheels;
        [SyncVar] private float _steer;
        [SyncVar] private ulong _feel;

        public VehicleBody Body => _body;

        public override void OnStartClient()
        {
            if (!isServer) _body.BecomeProxy();
        }

        /// <summary>On the host: puts the vehicle back where it started, and has the client jump there too.</summary>
        public void ResetToSpawn()
        {
            _body.ResetToSpawn();
            var placed = _body.transform;
            _bodySync.ServerTeleport(placed.position, placed.rotation);
        }

        /// <summary>On the host: puts the vehicle down here, and has the client jump there too.</summary>
        public void PlaceAt(Pose pose)
        {
            _body.PlaceAt(pose);
            _bodySync.ServerTeleport(pose.position, pose.rotation);
        }

        private void Update()
        {
            if (isServer) Collect();
            else if (_body.IsProxy) Show();
        }

        private void Collect()
        {
            var wheels = 0UL;
            var count = Mathf.Min(_body.WheelCount, WheelPacking.MaxWheels);
            for (var i = 0; i < count; i++) wheels = WheelPacking.Set(wheels, i, _body.Wheel(i).Compression);
            _wheels = wheels;
            _steer = _body.SteerAngle;
            _feel = FeelPacking.Pack(_body.Feel);
        }

        private void Show()
        {
            var count = Mathf.Min(_body.WheelCount, WheelPacking.MaxWheels);
            for (var i = 0; i < count; i++) _body.ShowWheel(i, WheelPacking.Get(_wheels, i));
            _body.ShowSteer(_steer);
            _body.ShowFeel(_feel);
        }
    }
}
