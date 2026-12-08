using System;
using AF.Core;
using Cysharp.Threading.Tasks;

namespace HaulHop.Network
{
    /// <summary>The local player's pause: open, close, and whether it is open. Never touches the clock; see <see cref="PausedState"/>.</summary>
    public interface ICoopPause
    {
        bool IsOpen { get; }

        /// <summary>Raised after the state has changed, with the new <see cref="IsOpen"/>.</summary>
        event Action<bool> Changed;

        /// <summary>Opens the pause. Ignored unless the game is playing and no state change is running.</summary>
        void Open();

        /// <summary>Closes the pause. Ignored unless it is open and no state change is running.</summary>
        void Close();
    }

    public sealed class CoopPause : ICoopPause
    {
        private readonly IGameManager _game;

        public CoopPause(IGameManager game) => _game = game;

        public event Action<bool> Changed;

        public bool IsOpen => _game.Current is PausedState;

        public void Open()
        {
            if (_game.IsTransitioning || !(_game.Current is PlayingState))
                return;
            Go<PausedState>(true).Forget();
        }

        public void Close()
        {
            if (_game.IsTransitioning || !IsOpen)
                return;
            Go<PlayingState>(false).Forget();
        }

        private async UniTaskVoid Go<TState>(bool open) where TState : IGameState
        {
            await _game.GoTo<TState>();
            Changed?.Invoke(open);
        }
    }
}
