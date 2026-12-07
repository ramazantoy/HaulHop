using System;
using Mirror;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Hosts or joins when the scene starts, and stops when it ends. In the Editor the main window hosts and a Multiplayer
    /// Play Mode window joins; a player joins when started with -netjoin. Both windows keep running while unfocused for as
    /// long as the session lasts, or the one not being used would drop the connection.
    /// </summary>
    internal sealed class NetSession : IStartable, IDisposable
    {
        private const string JOIN_ARGUMENT = "-netjoin";

        private readonly NetLabNetworkManager _manager;
        private readonly NetLabConfig _config;
        private bool _ranInBackground;
        private bool _started;

        public NetSession(NetLabNetworkManager manager, NetLabConfig config)
        {
            _manager = manager;
            _config = config;
            Hosting = !Joining();
        }

        public bool Hosting { get; }

        public void Start()
        {
            _ranInBackground = Application.runInBackground;
            Application.runInBackground = true;
            _started = true;
            _manager.sendRate = _config.SendRate;
            _manager.snapshotSettings.bufferTimeMultiplier = _config.BufferMultiplier;
            if (Hosting) _manager.StartHost();
            else _manager.StartClient();
        }

        public void Dispose()
        {
            if (!_started) return;
            _started = false;
            Application.runInBackground = _ranInBackground;
            // Quitting may have taken the manager down first; Mirror stops itself then.
            if (_manager == null) return;
            if (NetworkServer.active && NetworkClient.active) _manager.StopHost();
            else if (NetworkClient.active) _manager.StopClient();
            else if (NetworkServer.active) _manager.StopServer();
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
