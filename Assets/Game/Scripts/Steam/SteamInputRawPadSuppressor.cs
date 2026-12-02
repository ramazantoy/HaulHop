using System;
using System.Collections.Generic;
using System.Threading;
using AF.Core;
using AF.Input;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Steamworks;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Steam
{
    /// <summary>
    /// Silences the raw PlayStation pad while Steam Input hands the game its virtual XInput twin (<see cref="RawPadRule"/>), and
    /// brings it back when Steam Input lets go. Evaluated once the boot is done (the Steam backend starts the API in its first
    /// boot step), when a pad is added or removed, and when the control scheme changes: Steam can register its handles after the
    /// device appears, and the first real input is the moment that is certain to be seen.
    /// </summary>
    public sealed class SteamInputRawPadSuppressor : IAsyncStartable, IDisposable
    {
        private readonly IAppBoot _boot;
        private readonly ISubscriber<ControlSchemeChanged> _schemeChanged;
        private readonly InputHandle_t[] _handles = new InputHandle_t[Constants.STEAM_INPUT_MAX_COUNT];
        private readonly List<InputDevice> _suppressed = new List<InputDevice>();
        private readonly List<Gamepad> _pads = new List<Gamepad>();
        private IDisposable _schemeSubscription;
        private bool _steamInputStarted;
        private bool _evaluating;
        private bool _disposed;

        public SteamInputRawPadSuppressor(IAppBoot boot, ISubscriber<ControlSchemeChanged> schemeChanged)
        {
            _boot = boot;
            _schemeChanged = schemeChanged;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _boot.WaitReady(cancellation);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                // AppBoot has logged the failed step; Steam is not there then.
                return;
            }

            if (_disposed)
                return;
            InputSystem.onDeviceChange += OnDeviceChange;
            _schemeSubscription = _schemeChanged.Subscribe(_ => Evaluate());
            Evaluate();
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            InputSystem.onDeviceChange -= OnDeviceChange;
            _schemeSubscription?.Dispose();
            // Managed only, no Steam call (the API may be shut down by now): the pads must not stay silent after this.
            Restore();
        }

        private void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (_evaluating || !(device is Gamepad))
                return;
            if (change == InputDeviceChange.Added || change == InputDeviceChange.Removed || change == InputDeviceChange.Reconnected ||
                change == InputDeviceChange.Disconnected)
                Evaluate();
        }

        private void Evaluate()
        {
            if (_evaluating || _disposed)
                return;
            _evaluating = true;
            try
            {
                _pads.Clear();
                _pads.AddRange(Gamepad.all);
                if (RawPadRule.ShouldSuppress(SteamManagesAPad(), _pads))
                    Suppress();
                else
                    Restore();
            }
            finally
            {
                _evaluating = false;
            }
        }

        // Steamworks.NET throws while the API is not started (the Editor without Steam, a refused launch): then Steam manages nothing.
        private bool SteamManagesAPad()
        {
            try
            {
                if (!_steamInputStarted)
                {
                    SteamInput.Init(false);
                    SteamInput.RunFrame();
                    _steamInputStarted = true;
                }

                // A game without an action manifest can get 0 from GetConnectedControllers while the virtual pad is active;
                // GetControllerForGamepadIndex is the call for emulated pads, GetConnectedControllers the fallback.
                for (var i = 0; i < 4; i++)
                {
                    if (SteamInput.GetControllerForGamepadIndex(i).m_InputHandle != 0)
                        return true;
                }

                return SteamInput.GetConnectedControllers(_handles) > 0;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private void Suppress()
        {
            foreach (var pad in _pads)
            {
                if (!RawPadRule.IsRawPlayStationPad(pad) || !pad.enabled)
                    continue;
                InputSystem.DisableDevice(pad);
                _suppressed.Add(pad);
                Log.Info($"Steam Input is active: the raw {pad.displayName} is silenced, its virtual XInput pad is used.");
            }
        }

        private void Restore()
        {
            foreach (var device in _suppressed)
            {
                if (device == null || !device.added)
                    continue;
                InputSystem.EnableDevice(device);
                Log.Info($"Steam Input let go: the raw {device.displayName} is back.");
            }

            _suppressed.Clear();
        }
    }
}
