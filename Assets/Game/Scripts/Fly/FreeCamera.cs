using System;
using AF.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HaulHop.Fly
{
    /// <summary>
    /// Flies the camera through the course with Move and Look, for walking the course and framing shots. A development tool:
    /// whoever drives the course begins and ends it, and ticks it in between.
    /// </summary>
    internal sealed class FreeCamera : IDisposable
    {
        private const string MOVE = "Gameplay/Move";
        private const string LOOK = "Gameplay/Look";

        private readonly Camera _camera;
        private readonly FreeCameraConfig _config;
        private readonly IInputModeService _input;
        private readonly InputAction _move;
        private readonly InputAction _look;
        private IDisposable _mode;
        private float _yaw;
        private float _pitch;

        public FreeCamera(Camera camera, FreeCameraConfig config, InputActionAsset actions, IInputModeService input)
        {
            _camera = camera;
            _config = config;
            _input = input;
            _move = actions.FindAction(MOVE, throwIfNotFound: true);
            _look = actions.FindAction(LOOK, throwIfNotFound: true);
        }

        /// <summary>Takes the camera over from where it is.</summary>
        public void Begin()
        {
            var angles = _camera.transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x > 180f ? angles.x - 360f : angles.x;
            _mode ??= _input.Request(InputModes.Fly);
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

        public void End()
        {
            _mode?.Dispose();
            _mode = null;
        }

        public void Dispose() => End();
    }
}
