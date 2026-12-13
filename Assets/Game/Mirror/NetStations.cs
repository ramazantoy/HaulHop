using System;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>
    /// What the course's mechanisms are doing, for the client: one short array the host fills (see <c>StationsPacking</c>). It is
    /// not one object per gate: the course is rebuilt from its config and a rebuilt object would lose its network identity.
    /// </summary>
    public sealed class NetStations : NetworkBehaviour
    {
        [SyncVar] private byte[] _state;

        private byte[] _sent;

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
