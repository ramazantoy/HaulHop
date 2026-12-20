using System;
using System.Collections.Generic;
using AF.Core;
using HaulHop.Stations;
using Mirror;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// What the course's mechanisms are doing, for the client: one short array the host fills (see <c>StationsPacking</c>). It is
    /// not one object per gate: the course is rebuilt from its config and a rebuilt object would lose its network identity.
    /// </summary>
    public sealed class NetStations : NetworkBehaviour
    {
        [SyncVar] private byte[] _state;

        [SerializeField, Tooltip("One per elevator, in the order of the course's elevators, then one per seesaw: carries the platform or the board to the client with the vehicles.")]
        private NetworkTransformUnreliable[] _platformSyncs = new NetworkTransformUnreliable[0];

        private byte[] _sent;

        /// <summary>
        /// Points each of the sync components at the platform of the elevator of the same number, then at the board of the seesaw of
        /// the same number. The course is rebuilt from its config and its platforms with it, so they are bound when the scene starts
        /// and not saved.
        /// </summary>
        public void Bind(IReadOnlyList<MechanismLift> lifts, IReadOnlyList<MechanismSeesaw> boards)
        {
            var platforms = new List<Transform>();
            foreach (var lift in lifts)
            {
                if (lift.Carries) platforms.Add(lift.Body);
            }
            foreach (var board in boards) platforms.Add(board.Board);
            if (platforms.Count != _platformSyncs.Length)
            {
                Log.Error($"The course has {platforms.Count} elevators and seesaws and the network room {_platformSyncs.Length} syncs for them: run the scene setup.");
                return;
            }
            for (var i = 0; i < platforms.Count; i++) _platformSyncs[i].target = platforms[i];
        }

        // Mirror keeps a scene object switched off until it is spawned, and until then it has no identity to ask.
        public bool Hosting => netIdentity != null && isServer;

        public bool Viewing => netIdentity != null && !isServer && isClient;

        /// <summary>On a client: what the host last sent; null before it has sent anything.</summary>
        public byte[] State => _state;

        /// <summary>On the host: sends the state if it differs from what was sent last.</summary>
        public void Publish(byte[] state)
        {
            if (_sent != null && new ReadOnlySpan<byte>(_sent).SequenceEqual(state)) return;
            _sent = (byte[])state.Clone();
            _state = _sent;
        }
    }
}
