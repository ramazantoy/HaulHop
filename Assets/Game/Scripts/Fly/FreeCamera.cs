using System;
using AF.Core;
using AF.Input;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Fly
{
    /// <summary>
    /// Flies the camera through the course with Move and Look, for walking the course before the vehicles exist and for framing
    /// shots later. Development builds only (the scope registers it). Pause goes back to the menu until there is a pause menu.
    /// </summary>
    internal sealed class FreeCamera : IStartable, ITickable, IDisposable
    {
        private const string MOVE = "Gameplay/Move";
        private const string LOOK = "Gameplay/Look";
        private const string PAUSE = "Gameplay/Pause";

        private readonly Camera _camera;
        private readonly FreeCameraConfig _config;
        private readonly IInputModeService _input;
        private readonly ISceneLoader _scenes;
        private readonly InputAction _move;
        private readonly InputAction _look;
        private readonly InputAction _pause;
        private IDisposable _mode;
        private IDisposable _pauseSubscription;
        private float _yaw;
        private float _pitch;
        private bool _leaving;

        public FreeCamera(Camera camera, FreeCameraConfig config, InputActionAsset actions, IInputModeService input, ISceneLoader scenes)
        {
            _camera = camera;
            _config = config;
            _input = input;
            _scenes = scenes;
            _move = actions.FindAction(MOVE, throwIfNotFound: true);
            _look = actions.FindAction(LOOK, throwIfNotFound: true);
            _pause = actions.FindAction(PAUSE, throwIfNotFound: true);
        }

        public void Start()
        {
            var angles = _camera.transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x > 180f ? angles.x - 360f : angles.x;
            _mode = _input.Request(InputModes.Fly);
            _pauseSubscription = _pause.Subscribe(_ => Leave());
        }

        public void Tick()
        {
            var transform = _camera.transform;
            var look = _look.ReadValue<Vector2>();
            var fromMouse = _look.activeControl?.device is Pointer;
            var degrees = fromMouse ? _config.MouseDegreesPerPixel : _config.StickDegreesPerSecond * Time.unscaledDeltaTime;
            (_yaw, _pitch) = FlyLook.Turn(_yaw, _pitch, look, degrees, _config.PitchLimit);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position += FlyLook.Move(transform.rotation, _move.ReadValue<Vector2>(), _config.MoveSpeed, Time.unscaledDeltaTime);
        }

        public void Dispose()
        {
            _pauseSubscription?.Dispose();
            _mode?.Dispose();
        }

        private void Leave()
        {
            if (_leaving) return;
            _leaving = true;
            // This scene is replaced; nothing here is touched after the load.
            _scenes.Load<MenuState>(Scenes.Menu).Forget();
        }
    }
}
