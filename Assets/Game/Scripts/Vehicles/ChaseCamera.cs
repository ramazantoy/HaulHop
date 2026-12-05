using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Follows a vehicle from behind. Look turns the camera around it; after a pause it swings back behind. A sphere cast keeps
    /// it out of walls; moving bodies (the vehicles) do not push it in.
    /// </summary>
    public sealed class ChaseCamera : ILateTickable
    {
        private const string LOOK = "Gameplay/Look";

        private readonly Camera _camera;
        private readonly ChaseCameraConfig _config;
        private readonly InputAction _look;
        private readonly RaycastHit[] _hits = new RaycastHit[16];
        private VehicleBody _target;
        private float _yaw;
        private float _orbitYaw;
        private float _orbitPitch;
        private float _idle;
        private Vector3 _position;

        public ChaseCamera(Camera camera, ChaseCameraConfig config, InputActionAsset actions)
        {
            _camera = camera;
            _config = config;
            _look = actions.FindAction(LOOK, throwIfNotFound: true);
        }

        /// <summary>Follows another vehicle, jumping straight behind it.</summary>
        public void Follow(VehicleBody target)
        {
            _target = target;
            _yaw = Heading(target.transform, 0f);
            _orbitYaw = 0f;
            _orbitPitch = 0f;
            _position = Desired(Pivot(), out _);
            Place(_position);
        }

        /// <summary>Stops following: the camera is left where it is for someone else to move.</summary>
        public void Release() => _target = null;

        public void LateTick()
        {
            if (_target == null) return;
            var dt = Time.deltaTime;
            Orbit(dt);
            _yaw = Mathf.LerpAngle(_yaw, Heading(_target.transform, _yaw), Sharp(_config.YawSharpness, dt));
            var desired = Desired(Pivot(), out _);
            _position = Vector3.Lerp(_position, desired, Sharp(_config.FollowSharpness, dt));
            Place(_position);
        }

        private void Orbit(float dt)
        {
            var look = _look.ReadValue<Vector2>();
            var fromMouse = _look.activeControl?.device is Pointer;
            var degrees = fromMouse ? _config.MouseDegreesPerPixel : _config.StickDegreesPerSecond * dt;
            if (look.sqrMagnitude > 0.0001f)
            {
                _idle = 0f;
                _orbitYaw = Mathf.Repeat(_orbitYaw + look.x * degrees + 180f, 360f) - 180f;
                _orbitPitch = Mathf.Clamp(_orbitPitch - look.y * degrees, _config.MinPitch - _config.Pitch, _config.MaxPitch - _config.Pitch);
                return;
            }
            _idle += dt;
            if (_idle < _config.ReturnDelay) return;
            var t = Sharp(_config.ReturnSharpness, dt);
            _orbitYaw = Mathf.Lerp(_orbitYaw, 0f, t);
            _orbitPitch = Mathf.Lerp(_orbitPitch, 0f, t);
        }

        private Vector3 Pivot() => _target.transform.position + Vector3.up * _target.Config.CameraLookHeight;

        private Vector3 Desired(Vector3 pivot, out Quaternion rotation)
        {
            rotation = Quaternion.Euler(_config.Pitch + _orbitPitch, _yaw + _orbitYaw, 0f);
            return pivot + rotation * Vector3.back * _target.Config.CameraDistance;
        }

        /// <summary>Puts the camera at the position, pulled in front of any wall between it and the vehicle.</summary>
        private void Place(Vector3 position)
        {
            var pivot = Pivot();
            var offset = position - pivot;
            var distance = offset.magnitude;
            if (distance > 0.001f)
            {
                var direction = offset / distance;
                var hitCount = Physics.SphereCastNonAlloc(pivot, _config.CollisionRadius, direction, _hits, distance, ~0, QueryTriggerInteraction.Ignore);
                var clear = distance;
                for (var i = 0; i < hitCount; i++)
                {
                    if (_hits[i].rigidbody != null || _hits[i].distance <= 0f) continue;
                    clear = Mathf.Min(clear, _hits[i].distance);
                }
                position = pivot + direction * Mathf.Max(Mathf.Min(_config.MinDistance, distance), clear);
            }
            _camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(pivot - position));
        }

        /// <summary>The vehicle's heading (degrees), or <paramref name="fallback"/> when it points straight up or down.</summary>
        private static float Heading(Transform target, float fallback)
        {
            var forward = target.forward;
            forward.y = 0f;
            return forward.sqrMagnitude < 0.01f ? fallback : Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        }

        private static float Sharp(float sharpness, float dt) => 1f - Mathf.Exp(-sharpness * dt);
    }
}
