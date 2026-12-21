using AF.Core;
using HaulHop.Menu;
using HaulHop.Network;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>
    /// The round trip time to the other player in the bottom right corner, a small plate: "Ping 42 ms", coloured by how playable it
    /// is. Shown while the other player is connected and no pause menu covers the screen; read a couple of times a second.
    /// </summary>
    public sealed class PingNotice : IStartable, ITickable
    {
        private const string ROOT = "pingNotice";
        private const string LABEL = "pingLabel";
        private const string VALUE = "pingValue";
        private const string HIDDEN = "ping--hidden";
        private const string GOOD = "ping--good";
        private const string FAIR = "ping--fair";
        private const string POOR = "ping--poor";
        private const string NO_SAMPLE = "—";

        private readonly UIDocument _document;
        private readonly IPingSource _source;
        private readonly ICoopPause _pause;
        private readonly IGameClock _clock;
        private readonly NetLabConfig _config;
        private VisualElement _root;
        private Label _value;
        private float _nextReading;
        private bool _shown;
        private string _shownText;
        private PingBand? _shownBand;

        public PingNotice(UIDocument document, IPingSource source, ICoopPause pause, IGameClock clock, NetLabConfig config)
        {
            _document = document;
            _source = source;
            _pause = pause;
            _clock = clock;
            _config = config;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root.Require<VisualElement>(ROOT);
            _value = root.Require<Label>(VALUE);
            root.Require<Label>(LABEL).text = UiText.Get(UiText.HUD_PING);
            _root.AddToClassList(HIDDEN);
        }

        public void Tick()
        {
            var show = _source.Linked && !_pause.IsOpen;
            if (show != _shown)
            {
                _shown = show;
                _root.EnableInClassList(HIDDEN, !show);
                // A plate that comes back reads at once, not up to a refresh late.
                _nextReading = 0f;
            }

            if (!show || _clock.Time < _nextReading)
                return;
            _nextReading = _clock.Time + _config.PingRefreshSeconds;

            var reading = PingDisplay.Of(_source.RttSeconds, _config.PingFairMs, _config.PingPoorMs);
            var text = reading.HasSample ? reading.Ms + " ms" : NO_SAMPLE;
            if (text != _shownText)
            {
                _shownText = text;
                _value.text = text;
            }

            // No reading yet shows no colour.
            var band = reading.HasSample ? reading.Band : (PingBand?)null;
            if (band == _shownBand)
                return;
            _shownBand = band;
            _root.EnableInClassList(GOOD, band == PingBand.Good);
            _root.EnableInClassList(FAIR, band == PingBand.Fair);
            _root.EnableInClassList(POOR, band == PingBand.Poor);
        }
    }
}
