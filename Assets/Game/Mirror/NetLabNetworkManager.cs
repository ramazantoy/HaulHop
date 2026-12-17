using System;
using AF.Core;
using Mirror;

namespace HaulHop.Network
{
    /// <summary>
    /// Mirror's manager for the network trial. It loads no scene: both machines open the scene themselves, and everything on
    /// the network is already in it. Each connection gets an empty player object (<c>NetPlayer</c>) only because Mirror sends
    /// the scene's objects to a ready client that has one.
    /// </summary>
    public sealed class NetLabNetworkManager : NetworkManager
    {
        /// <summary>On the host: a player on another machine (or window) has connected.</summary>
        public event Action ClientJoined;

        public event Action ClientLeft;

        /// <summary>On the host: the connection of the player on another machine; null while nobody is connected.</summary>
        public NetworkConnectionToClient RemoteConnection { get; private set; }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            if (conn != NetworkServer.localConnection) RemoteConnection = conn;
            Log.Info($"Net: server connect {conn.connectionId}, local={conn == NetworkServer.localConnection}");
            if (conn != NetworkServer.localConnection) ClientJoined?.Invoke();
        }

        public override void OnServerReady(NetworkConnectionToClient conn)
        {
            base.OnServerReady(conn);
            Log.Info($"Net: server ready {conn.connectionId}, observing {conn.observing.Count} objects, scene objects {NetworkServer.spawned.Count}");
        }

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            Log.Info($"Net: client connected, ready={NetworkClient.ready}");
        }

        public override void OnClientDisconnect() => Log.Info("Net: client disconnected");

        public override void OnClientError(TransportError error, string reason) => Log.Warning($"Net: client error {error}: {reason}");

        public override void OnServerError(NetworkConnectionToClient conn, TransportError error, string reason) =>
            Log.Warning($"Net: server error {error}: {reason}");

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            base.OnServerDisconnect(conn);
            if (conn == NetworkServer.localConnection) return;
            // A stale connection dropping late must not take the seat of the player who has joined since.
            if (conn != RemoteConnection)
            {
                Log.Info($"Net: server disconnect {conn.connectionId} ignored, it is not the current player");
                return;
            }

            RemoteConnection = null;
            Log.Info($"Net: server disconnect {conn.connectionId}, the player left");
            ClientLeft?.Invoke();
        }
    }
}
