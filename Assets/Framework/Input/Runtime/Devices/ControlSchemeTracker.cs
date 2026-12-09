using System;
using System.Linq;
using MessagePipe;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using VContainer;

namespace AF.Input
{
    public sealed class ControlSchemeTracker : IControlSchemeTracker, IDisposable
    {
        private readonly InputActionAsset _actions;
        private readonly IPublisher<ControlSchemeChanged> _changed;
        private readonly Func<InputDevice, bool> _counts;
        private readonly Action<object, InputActionChange> _onActionChange;
        private readonly IDisposable _anyButton;

        [Inject]
        public ControlSchemeTracker(InputActionAsset actions, IPublisher<ControlSchemeChanged> changed)
            : this(actions, changed, device => device.native)
        {
        }

        // Tests count the devices they add themselves, which the Input System marks as created by script.
        internal ControlSchemeTracker(InputActionAsset actions, IPublisher<ControlSchemeChanged> changed, Func<InputDevice, bool> counts)
        {
            _actions = actions;
            _changed = changed;
            _counts = counts;

            var devices = InputSystem.devices.Where(counts).ToList();
            foreach (var scheme in actions.controlSchemes)
            {
                using var match = scheme.PickDevicesFrom(devices);
                if (!match.isSuccessfulMatch)
                    continue;
                Set(scheme);
                break;
            }

            _onActionChange = OnActionChange;
            InputSystem.onActionChange += _onActionChange;

            // Button presses are seen even while no action of the current mode listens to the device (a mode that has no
            // keyboard binding for the pressed key, or a stick that keeps the shared action busy).
            _anyButton = InputSystem.onAnyButtonPress.Call(control => Consider(control.device));
        }

        public string Current { get; private set; }
        public InputDevice Device { get; private set; }
        public bool UsesMouse { get; private set; } = true;

        public void Dispose()
        {
            InputSystem.onActionChange -= _onActionChange;
            _anyButton?.Dispose();
        }

        private void OnActionChange(object target, InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed || target is not InputAction action || action.actionMap?.asset != _actions)
                return;

            // Pointer actions perform on every mouse move; only a different device can change the scheme.
            Consider(action.activeControl?.device);
        }

        private void Consider(InputDevice device)
        {
            if (device == null || device == Device || !_counts(device))
                return;

            // With the other connected devices: a scheme that needs a keyboard and a mouse matches neither of them alone.
            var connected = InputSystem.devices.Where(_counts).ToList();
            var scheme = InputControlScheme.FindControlSchemeForDevices(connected, _actions.controlSchemes, mustIncludeDevice: device);
            if (scheme == null)
                return;

            // Only a device that resolved to a scheme becomes the current one, or its next input would be skipped as "same device".
            Device = device;
            if (scheme.Value.name == Current)
                return;

            var previous = Current;
            Set(scheme.Value);
            _changed.Publish(new ControlSchemeChanged(previous, Current));
        }

        private void Set(InputControlScheme scheme)
        {
            Current = scheme.name;
            UsesMouse = scheme.deviceRequirements.Any(requirement =>
            {
                var layout = InputControlPath.TryGetDeviceLayout(requirement.controlPath);
                return layout != null && InputSystem.IsFirstLayoutBasedOnSecond(layout, "Mouse");
            });
        }
    }
}
