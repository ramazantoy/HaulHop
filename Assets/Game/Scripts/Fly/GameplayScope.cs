using AF.Core;
using HaulHop.Course;
using HaulHop.Crane;
using HaulHop.Drive;
using HaulHop.Network;
using HaulHop.Vehicles;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Fly
{
    /// <summary>The gameplay scene's scope: the course, both vehicles on it and the cameras that watch them.</summary>
    public sealed class GameplayScope : SceneScope
    {
        [SerializeField, Required, Tooltip("The scene's camera.")]
        private Camera _camera;

        [SerializeField, Required, Tooltip("How the free camera flies.")]
        private FreeCameraConfig _freeCamera;

        [SerializeField, Required, Tooltip("The course the scene shows.")]
        private CourseRoot _course;

        [SerializeField, Required, Tooltip("How the chase camera follows.")]
        private ChaseCameraConfig _chaseCamera;

        [SerializeField, Required, Tooltip("How vehicles are put back on the course.")]
        private CourseDriveConfig _drive;

        [SerializeField, Required, Tooltip("The crane truck.")]
        private VehicleBody _truck;

        [SerializeField, Required, Tooltip("The buggy.")]
        private VehicleBody _buggy;

        [SerializeField, Required, Tooltip("The truck's crane.")]
        private TruckCrane _crane;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_camera);
            builder.RegisterComponent(_course);
            builder.RegisterInstance(_freeCamera);
            builder.RegisterInstance(_chaseCamera);
            builder.RegisterInstance(_drive);
            builder.RegisterInstance(new VehicleRoster(_truck, _buggy));
            builder.Register<IVehicleInput, VehicleInputReader>(Lifetime.Singleton);
            builder.RegisterComponent(_crane);
            builder.Register<ICraneInput, CraneInputReader>(Lifetime.Singleton);
            builder.Register<FreeCamera>(Lifetime.Singleton);
            builder.RegisterEntryPoint<ChaseCamera>().AsSelf();
            builder.RegisterEntryPoint<CourseDrive>();
            builder.Register<ILinkSource, AlwaysOkLink>(Lifetime.Singleton);
            builder.RegisterEntryPoint<VehicleFx>();
            builder.RegisterEntryPoint<CraneFx>();
        }
    }
}
