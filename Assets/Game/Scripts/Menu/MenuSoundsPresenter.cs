using System;
using AF.Audio;
using AF.Core;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The menu's interface sounds: focus moved, a button or toggle pressed, back. Heard on the document's root before the
    /// screens act, so the gate is closed by the time they move the focus.
    /// </summary>
    internal sealed class MenuSoundsPresenter : IStartable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly ISounds _sounds;
        private readonly IGameClock _clock;
        private readonly MenuAudioConfig _config;

        private VisualElement _root;
        private UiSoundGate _gate;

        public MenuSoundsPresenter(UIDocument document, ISounds sounds, IGameClock clock, MenuAudioConfig config)
        {
            _document = document;
            _sounds = sounds;
            _clock = clock;
            _config = config;
        }

        public void Start()
        {
            _gate = new UiSoundGate(_config.FocusSilenceSeconds, _clock.Time);
            _root = _document.rootVisualElement;
            _root.RegisterCallback<FocusInEvent>(OnFocus, TrickleDown.TrickleDown);
            _root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _root.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationSubmitEvent>(OnSubmit, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationCancelEvent>(OnCancel, TrickleDown.TrickleDown);
        }

        public void Dispose()
        {
            if (_root == null)
                return;
            _root.UnregisterCallback<FocusInEvent>(OnFocus, TrickleDown.TrickleDown);
            _root.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _root.UnregisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationSubmitEvent>(OnSubmit, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationCancelEvent>(OnCancel, TrickleDown.TrickleDown);
        }

        private void OnFocus(FocusInEvent focus)
        {
            if (_gate.AllowsFocus(_clock.Time))
                _sounds.Play(_config.Focus);
        }

        private void OnPointerDown(PointerDownEvent down) => _gate.Silence(_clock.Time);

        private void OnClick(ClickEvent click) => Press(click.target as VisualElement);

        private void OnSubmit(NavigationSubmitEvent submit) => Press(submit.target as VisualElement);

        private void OnCancel(NavigationCancelEvent cancel) => Play(_config.Back);

        private void Press(VisualElement target)
        {
            for (var element = target; element != null; element = element.parent)
            {
                if (!(element is Button) && !(element is Toggle) && !(element is DropdownField))
                    continue;
                if (element.enabledInHierarchy)
                    Play(IsBack(element.name) ? _config.Back : _config.Confirm);
                return;
            }
        }

        private void Play(SoundCue cue)
        {
            _gate.Silence(_clock.Time);
            _sounds.Play(cue);
        }

        private static bool IsBack(string name) =>
            name == MenuElements.SETTINGS_BACK_BUTTON || name == MenuElements.CREDITS_BACK_BUTTON ||
            name == MenuElements.QUIT_NO_BUTTON || name == HaulHop.Pause.PauseElements.LEAVE_NO;
    }
}
