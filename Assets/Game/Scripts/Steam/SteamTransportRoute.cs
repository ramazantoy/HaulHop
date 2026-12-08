using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;
using Steamworks;
using VContainer.Unity;

namespace HaulHop.Steam
{
    /// <summary>
    /// Steam's connection states for the loading screen: a connection is "finding a route" from the moment Steam probes for a
    /// path (direct or through its relays) until it is up or dead. Also sets how long a silent connection lives. The callbacks
    /// are pumped by the Steam backend, so this starts once the boot is done.
    /// </summary>
    public sealed class SteamTransportRoute : ITransportRoute, IAsyncStartable, IDisposable
    {
        private readonly IAppBoot _boot;
        private readonly HashSet<uint> _finding = new HashSet<uint>();
        private Callback<SteamNetConnectionStatusChangedCallback_t> _status;

        public SteamTransportRoute(IAppBoot boot) => _boot = boot;

        public bool FindingRoute => _finding.Count > 0;

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _boot.WaitReady(cancellation);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                // AppBoot has logged the failed step; no route information then.
                return;
            }

            _status = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(OnStatus);
        }

        public void SetDropTimeout(float seconds)
        {
            var milliseconds = (int)(seconds * 1000f);
            var value = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                Marshal.WriteInt32(value, milliseconds);
                var set = SteamNetworkingUtils.SetConfigValue(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_TimeoutConnected,
                    ESteamNetworkingConfigScope.k_ESteamNetworkingConfig_Global, IntPtr.Zero,
                    ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32, value);
                if (!set)
                    Log.Warning("Steam: the connection timeout was not accepted.");
            }
            catch (InvalidOperationException)
            {
                // Steamworks.NET throws while the API is not started.
                Log.Info("Steam: not running, the connection timeout stays at its default.");
            }
            finally
            {
                Marshal.FreeHGlobal(value);
            }
        }

        public void Dispose()
        {
            // Managed only: unregisters from Steamworks.NET's dispatcher.
            _status?.Dispose();
            _status = null;
            _finding.Clear();
        }

        private void OnStatus(SteamNetConnectionStatusChangedCallback_t change)
        {
            var connection = change.m_hConn.m_HSteamNetConnection;
            if (change.m_info.m_eState == ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_FindingRoute)
                _finding.Add(connection);
            else
                _finding.Remove(connection);
        }
    }
}
