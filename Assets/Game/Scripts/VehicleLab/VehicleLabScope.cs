using AF.Core;
using HaulHop.Crane;
using HaulHop.Network;
using HaulHop.Vehicles;
using MessagePipe;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace HaulHop.VehicleLab
{
    /// <summary>
    /// The vehicle lab's scope: a test ground away from the course where both vehicles and both wheel backends are driven and
    /// compared. Opened from the Editor; not in the build.
    /// </summary>
    public sealed class VehicleLabScope : SceneScope
    {
        [SerializeField, Required, Tooltip("The scene's camera.")]
        private Camera _camera;

        [SerializeField, Required, Tooltip("How the chase camera follows.")]
        private ChaseCameraConfig _chaseCamera;

        [SerializeField, Required, Tooltip("The crane truck.")]
        private VehicleBody _truck;

        [SerializeField, Required, Tooltip("The buggy.")]
        private VehicleBody _buggy;

        [SerializeField, Required, Tooltip("The truck's crane.")]
        private TruckCrane _crane;

        [SerializeField, Required, Tooltip("The debug display.")]
        private UIDocument _hud;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_camera);
            builder.RegisterComponent(_hud);
            builder.RegisterInstance(_chaseCamera);
            builder.RegisterInstance(new VehicleRoster(_truck, _buggy));
            builder.Register<IVehicleInput, VehicleInputReader>(Lifetime.Singleton);
            builder.RegisterComponent(_crane);
            builder.Register<ICraneInput, CraneInputReader>(Lifetime.Singleton);
            builder.RegisterEntryPoint<ChaseCamera>().AsSelf();
            builder.RegisterEntryPoint<VehicleLab>();
            builder.RegisterEntryPoint<VehicleHud>();
            builder.Register<ILinkSource, AlwaysOkLink>(Lifetime.Singleton);
            builder.RegisterEntryPoint<VehicleFx>();
            builder.RegisterEntryPoint<CraneFx>();
        }
    }
}
