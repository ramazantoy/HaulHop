using System;
using System.Collections.Generic;
using AF.Core;
using AF.Input;
using AF.Localization;
using HaulHop.Menu;
using MessagePipe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>
    /// The row of button hints at the bottom of the screen: what the open panel's buttons do, drawn with the pictures of the device
    /// the player is using. It follows the open panel, the device (a PlayStation pad after an Xbox one, the keyboard after a pad),
    /// the keyboard layout, rebinds and the language.
    /// </summary>
    internal sealed class UiPromptBar : IStartable, ITickable, IDisposable
    {
        private const string PROMPT = "prompt";
        private const string ICON = "prompt__icon";
        private const string KEY_CAP = "prompt__cap";
        private const string KEY_TEXT = "prompt__cap-text";
        private const string LABEL = "prompt__label";

        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private readonly IControlSchemeTracker _schemes;
        private readonly IGameClock _clock;
        private readonly InputActionAsset _actions;
        private readonly PromptIcons _icons;
        private readonly IDisposable _subscriptions;
        private readonly List<PromptIcon> _resolved = new List<PromptIcon>();

        private VisualElement _bar;
        private DeviceDebounce<InputDevice> _debounce;
        private InputDevice _device;
        private PromptFamily _family = PromptFamily.Keyboard;
        private bool _dirty = true;

        public UiPromptBar(UIDocument document, UiStack stack, IControlSchemeTracker schemes, IGameClock clock, InputActionAsset actions, PromptIcons icons,
            ISubscriber<BindingsChanged> bindingsChanged, ISubscriber<LocaleChanged> localeChanged)
        {
            _document = document;
            _stack = stack;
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
            _bar = _document.rootVisualElement.Require<VisualElement>(MenuElements.PROMPT_BAR);
            _device = CurrentDevice();
            _debounce = new DeviceDebounce<InputDevice>(_icons.DeviceHoldSeconds, _device);
            _stack.Changed += MarkDirty;
            // The keyboard layout changing (the player switches to AZERTY) and devices coming and going reach the callback; the
            // work is done in Tick, on the main thread, once.
            InputSystem.onDeviceChange += OnDeviceChange;
        }

        public void Tick()
        {
            // The tracker reports a change of control scheme, not a change between two gamepads. A device that keeps flipping with
            // another (noise, an emulated mouse beside a real pad) is not followed until it has held for a moment.
            var device = _debounce.Update(CurrentDevice(), _clock.Time);
            if (device != _device)
            {
                Log.Info($"Prompt device: {Describe(_device)} -> {Describe(device)}");
                _device = device;
                _dirty = true;
            }

            if (_dirty)
                Rebuild();
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
            _stack.Changed -= MarkDirty;
            InputSystem.onDeviceChange -= OnDeviceChange;
        }

        private static string Describe(InputDevice device) => device == null ? "none" : $"{device.displayName} ({device.layout})";

        private InputDevice CurrentDevice() => _schemes.Device ?? (_schemes.UsesMouse ? null : Gamepad.current);

        private void MarkDirty() => _dirty = true;

        private void OnDeviceChange(InputDevice device, InputDeviceChange change) => _dirty = true;

        private void Rebuild()
        {
            _dirty = false;
            _family = PromptFamilyRule.From(_device);
            _bar.Clear();

            var top = _stack.Top;
            if (top == null)
                return;

            foreach (var prompt in top.Prompts)
            {
                if (_family != PromptFamily.Keyboard || prompt.OnKeyboard)
                    AddPrompt(prompt);
            }
        }

        private void AddPrompt(UiPrompt prompt)
        {
            var row = new VisualElement();
            row.AddToClassList(PROMPT);
            AddIcons(row, prompt.ActionPath);
            if (prompt.SecondActionPath != null)
                AddIcons(row, prompt.SecondActionPath);

            var label = new Label(UiText.Get(prompt.LabelKey));
            label.AddToClassList(LABEL);
            row.Add(label);
            _bar.Add(row);
        }

        private void AddIcons(VisualElement row, string actionPath)
        {
            var action = _actions.FindAction(actionPath, throwIfNotFound: true);
            PromptIconResolver.Resolve(action, _family, _icons, _resolved);
            foreach (var icon in _resolved)
                row.Add(Draw(icon));
        }

        private VisualElement Draw(PromptIcon icon)
        {
            if (icon.Sprite != null)
            {
                var image = new Image { sprite = icon.Sprite, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                image.AddToClassList(ICON);
                return image;
            }

            // No picture for this control: the blank key with its name on it.
            var cap = new Image { sprite = _icons.BlankKey, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            cap.AddToClassList(ICON);
            cap.AddToClassList(KEY_CAP);
            var text = new Label(icon.Text) { pickingMode = PickingMode.Ignore };
            text.AddToClassList(KEY_TEXT);
            cap.Add(text);
            return cap;
        }
    }
}
