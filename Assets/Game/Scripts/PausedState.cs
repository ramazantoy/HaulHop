using AF.Core;

namespace HaulHop
{
    /// <summary>
    /// The player has the pause menu open in a co-op game. A state of this game on purpose: the template's pause (<c>IPauseService</c>,
    /// time scale 0) stops the whole simulation, which on the host would freeze the other player's world too. Here only the
    /// player's own seat stands still (Game.Network.md, "Pause"). The world keeps running.
    /// </summary>
    public sealed class PausedState : GameState
    {
    }
}
