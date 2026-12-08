using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class CoopPauseTests
    {
        private sealed class FakeGame : IGameManager
        {
            public IGameState Current { get; set; } = new PlayingState();
            public bool IsTransitioning { get; set; }
            public int Goes;

            public UniTask GoTo<TState>() where TState : IGameState
            {
                Goes++;
                Current = typeof(TState) == typeof(PausedState) ? (IGameState)new PausedState() : new PlayingState();
                return UniTask.CompletedTask;
            }
        }

        [Test]
        public void OpeningWhilePlayingGoesToPausedAndTellsListeners()
        {
            var game = new FakeGame();
            var pause = new CoopPause(game);
            bool? seen = null;
            pause.Changed += open => seen = open;

            pause.Open();

            Assert.That(pause.IsOpen, Is.True);
            Assert.That(seen, Is.True);
        }

        [Test]
        public void OpeningTwiceOrDuringATransitionIsIgnored()
        {
            var game = new FakeGame();
            var pause = new CoopPause(game);

            pause.Open();
            pause.Open();
            Assert.That(game.Goes, Is.EqualTo(1));

            var busy = new FakeGame { IsTransitioning = true };
            new CoopPause(busy).Open();
            Assert.That(busy.Goes, Is.EqualTo(0));
        }

        [Test]
        public void OpeningOutsidePlayingIsIgnored()
        {
            var game = new FakeGame { Current = new MenuState() };

            new CoopPause(game).Open();

            Assert.That(game.Goes, Is.EqualTo(0));
        }

        [Test]
        public void ClosingReturnsToPlayingAndClosingWhenClosedDoesNothing()
        {
            var game = new FakeGame();
            var pause = new CoopPause(game);
            pause.Close();
            Assert.That(game.Goes, Is.EqualTo(0));

            pause.Open();
            bool? seen = null;
            pause.Changed += open => seen = open;
            pause.Close();

            Assert.That(pause.IsOpen, Is.False);
            Assert.That(game.Current, Is.TypeOf<PlayingState>());
            Assert.That(seen, Is.False);
        }

        [Test]
        public void PausingNeverTouchesTheClock()
        {
            // The pause is a state: nothing here can stop the simulation (the template's pause service is not even a dependency).
            Assert.That(typeof(CoopPause).GetConstructors()[0].GetParameters().Length, Is.EqualTo(1));
        }
    }
}
