using System;
using System.Collections.Generic;
using AF.Core;
using AF.Input;
using AF.Localization;
using HaulHop.Menu;
using HaulHop.Network;
using MessagePipe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>
    /// The controls of the vehicle the player drives, in a column at the left middle of the screen: each line is the pictures of the
    /// keys or buttons of the device in use and what they do ("[W][S] Gas / Brake"). A truck shows its crane, a buggy its jump and
    /// nitro. It follows the seat, the device (after a short hold, like the menu's hints), the keyboard layout, rebinds and the language.
    /// </summary>
    public sealed class ControlHints : IStartable, ITickable, IDisposable
    {
        private const string ROOT = "controlHints";
        private const string HIDDEN = "hints--hidden";
        private const string ROW = "hint";
        private const string ICON = "hint__icon";
        private const string KEY_CAP = "hint__cap";
        private const string KEY_TEXT = "hint__cap-text";
        private const string LABEL = "hint__label";

        private readonly UIDocument _document;
        private readonly ISeatSource _seat;
        private readonly ICoopPause _pause;
        private readonly IControlSchemeTracker _schemes;
        private readonly IGameClock _clock;
        private readonly InputActionAsset _actions;
        private readonly PromptIcons _icons;
        private readonly IDisposable _subscriptions;
        private readonly List<PromptIcon> _resolved = new List<PromptIcon>();

        private VisualElement _column;
        private DeviceDebounce<InputDevice> _debounce;
        private InputDevice _device;
        private PromptFamily _family = PromptFamily.Keyboard;
        private Seat _shownSeat = (Seat)255;
        private bool _dirty = true;

        public ControlHints(UIDocument document, ISeatSource seat, ICoopPause pause, IControlSchemeTracker schemes, IGameClock clock, InputActionAsset actions,
            PromptIcons icons, ISubscriber<BindingsChanged> bindingsChanged, ISubscriber<LocaleChanged> localeChanged)
        {
            _document = document;
            _seat = seat;
            _pause = pause;
            _schemes = schemes;
            _clock = clock;
            _actions = actions;
            _icons = icons;

            var bag = DisposableBag.CreateBuilder();
            bindingsChanged.Subscribe(_ => _dirty = true).AddTo(bag);
            localeChanged.Subscribe(_ => _dirty = true).AddTo(bag);
            _subscriptions = bag.Build();
        }

        public void Start()
        {
            _column = _document.rootVisualElement.Require<VisualElement>(ROOT);
            _device = CurrentDevice();
            _debounce = new DeviceDebounce<InputDevice>(_icons.DeviceHoldSeconds, _device);
            InputSystem.onDeviceChange += OnDeviceChange;
        }

        public void Tick()
        {
            var device = _debounce.Update(CurrentDevice(), _clock.Time);
            if (device != _device)
            {
                _device = device;
                _dirty = true;
            }

            // The pause menu has the screen: no hints behind it.
            _column.EnableInClassList(HIDDEN, _pause.IsOpen);

            // The seat is known once the network has put the player in a vehicle.
            if (_seat.Seat != _shownSeat)
                _dirty = true;
            if (_dirty)
                Rebuild();
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
            InputSystem.onDeviceChange -= OnDeviceChange;
        }

        private InputDevice CurrentDevice() => _schemes.Device ?? (_schemes.UsesMouse ? null : Gamepad.current);

        private void OnDeviceChange(InputDevice device, InputDeviceChange change) => _dirty = true;

        private void Rebuild()
        {
            _dirty = false;
            _shownSeat = _seat.Seat;
            _family = PromptFamilyRule.From(_device);
            _column.Clear();
            var index = 0;
            foreach (var hint in ControlHintSets.For(_shownSeat))
            {
                var row = Row(hint);
                // Three plate drawings in turn, so neighbours differ (USS has no nth-child).
                if (index % 3 == 1)
                    row.AddToClassList("hint--b");
                else if (index % 3 == 2)
                    row.AddToClassList("hint--c");
                _column.Add(row);
                index++;
            }
        }

        private VisualElement Row(ControlHint hint)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(ROW);
            var action = _actions.FindAction(hint.ActionPath, throwIfNotFound: true);
            PromptIconResolver.Resolve(action, _family, _icons, _resolved);
            foreach (var icon in _resolved)
                row.Add(PromptIconView.Create(icon, _icons.BlankKey, ICON, KEY_CAP, KEY_TEXT));
            var label = new Label(UiText.Get(hint.LabelKey)) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(LABEL);
            row.Add(label);
            return row;
        }
    }
}
