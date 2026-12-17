using System;
using HaulHop.Loading;
using HaulHop.Platform;
using Mirror;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Keeps the loading screen up for a joining player until the game has started, saying where it is (connecting, receiving the
    /// world, starting), so the scene is never seen empty. The host does not wait on the curtain: it sees its own world and the
    /// waiting notice. The hold is taken in the constructor, before the scene loader uncovers the new scene.
    /// </summary>
    internal sealed class NetLoadingStages : ITickable, IDisposable
    {
        private readonly ILoadingCurtain _curtain;
        private readonly NetLabDrive _drive;
        private readonly NetClientDrive _client;
        private readonly ITransportRoute _route;
        private readonly ClientStageWatch _watch;
        private IDisposable _hold;
        private ClientStage _shown = (ClientStage)(-1);

        public NetLoadingStages(ILoadingCurtain curtain, NetSession session, NetLabDrive drive, NetClientDrive client, ITransportRoute route, NetLabConfig config)
        {
            _watch = new ClientStageWatch(config.WorldTimeout);
            _route = route;
            _curtain = curtain;
            _drive = drive;
            _client = client;
            if (!session.Hosting)
                _hold = curtain.Hold();
        }

        public void Tick()
        {
            if (_hold == null)
                return;
            // The link gave up while still behind the curtain: the "connection lost" dialog takes over.
            if (_drive.Link == LinkState.Lost || _drive.Link == LinkState.Failed)
            {
                Release();
                return;
            }

            var stage = ClientStageRule.Of(NetworkClient.isConnected, _client.Connected, _drive.Phase, _route.FindingRoute);
            if (stage == ClientStage.Done)
            {
                Release();
                return;
            }

            // Linked, but the world or the start never comes: the dialog (could not connect) takes over from the curtain.
            if (_watch.Update(stage, Time.unscaledDeltaTime))
            {
                _drive.GiveUp();
                Release();
                return;
            }

            if (stage == _shown)
                return;
            _shown = stage;
            _curtain.SetStage(ClientStageRule.TextKey(stage), ClientStageRule.Progress(stage));
        }

        public void Dispose() => Release();

        private void Release()
        {
            _hold?.Dispose();
            _hold = null;
        }
    }
}
