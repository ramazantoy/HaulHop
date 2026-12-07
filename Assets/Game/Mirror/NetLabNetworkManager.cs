using System;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>
    /// Mirror's manager for the network trial. It loads no scene and spawns no player: both machines open the scene themselves,
    /// and everything on the network is already in it.
    /// </summary>
    public sealed class NetLabNetworkManager : NetworkManager
    {
        /// <summary>On the host: a player on another machine (or window) has connected.</summary>
        public event Action ClientJoined;

        public event Action ClientLeft;

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            if (conn != NetworkServer.localConnection) ClientJoined?.Invoke();
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            base.OnServerDisconnect(conn);
            if (conn != NetworkServer.localConnection) ClientLeft?.Invoke();
        }
    }
}
