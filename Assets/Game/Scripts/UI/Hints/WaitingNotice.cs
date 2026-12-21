using AF.Core;
using HaulHop.Menu;
using HaulHop.Network;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>
    /// "Waiting for the other player..." in the middle of the screen while the room waits, the three dots counting up. The player
    /// can look around meanwhile; the vehicles stand still until both are in the world.
    /// </summary>
    public sealed class WaitingNotice : IStartable, ITickable
    {
        private const string ROOT = "waitingNotice";
        private const string TEXT = "waitingText";
        private const string DOTS = "waitingDots";
        private const string HIDDEN = "waiting--hidden";
        private const float DotSeconds = 0.45f;

        private readonly UIDocument _document;
        private readonly IRoomPhaseSource _room;
        private readonly IGameClock _clock;
        private readonly ILinkSource _link;
        private readonly IPartnerPresence _partner;
        private VisualElement _root;
        private Label _text;
        private Label _dots;
        private int _shownDots = -1;
        private bool _shown;

        public WaitingNotice(UIDocument document, IRoomPhaseSource room, IGameClock clock, ILinkSource link, IPartnerPresence partner)
        {
            _partner = partner;
            _document = document;
            _room = room;
            _clock = clock;
            _link = link;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root.Require<VisualElement>(ROOT);
            _text = root.Require<Label>(TEXT);
            _dots = root.Require<Label>(DOTS);
            _text.text = UiText.Get(UiText.HINT_WAITING);
            Apply(false);
        }

        public void Tick()
        {
            // A connection that is over has its own dialog; waiting for a player who cannot come would only confuse.
            var waiting = _room.Phase == RoomPhase.Waiting && _link.Link != LinkState.Lost && _link.Link != LinkState.Failed && !_partner.PartnerGone;
            if (waiting != _shown)
                Apply(waiting);
            if (!waiting)
                return;
            var dots = WaitingDots.Count(_clock.Time, DotSeconds);
            if (dots == _shownDots)
                return;
            _shownDots = dots;
            _dots.text = new string('.', dots);
        }

        private void Apply(bool waiting)
        {
            _shown = waiting;
            _shownDots = -1;
            _root.EnableInClassList(HIDDEN, !waiting);
        }
    }

    /// <summary>The dots of a waiting text: one, two, three, then again.</summary>
    public static class WaitingDots
    {
        public static int Count(float time, float secondsPerDot)
        {
            var step = (int)(time / secondsPerDot);
            return step % 3 + 1;
        }
    }

    /// <summary>The host's other player was here and left: the host has a dialog for it, the waiting text would be a second voice.</summary>
    public interface IPartnerPresence
    {
        bool PartnerGone { get; }
    }

    /// <summary>The room's phase as the local machine sees it (the host decides it, the client reads it).</summary>
    public interface IRoomPhaseSource
    {
        RoomPhase Phase { get; }
    }
}
