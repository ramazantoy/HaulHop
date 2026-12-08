using AF.Core;
using HaulHop.Menu;
using HaulHop.Network;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>"Waiting for the connection..." while nothing arrives from the other player; it goes when things arrive again.</summary>
    public sealed class LinkStallNotice : IStartable, ITickable
    {
        private const string ROOT = "linkNotice";
        private const string TEXT = "linkText";
        private const string DOTS = "linkDots";
        private const string HIDDEN = "waiting--hidden";
        private const float DotSeconds = 0.45f;

        private readonly UIDocument _document;
        private readonly ILinkSource _link;
        private readonly IGameClock _clock;
        private VisualElement _root;
        private Label _dots;
        private int _shownDots = -1;
        private bool _shown;

        public LinkStallNotice(UIDocument document, ILinkSource link, IGameClock clock)
        {
            _document = document;
            _link = link;
            _clock = clock;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root.Require<VisualElement>(ROOT);
            _dots = root.Require<Label>(DOTS);
            root.Require<Label>(TEXT).text = UiText.Get(UiText.HINT_LINK_STALLED);
            _root.AddToClassList(HIDDEN);
        }

        public void Tick()
        {
            var stalled = _link.Link == LinkState.Stalled;
            if (stalled != _shown)
            {
                _shown = stalled;
                _shownDots = -1;
                _root.EnableInClassList(HIDDEN, !stalled);
            }

            if (!stalled)
                return;
            var dots = WaitingDots.Count(_clock.Time, DotSeconds);
            if (dots == _shownDots)
                return;
            _shownDots = dots;
            _dots.text = new string('.', dots);
        }
    }
}
