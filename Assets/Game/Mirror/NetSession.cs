using System;
using System.Linq;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;
using Mirror;
#if STORE_STEAM
using Mirror.FizzySteam;
#endif
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Hosts or joins when the scene starts, and stops when it ends. What the lobby asked for (<see cref="NetLaunch"/>) decides;
    /// without it, in the Editor the main window hosts and a Multiplayer Play Mode window joins, and a player joins when started
    /// with -netjoin. Both windows keep running while unfocused for as long as the session lasts, or the one not being used
    /// would drop the connection.
    /// </summary>
    internal sealed class NetSession : IStartable, IDisposable
    {
        private const string JOIN_ARGUMENT = "-netjoin";

        private readonly NetLabNetworkManager _manager;
        private readonly NetLabConfig _config;
        private readonly LatencySimulation _latency;
        private readonly ILobby _lobby;
        private readonly ISceneLoader _scenes;
        private readonly NetTransportKind _transport;
        private readonly string _address;
        private bool _ranInBackground;
        private bool _started;
        private bool _leaving;

        public NetSession(NetLabNetworkManager manager, NetLabConfig config, LatencySimulation latency, NetLaunch launch,
            ILobby lobby, ISceneLoader scenes)
        {
            _manager = manager;
            _config = config;
            _latency = latency;
            _lobby = lobby;
            _scenes = scenes;
            if (launch.IsSet)
            {
                Hosting = launch.Mode == NetLaunchMode.Host;
                _transport = launch.Transport;
                _address = launch.Address;
            }
            else
            {
                Hosting = !Joining();
            }

            // Taken: a later load of this scene starts from the defaults again.
            launch.Clear();
        }

        public bool Hosting { get; }

        /// <summary>A client that is no longer connecting or connected: the host left, or it never answered.</summary>
        public bool Lost => _started && !Hosting && !NetworkClient.active;

        public void Start()
        {
            _ranInBackground = Application.runInBackground;
            Application.runInBackground = true;
            _started = true;
            _manager.sendRate = _config.SendRate;
            _manager.snapshotSettings.bufferTimeMultiplier = _config.BufferMultiplier;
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

        /// <summary>Goes back to the menu and leaves the lobby; the scene's disposal stops the network.</summary>
        public void Leave()
        {
            if (_leaving) return;
            _leaving = true;
            _lobby.Leave();
            // Before the load: the scene's objects, the manager among them, are destroyed first and Mirror does not stop itself then.
            Stop();
            // This scene is replaced; nothing here is touched after the load.
            _scenes.Load<MenuState>(Scenes.Menu).Forget();
        }

        public void Dispose() => Stop();

        private void Stop()
        {
            if (!_started) return;
            _started = false;
            Application.runInBackground = _ranInBackground;
            if (_manager != null)
            {
                if (NetworkServer.active && NetworkClient.active) _manager.StopHost();
                else if (NetworkClient.active) _manager.StopClient();
                else if (NetworkServer.active) _manager.StopServer();
                return;
            }

            // The manager is already destroyed (the scene is going away): shut Mirror's statics down directly.
            if (NetworkClient.active) NetworkClient.Shutdown();
            if (NetworkServer.active) NetworkServer.Shutdown();
        }

        private void UseTransport()
        {
#if STORE_STEAM
            if (_transport != NetTransportKind.Steam) return;
            var steam = _manager.gameObject.AddComponent<FizzySteamworks>();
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
