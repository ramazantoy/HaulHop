using HaulHop.Menu;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>Whether the other player has their pause menu open.</summary>
    public interface IPartnerPauseSource
    {
        bool PartnerPaused { get; }
    }

    /// <summary>"Your friend paused" under the waiting notice's place: the world runs on, their vehicle stands still.</summary>
    public sealed class PartnerPausedNotice : IStartable, ITickable
    {
        private const string ROOT = "pausedNotice";
        private const string TEXT = "pausedText";
        private const string HIDDEN = "waiting--hidden";

        private readonly UIDocument _document;
        private readonly IPartnerPauseSource _source;
        private VisualElement _root;
        private bool _shown;

        public PartnerPausedNotice(UIDocument document, IPartnerPauseSource source)
        {
            _document = document;
            _source = source;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root.Require<VisualElement>(ROOT);
            root.Require<Label>(TEXT).text = UiText.Get(UiText.HINT_PARTNER_PAUSED);
            _root.AddToClassList(HIDDEN);
        }

        public void Tick()
        {
            var paused = _source.PartnerPaused;
            if (paused == _shown)
                return;
            _shown = paused;
            _root.EnableInClassList(HIDDEN, !paused);
        }
    }
}
