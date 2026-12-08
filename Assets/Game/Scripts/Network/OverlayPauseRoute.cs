using System;
using AF.Platform;
using MessagePipe;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// The store overlay opening opens the player's own pause. The template's pause-on-overlay is off in this game (it would freeze
    /// the host's world for both players); closing the overlay does not resume, the player does.
    /// </summary>
    public sealed class OverlayPauseRoute : IStartable, IDisposable
    {
        private readonly ISubscriber<PlatformOverlayChanged> _overlay;
        private readonly ICoopPause _pause;
        private IDisposable _subscription;

        public OverlayPauseRoute(ISubscriber<PlatformOverlayChanged> overlay, ICoopPause pause)
        {
            _overlay = overlay;
            _pause = pause;
        }

        public void Start() => _subscription = _overlay.Subscribe(changed =>
        {
            if (changed.IsOpen)
                _pause.Open();
        });

        public void Dispose() => _subscription?.Dispose();
    }
}
