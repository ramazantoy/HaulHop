using System;
using System.Collections.Generic;
using System.Linq;
using AF.Audio;
using AF.Localization;
using AF.Save;
using AF.Settings;
using Cysharp.Threading.Tasks;
using MessagePipe;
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
    internal sealed class SettingsPresenter : IMenuPanel, IStartable, IDisposable
    {
        private const string GONE = "screen--gone";

        private readonly UIDocument _document;
        private readonly IDisplaySettings _display;
        private readonly IAudioVolumes _volumes;
        private readonly ILocaleService _locales;
        private readonly ISaveService _save;
        private readonly IDisposable _subscriptions;
        private readonly List<WindowMode> _windowModes = new List<WindowMode>();
        private readonly List<Vector2Int> _resolutions = new List<Vector2Int>();
        private readonly List<int> _frameRates = new List<int>();
        private readonly List<string> _qualityLevels = new List<string>();
        private readonly List<Locale> _languages = new List<Locale>();
        private readonly Dictionary<AudioChannel, Slider> _volumeSliders = new Dictionary<AudioChannel, Slider>();

        private ScreenView _screen;
        private VisualElement _displaySection;
        private DropdownField _windowMode;
        private DropdownField _resolution;
        private Toggle _vSync;
        private DropdownField _frameRate;
        private DropdownField _quality;
        private DropdownField _language;
        private Button _defaults;
        private Button _back;

        public SettingsPresenter(UIDocument document, IDisplaySettings display, IAudioVolumes volumes, ILocaleService locales,
            ISaveService save, ISubscriber<DisplaySettingsChanged> displayChanged, ISubscriber<AudioVolumeChanged> volumeChanged,
            ISubscriber<LocaleChanged> localeChanged)
        {
            _document = document;
            _display = display;
            _volumes = volumes;
            _locales = locales;
            _save = save;

            var bag = DisposableBag.CreateBuilder();
            displayChanged.Subscribe(_ => RefreshDisplay()).AddTo(bag);
            volumeChanged.Subscribe(message => RefreshVolume(message.Channel)).AddTo(bag);
            // The bound labels follow the language themselves; the choices built here are written again.
            localeChanged.Subscribe(_ => Refresh()).AddTo(bag);
            _subscriptions = bag.Build();
        }

        public event Action Closed;

        public bool IsOpen => _screen?.IsOpen ?? false;

        public void Start()
        {
            var root = _document.rootVisualElement;
            _screen = new ScreenView(root.Require<VisualElement>(MenuElements.SETTINGS_SCREEN));
            _displaySection = root.Require<VisualElement>(MenuElements.DISPLAY_SECTION);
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
                pair.Value.RegisterValueChangedCallback(change => _volumes.Set(channel, change.newValue));
            }

            _defaults.clicked += ResetToDefaults;
            _back.clicked += Close;
        }

        public void Open()
        {
            Refresh();
            _screen.Show(_display.HasWindow ? _windowMode : _volumeSliders[AudioChannels.Master]);
        }

        public void Close()
        {
            if (!IsOpen)
                return;
            _screen.Hide();
            // The setters change memory only; the screen closing is where the game writes them (Settings.md).
            _save.SaveGlobal().Forget();
            Closed?.Invoke();
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
            if (_back == null)
                return;
            _defaults.clicked -= ResetToDefaults;
            _back.clicked -= Close;
        }

        /// <summary>Display settings and channel volumes; the language stays.</summary>
        private void ResetToDefaults()
        {
            _display.ResetToDefaults();
            foreach (var channel in _volumeSliders.Keys)
                _volumes.Set(channel, AudioChannels.DefaultVolume);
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

        private void RefreshDisplay()
        {
            if (_screen == null)
                return;
            _displaySection.EnableInClassList(GONE, !_display.HasWindow);
            if (!_display.HasWindow)
                return;

            var current = _display.Current;
            Fill(_windowMode, _windowModes, _display.WindowModes, mode => UiText.Get(SettingsFormat.WindowModeKey(mode)), current.WindowMode);
            // The sizes depend on the window mode: read again after every change.
            Fill(_resolution, _resolutions, _display.Resolutions, SettingsFormat.Resolution, current.Resolution);
            Fill(_quality, _qualityLevels, _display.QualityLevels, level => level, current.Quality);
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
