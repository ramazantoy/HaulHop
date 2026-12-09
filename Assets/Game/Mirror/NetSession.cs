using System;
using System.Linq;
using AF.Core;
using HaulHop.Platform;
using kcp2k;
using Mirror;
#if STORE_STEAM
using Mirror.FizzySteam;
#endif
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Hosts or joins when the scene starts, and stops when it ends. What the lobby asked for (<see cref="CoopSession"/>) decides;
    /// without it, in the Editor the main window hosts and a Multiplayer Play Mode window joins, and a player joins when started
    /// with -netjoin. Both windows keep running while unfocused for as long as the session lasts, or the one not being used
    /// would drop the connection. Leaving for the menu is <see cref="CoopExit"/>'s job, which stops this first.
    /// </summary>
    internal sealed class NetSession : IStartable, IDisposable, ICoopNetwork
    {
        private const string JOIN_ARGUMENT = "-netjoin";

        private readonly NetLabNetworkManager _manager;
        private readonly NetLabConfig _config;
        private readonly LatencySimulation _latency;
        private readonly ILobby _lobby;
        private readonly ITransportRoute _route;
        private readonly NetTransportKind _transport;
        private readonly string _address;
        private bool _ranInBackground;
        private bool _started;

        public NetSession(NetLabNetworkManager manager, NetLabConfig config, LatencySimulation latency, CoopSession coop, ILobby lobby, ITransportRoute route)
        {
            _route = route;
            _manager = manager;
            _config = config;
            _latency = latency;
            _lobby = lobby;
            // Nothing asked (the scene opened directly in the Editor, or a Multiplayer Play Mode window): the session is made here.
            if (!coop.HasRequest)
            {
                if (Joining())
                    coop.Join(NetTransportKind.Kcp, string.Empty);
                else
                    coop.Host(NetTransportKind.Kcp);
            }

            // Taken: a later load of this scene starts from the defaults again.
            var request = coop.TakeRequest().Value;
            Hosting = request.Role == CoopRole.Host;
            _transport = request.Transport;
            _address = request.Address;
            HostSeat = request.HostSeat;
        }

        public bool Hosting { get; }

        /// <summary>The vehicle the host chose in the lobby; none when the scene was opened without one.</summary>
        public Seat HostSeat { get; }

        /// <summary>The network has been started and not stopped since.</summary>
        public bool Started => _started;

        public void Start()
        {
            _ranInBackground = Application.runInBackground;
            Application.runInBackground = true;
            _started = true;
            _manager.sendRate = _config.SendRate;
            _manager.snapshotSettings.bufferTimeMultiplier = _config.BufferMultiplier;
            // Without a player object per connection a client never receives the scene (it waits behind the loading screen).
            if (_manager.playerPrefab == null || !_manager.autoCreatePlayer)
                Log.Error("Net: the manager has no player prefab or does not create players; a joining client will never get the world.");
            UseTransport();
            if (Hosting)
            {
                _manager.StartHost();
                PublishServer();
            }
            else
            {
                if (!string.IsNullOrEmpty(_address)) _manager.networkAddress = _address;
                _manager.StartClient();
            }
        }

        public void Dispose() => Stop();

        /// <summary>Stops the client and the server and gives back Run In Background. Before the scene is replaced: its objects, the manager among them, are destroyed first and Mirror does not stop itself then.</summary>
        public void Stop()
        {
            if (!_started) return;
            _started = false;
            Application.runInBackground = _ranInBackground;
            if (_manager != null)
            {
                if (NetworkServer.active && NetworkClient.active) _manager.StopHost();
                else if (NetworkClient.active) _manager.StopClient();
                else if (NetworkServer.active) _manager.StopServer();
            }
            else
            {
                // The manager is already destroyed (the scene is going away): shut Mirror's statics down directly.
                if (NetworkClient.active) NetworkClient.Shutdown();
                if (NetworkServer.active) NetworkServer.Shutdown();
            }

            // A role that outlives its session is what made a player who left a game unable to host the next one.
            if (NetworkClient.active || NetworkServer.active)
                Log.Error("Net: the network is still running after the session was stopped.");
        }

        private void UseTransport()
        {
            // How long a quiet connection is waited for before it drops (the link notice shows long before).
            if (_transport == NetTransportKind.Kcp && _latency.wrap is KcpTransport kcp)
            {
                kcp.Timeout = Mathf.RoundToInt(_config.ConnectionTimeout * 1000f);
                // KCP builds its settings in Awake, which has already run: run it again, nothing is connected yet.
                kcp.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);
            }
#if STORE_STEAM
            if (_transport != NetTransportKind.Steam) return;
            var steam = _manager.gameObject.AddComponent<FizzySteamworks>();
            steam.Timeout = Mathf.CeilToInt(_config.ConnectTimeout);
            // New connections get this; it is what the connection-lost dialog waits for.
            _route.SetDropTimeout(_config.ConnectionTimeout);
            _latency.wrap.enabled = false;
            _latency.wrap = steam;
#endif
        }

        /// <summary>Tells the lobby's other member where the game is, once the host is listening.</summary>
        private void PublishServer()
        {
            if (_transport != NetTransportKind.Steam || !_lobby.IsOwner) return;
            var owner = _lobby.Members.FirstOrDefault(member => member.IsOwner);
            if (owner != null) _lobby.PublishServer(owner.Id.ToString());
        }

        private static bool Joining()
        {
#if UNITY_EDITOR
            return !Unity.Multiplayer.PlayMode.CurrentPlayer.IsMainEditor;
#else
            return Array.IndexOf(Environment.GetCommandLineArgs(), JOIN_ARGUMENT) >= 0;
#endif
        }
    }
}
