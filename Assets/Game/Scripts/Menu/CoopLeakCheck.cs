using AF.Core;
using HaulHop.Network;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The menu is where every co-op session ends, through <see cref="CoopExit"/>. A session still there when the menu starts means
    /// some other way out was taken and did not clean up: that is reported as an error so it gets found, and cleared so the
    /// player can still start or join the next game.
    /// </summary>
    internal sealed class CoopLeakCheck : IStartable
    {
        private readonly CoopSession _coop;

        public CoopLeakCheck(CoopSession coop) => _coop = coop;

        public void Start()
        {
            if (!_coop.IsActive)
                return;
            Log.Error($"Co-op session left behind: the menu started with the role {_coop.Role}. Leave a session through CoopExit.");
            _coop.End();
        }
    }
}
