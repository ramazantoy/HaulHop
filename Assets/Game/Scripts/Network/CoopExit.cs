using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;

namespace HaulHop.Network
{
    /// <summary>What <see cref="CoopExit"/> needs of the network: stop it, now.</summary>
    public interface ICoopNetwork
    {
        /// <summary>Stops the client and the server, whichever run. Safe to call twice.</summary>
        void Stop();
    }

    /// <summary>
    /// The only way back to the menu from a co-op session (the pause menu, a lost connection, the host leaving). Everything the
    /// session left behind goes in one order: the network stops before the scene is replaced (Mirror does not stop itself when
    /// its objects are destroyed), then the lobby is left, then the session ends, then the menu loads. Each place that used to
    /// clean up on its own is one place that can forget a part.
    /// </summary>
    public sealed class CoopExit
    {
        private readonly ICoopNetwork _network;
        private readonly ILobby _lobby;
        private readonly CoopSession _session;
        private readonly ISceneLoader _scenes;
        private bool _leaving;

        public CoopExit(ICoopNetwork network, ILobby lobby, CoopSession session, ISceneLoader scenes)
        {
            _network = network;
            _lobby = lobby;
            _session = session;
            _scenes = scenes;
        }

        public void ToMenu()
        {
            if (_leaving)
                return;
            _leaving = true;
            _network.Stop();
            _lobby.Leave();
            _session.End();
            // This scene is replaced; nothing here is touched after the load.
            _scenes.Load<MenuState>(Scenes.Menu).Forget();
        }
    }
}
