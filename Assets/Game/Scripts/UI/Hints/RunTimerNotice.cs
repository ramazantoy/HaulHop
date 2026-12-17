using HaulHop.Menu;
using HaulHop.Network;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>The run's time so far.</summary>
    public interface IRunTimeSource
    {
        float Elapsed { get; }
    }

    /// <summary>The run's time in the top corner while the game runs and after it has finished; not while it waits for the other player.</summary>
    public sealed class RunTimerNotice : IStartable, ITickable
    {
        private const string ROOT = "runTimer";
        private const string TEXT = "runTimerText";
        private const string HIDDEN = "waiting--hidden";

        private readonly UIDocument _document;
        private readonly IRoomPhaseSource _room;
        private readonly IRunTimeSource _time;
        private VisualElement _root;
        private Label _text;
        private bool _shown;
        private string _shownText;

        public RunTimerNotice(UIDocument document, IRoomPhaseSource room, IRunTimeSource time)
        {
            _document = document;
            _room = room;
            _time = time;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root.Require<VisualElement>(ROOT);
            _text = root.Require<Label>(TEXT);
            _root.AddToClassList(HIDDEN);
        }

        public void Tick()
        {
            var show = _room.Phase != RoomPhase.Waiting;
            if (show != _shown)
            {
                _shown = show;
                _root.EnableInClassList(HIDDEN, !show);
            }

            if (!show)
                return;
            var text = RunTimeFormat.Of(_time.Elapsed);
            if (text == _shownText)
                return;
            _shownText = text;
            _text.text = text;
        }
    }
}
