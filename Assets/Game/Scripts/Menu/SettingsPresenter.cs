using System;
using System.Collections.Generic;
using System.Linq;
using AF.Audio;
using AF.Input;
using AF.Localization;
using AF.Save;
using AF.Settings;
using Cysharp.Threading.Tasks;
using HaulHop.UI;
using MessagePipe;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The settings screen: display, channel volumes and language, each row built from what its service offers. A change
    /// applies at once; closing the screen writes the settings to disk.
    /// </summary>
    internal sealed class SettingsPresenter : IUiPanel, IStartable, IDisposable
    {
        private const string GONE = "screen--gone";
        private const string PAGE_HIDDEN = "settings-page--hidden";
        private const string TAB_SELECTED = "tab--selected";

        private readonly UIDocument _document;
        private readonly IDisplaySettings _display;
        private readonly IAudioVolumes _volumes;
        private readonly ILocaleService _locales;
        private readonly ISaveService _save;
        private readonly UiStack _stack;
        private readonly SettingsConfig _config;
        private readonly IDisposable _subscriptions;
        private readonly List<WindowMode> _windowModes = new List<WindowMode>();
        private readonly List<Vector2Int> _resolutions = new List<Vector2Int>();
        private readonly List<int> _frameRates = new List<int>();
        private readonly List<string> _qualityLevels = new List<string>();
        private readonly List<Locale> _languages = new List<Locale>();
        private readonly Dictionary<AudioChannel, Slider> _volumeSliders = new Dictionary<AudioChannel, Slider>();

        private readonly Dictionary<SettingsTab, Button> _tabButtons = new Dictionary<SettingsTab, Button>();
        private readonly Dictionary<SettingsTab, VisualElement> _pages = new Dictionary<SettingsTab, VisualElement>();
        private readonly Dictionary<SettingsTab, Action> _tabClicks = new Dictionary<SettingsTab, Action>();
        private readonly List<SettingsTab> _availableTabs = new List<SettingsTab>();

        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.TAB_PREVIOUS, UiActions.PROMPT_TAB, UiActions.TAB_NEXT, onKeyboard: true),
            new UiPrompt(UiActions.DEFAULTS, UiActions.PROMPT_DEFAULTS, onKeyboard: true),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK),
        };

        private ScreenView _screen;
        private SettingsTab _tab;
        private DropdownField _windowMode;
        private DropdownField _resolution;
        private Toggle _vSync;
        private DropdownField _frameRate;
        private DropdownField _quality;
        private DropdownField _language;
        private Button _defaults;
        private Button _back;

        public SettingsPresenter(UIDocument document, IDisplaySettings display, IAudioVolumes volumes, ILocaleService locales,
            ISaveService save, UiStack stack, SettingsConfig config, InputActionAsset actions, ISubscriber<DisplaySettingsChanged> displayChanged, ISubscriber<AudioVolumeChanged> volumeChanged,
            ISubscriber<LocaleChanged> localeChanged)
        {
            _document = document;
            _display = display;
            _volumes = volumes;
            _locales = locales;
            _save = save;
            _stack = stack;
            _config = config;

            var bag = DisposableBag.CreateBuilder();
            displayChanged.Subscribe(_ => RefreshDisplay()).AddTo(bag);
            volumeChanged.Subscribe(message => RefreshVolume(message.Channel)).AddTo(bag);
            // The bound labels follow the language themselves; the choices built here are written again.
            localeChanged.Subscribe(_ => Refresh()).AddTo(bag);
            // Gamepad shoulders and Q/E change the tab, Y and R reset; only while this screen is the open one.
            actions.FindAction(UiActions.TAB_PREVIOUS, throwIfNotFound: true).Subscribe(_ => StepTab(-1)).AddTo(bag);
            actions.FindAction(UiActions.TAB_NEXT, throwIfNotFound: true).Subscribe(_ => StepTab(1)).AddTo(bag);
            actions.FindAction(UiActions.DEFAULTS, throwIfNotFound: true).Subscribe(_ =>
            {
                if (_stack.Top == this && _tab != SettingsTab.General)
                    ResetToDefaults();
            }).AddTo(bag);
            _subscriptions = bag.Build();
        }

        public VisualElement Root { get; private set; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        /// <summary>The tab bar takes the focus: Left and Right change tab, Down enters the page.</summary>
        public Focusable DefaultFocus =>
            _tabButtons[_availableTabs.Count > 0 ? SettingsTabRule.Step(_availableTabs, _tab, 0) : _tab];

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Start()
        {
            var root = _document.rootVisualElement;
            Root = root.Require<VisualElement>(MenuElements.SETTINGS_SCREEN);
            _screen = new ScreenView(Root);
            AddTab(SettingsTab.Display, root, MenuElements.DISPLAY_TAB, MenuElements.DISPLAY_SECTION);
            AddTab(SettingsTab.Audio, root, MenuElements.AUDIO_TAB, MenuElements.AUDIO_SECTION);
            AddTab(SettingsTab.General, root, MenuElements.GENERAL_TAB, MenuElements.GENERAL_SECTION);
            _windowMode = root.Require<DropdownField>(MenuElements.WINDOW_MODE_FIELD);
            _resolution = root.Require<DropdownField>(MenuElements.RESOLUTION_FIELD);
            _vSync = root.Require<Toggle>(MenuElements.VSYNC_TOGGLE);
            _frameRate = root.Require<DropdownField>(MenuElements.FRAME_RATE_FIELD);
            _quality = root.Require<DropdownField>(MenuElements.QUALITY_FIELD);
            _language = root.Require<DropdownField>(MenuElements.LANGUAGE_FIELD);
            _defaults = root.Require<Button>(MenuElements.DEFAULTS_BUTTON);
            _back = root.Require<Button>(MenuElements.SETTINGS_BACK_BUTTON);
            _volumeSliders[AudioChannels.Master] = root.Require<Slider>(MenuElements.MASTER_VOLUME);
            _volumeSliders[AudioChannels.Music] = root.Require<Slider>(MenuElements.MUSIC_VOLUME);
            _volumeSliders[AudioChannels.Sfx] = root.Require<Slider>(MenuElements.SFX_VOLUME);
            _volumeSliders[AudioChannels.Ui] = root.Require<Slider>(MenuElements.UI_VOLUME);

            _windowMode.RegisterValueChangedCallback(OnWindowModeChosen);
            _resolution.RegisterValueChangedCallback(OnResolutionChosen);
            _vSync.RegisterValueChangedCallback(OnVSyncChosen);
            _frameRate.RegisterValueChangedCallback(OnFrameRateChosen);
            _quality.RegisterValueChangedCallback(OnQualityChosen);
            _language.RegisterValueChangedCallback(OnLanguageChosen);
            foreach (var pair in _volumeSliders)
            {
                var channel = pair.Key;
                pair.Value.RegisterCallback<NavigationMoveEvent>(OnSliderMove, TrickleDown.TrickleDown);
                pair.Value.RegisterValueChangedCallback(change => _volumes.Set(channel, change.newValue));
            }

            Root.RegisterCallback<NavigationMoveEvent>(OnNavigate);
            _defaults.clicked += ResetToDefaults;
            _back.clicked += OnBackClicked;
        }

        public void Show(Focusable focus)
        {
            if (!_screen.IsOpen)
                Refresh();
            _screen.Show(focus ?? DefaultFocus);
        }

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back() => UiBack.Pop;

        /// <summary>The setters change memory only; the screen closing is where the game writes them (Settings.md).</summary>
        public void OnClosed() => _save.SaveGlobal().Forget();

        public void Dispose()
        {
            _subscriptions.Dispose();
            if (_back == null)
                return;
            foreach (var pair in _tabClicks)
                _tabButtons[pair.Key].clicked -= pair.Value;
            Root.UnregisterCallback<NavigationMoveEvent>(OnNavigate);
            foreach (var slider in _volumeSliders.Values)
                slider.UnregisterCallback<NavigationMoveEvent>(OnSliderMove, TrickleDown.TrickleDown);
            _defaults.clicked -= ResetToDefaults;
            _back.clicked -= OnBackClicked;
        }

        private void OnBackClicked() => _stack.Pop();

        /// <summary>Resets the open tab only: its display settings or its channel volumes. The language has no default to return to.</summary>
        private void ResetToDefaults()
        {
            switch (_tab)
            {
                case SettingsTab.Display:
                    _display.ResetToDefaults();
                    break;
                case SettingsTab.Audio:
                    foreach (var channel in _volumeSliders.Keys)
                        _volumes.Set(channel, AudioChannels.DefaultVolume);
                    break;
            }
        }

        private void Refresh()
        {
            if (_screen == null)
                return;
            RefreshDisplay();
            foreach (var channel in _volumeSliders.Keys)
                RefreshVolume(channel);
            Fill(_language, _languages, _locales.Available,
                locale => SettingsFormat.Language(locale.Identifier.CultureInfo, locale.LocaleName), _locales.Current);
        }

        private void AddTab(SettingsTab tab, VisualElement root, string buttonName, string pageName)
        {
            var button = root.Require<Button>(buttonName);
            Action click = () => ShowTab(tab);
            button.clicked += click;
            _tabButtons[tab] = button;
            _pages[tab] = root.Require<VisualElement>(pageName);
            _tabClicks[tab] = click;
        }

        /// <summary>Shows one page and marks its tab; the focus stays where it is.</summary>
        private void ShowTab(SettingsTab tab)
        {
            _tab = tab;
            // The general tab holds the language only, which has no default.
            _defaults.SetEnabled(tab != SettingsTab.General);
            foreach (var pair in _pages)
            {
                pair.Value.EnableInClassList(PAGE_HIDDEN, pair.Key != tab);
                _tabButtons[pair.Key].EnableInClassList(TAB_SELECTED, pair.Key == tab);
            }
        }

        /// <summary>Left and Right on a volume slider move it by the configured step; the built-in step (applied before a bubbling handler could stop it) is fixed.</summary>
        private void OnSliderMove(NavigationMoveEvent move)
        {
            var step = move.direction == NavigationMoveEvent.Direction.Left ? -_config.VolumeStep :
                move.direction == NavigationMoveEvent.Direction.Right ? _config.VolumeStep : 0f;
            if (step == 0f || !(move.currentTarget is Slider slider) || move.target != slider)
                return;
            slider.value = Mathf.Clamp(slider.value + step, slider.lowValue, slider.highValue);
            move.StopPropagation();
            move.PreventDefault();
        }

        /// <summary>The shoulder buttons: the next tab, with the focus following to the tab bar.</summary>
        private void StepTab(int step)
        {
            if (_stack.Top != this || _availableTabs.Count == 0)
                return;
            var next = SettingsTabRule.Step(_availableTabs, _tab, step);
            if (next == _tab)
                return;
            ShowTab(next);
            _tabButtons[next].Focus();
        }

        /// <summary>
        /// Left and Right on a tab change the tab and carry the focus along. Down from a tab enters the page and Up from the page's
        /// first control returns to the tab (the geometry search misses when the page starts beside the tab).
        /// </summary>
        private void OnNavigate(NavigationMoveEvent move)
        {
            if (!(move.target is VisualElement target))
                return;

            var first = SettingsPageFocus.FirstControl(_pages[_tab]);
            if (move.direction == NavigationMoveEvent.Direction.Down && _tabButtons.ContainsValue(target as Button) && first != null)
                Focus(move, first);
            else if (move.direction == NavigationMoveEvent.Direction.Up && target == first)
                Focus(move, _tabButtons[_tab]);
            else
                StepTabOnSide(move);
        }

        private void StepTabOnSide(NavigationMoveEvent move)
        {
            var step = move.direction == NavigationMoveEvent.Direction.Left ? -1 :
                move.direction == NavigationMoveEvent.Direction.Right ? 1 : 0;
            if (step == 0)
                return;
            foreach (var pair in _tabButtons)
            {
                if (pair.Value != move.target)
                    continue;
                var next = SettingsTabRule.Step(_availableTabs, pair.Key, step);
                ShowTab(next);
                Focus(move, _tabButtons[next]);
                return;
            }
        }

        private static void Focus(NavigationMoveEvent move, Focusable element)
        {
            element.Focus();
            move.StopPropagation();
            move.PreventDefault();
        }

        private void RefreshDisplay()
        {
            if (_screen == null)
                return;
            // Without a window there is nothing to show on the display page, so it has no tab.
            _tabButtons[SettingsTab.Display].EnableInClassList(GONE, !_display.HasWindow);
            _availableTabs.Clear();
            foreach (var tab in _tabButtons.Keys.OrderBy(tab => tab))
            {
                if (tab != SettingsTab.Display || _display.HasWindow)
                    _availableTabs.Add(tab);
            }

            ShowTab(SettingsTabRule.Step(_availableTabs, _tab, 0));
            if (!_display.HasWindow)
                return;

            var current = _display.Current;
            Fill(_windowMode, _windowModes, _display.WindowModes, mode => UiText.Get(SettingsFormat.WindowModeKey(mode)), current.WindowMode);
            // The sizes depend on the window mode: read again after every change.
            Fill(_resolution, _resolutions, _display.Resolutions, SettingsFormat.Resolution, current.Resolution);
            Fill(_quality, _qualityLevels, _display.QualityLevels, SettingsFormat.Quality, current.Quality);
            _vSync.SetValueWithoutNotify(current.VSync);
            var unlimited = UiText.Get(UiText.FPS_UNLIMITED);
            Fill(_frameRate, _frameRates, SettingsFormat.FrameRates, limit => SettingsFormat.FrameRate(limit, unlimited),
                current.FrameRateLimit);
            // VSync sets the pace itself: the limit does nothing then.
            _frameRate.SetEnabled(!current.VSync);
        }

        private void RefreshVolume(AudioChannel channel)
        {
            if (_screen != null && _volumeSliders.TryGetValue(channel, out var slider))
                slider.SetValueWithoutNotify(_volumes.Get(channel));
        }

        private static void Fill<T>(DropdownField field, List<T> items, IEnumerable<T> source, Func<T, string> label, T current)
        {
            items.Clear();
            items.AddRange(source);
            field.choices = items.Select(label).ToList();
            var index = items.IndexOf(current);
            field.SetValueWithoutNotify(index >= 0 ? field.choices[index] : string.Empty);
        }

        private void OnWindowModeChosen(ChangeEvent<string> change) => Apply(_windowMode, _windowModes, _display.SetWindowMode);

        private void OnResolutionChosen(ChangeEvent<string> change) => Apply(_resolution, _resolutions, _display.SetResolution);

        private void OnFrameRateChosen(ChangeEvent<string> change) =>
            Apply(_frameRate, _frameRates, _display.SetFrameRateLimit);

        private void OnQualityChosen(ChangeEvent<string> change) => Apply(_quality, _qualityLevels, _display.SetQuality);

        private void OnVSyncChosen(ChangeEvent<bool> change) => _display.SetVSync(change.newValue);

        private void OnLanguageChosen(ChangeEvent<string> change) =>
            Apply(_language, _languages, locale => _locales.Set(locale).Forget());

        private static void Apply<T>(DropdownField field, List<T> items, Action<T> set)
        {
            var index = field.index;
            if (index >= 0 && index < items.Count)
                set(items[index]);
        }
    }
}
