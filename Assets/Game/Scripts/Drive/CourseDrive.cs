using System;
using AF.Core;
using AF.Input;
using Cysharp.Threading.Tasks;
using HaulHop.Course;
using HaulHop.Crane;
using HaulHop.Fly;
using HaulHop.Vehicles;
using MessagePipe;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Drive
{
    /// <summary>
    /// Drives the course on one machine until there is co-op: the player drives one vehicle while the other stays parked and
    /// switches between them. A vehicle that falls off, or is reset, goes back to the furthest checkpoint it has reached. Development builds can leave the vehicles for the free camera. Pause goes back to the menu until there is
    /// a pause menu.
    /// </summary>
    internal sealed class CourseDrive : IStartable, ITickable, IDisposable
    {
        private const string SWITCH_VEHICLE = "Gameplay/SwitchVehicle";
        private const string RESET_VEHICLE = "Gameplay/ResetVehicle";
        private const string FREE_CAMERA = "Gameplay/FreeCamera";
        private const string PAUSE = "Gameplay/Pause";

        private readonly CourseRoot _course;
        private readonly VehicleRoster _vehicles;
        private readonly CourseDriveConfig _config;
        private readonly IVehicleInput _input;
        private readonly TruckCrane _crane;
        private readonly ICraneInput _craneInput;
        private readonly ChaseCamera _chase;
        private readonly FreeCamera _free;
        private readonly IInputModeService _modes;
        private readonly ISceneLoader _scenes;
        private readonly InputAction _switchVehicle;
        private readonly InputAction _resetVehicle;
        private readonly InputAction _freeCamera;
        private readonly InputAction _pause;

        /// <summary>Which checkpoints are a vehicle's and the furthest one it has reached, in the order of the roster.</summary>
        private readonly MarkerKind[] _kinds = { MarkerKind.CheckpointTruck, MarkerKind.CheckpointBuggy };

        private readonly int[] _reached = new int[2];
        private CourseCheckpoints _checkpoints;
        private IDisposable _subscriptions;
        private IDisposable _mode;
        private bool _flying;
        private bool _leaving;

        /// <summary>The roster has to hold the truck first and the buggy second.</summary>
        public CourseDrive(CourseRoot course, VehicleRoster vehicles, CourseDriveConfig config, IVehicleInput input,
            TruckCrane crane, ICraneInput craneInput, ChaseCamera chase, FreeCamera free, InputActionAsset actions,
            IInputModeService modes, ISceneLoader scenes)
        {
            _course = course;
            _vehicles = vehicles;
            _config = config;
            _input = input;
            _crane = crane;
            _craneInput = craneInput;
            _chase = chase;
            _free = free;
            _modes = modes;
            _scenes = scenes;
            _switchVehicle = actions.FindAction(SWITCH_VEHICLE, throwIfNotFound: true);
            _resetVehicle = actions.FindAction(RESET_VEHICLE, throwIfNotFound: true);
            _freeCamera = actions.FindAction(FREE_CAMERA, throwIfNotFound: true);
            _pause = actions.FindAction(PAUSE, throwIfNotFound: true);
        }

        public void Start()
        {
            var layout = CourseLayout.Compute(_course.Config.Spec);
            _checkpoints = new CourseCheckpoints(layout, _config.FallDepth, _config.SpawnLift);
            for (var i = 0; i < _vehicles.All.Length; i++) PutBack(i);

            _mode = _modes.Request(InputModes.Drive);
            var bag = DisposableBag.CreateBuilder();
            _switchVehicle.Subscribe(_ => Switch()).AddTo(bag);
            _resetVehicle.Subscribe(_ => Reset()).AddTo(bag);
            _pause.Subscribe(_ => Leave()).AddTo(bag);
            if (Debug.isDebugBuild) _freeCamera.Subscribe(_ => ToggleFreeCamera()).AddTo(bag);
            _subscriptions = bag.Build();
            _chase.Follow(_vehicles.Active);
        }

        public void Tick()
        {
            if (_flying) _free.Tick();
            var controls = _flying ? VehicleControls.Parked : _input.Read();
            var operating = !_flying && _vehicles.Active.gameObject == _crane.gameObject;
            _crane.Operate(operating ? _craneInput.Read() : CraneControls.Idle);
            for (var i = 0; i < _vehicles.All.Length; i++)
            {
                var vehicle = _vehicles.All[i];
                vehicle.Drive(vehicle == _vehicles.Active ? controls : VehicleControls.Parked);
                var position = vehicle.transform.position;
                _reached[i] = _checkpoints.Reached(_kinds[i], _reached[i], position);
                if (_checkpoints.Fallen(position)) PutBack(i);
            }
        }

        public void Dispose()
        {
            _subscriptions?.Dispose();
            _mode?.Dispose();
        }

        private void PutBack(int index) => _vehicles.All[index].PlaceAt(_checkpoints.Spawn(_kinds[index], _reached[index]));

        private void Switch()
        {
            if (_flying) return;
            _chase.Follow(_vehicles.Next());
        }

        private void Reset()
        {
            if (_flying) return;
            PutBack(Array.IndexOf(_vehicles.All, _vehicles.Active));
        }

        private void ToggleFreeCamera()
        {
            _flying = !_flying;
            if (_flying)
            {
                _chase.Release();
                _free.Begin();
                return;
            }
            _free.End();
            _chase.Follow(_vehicles.Active);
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
