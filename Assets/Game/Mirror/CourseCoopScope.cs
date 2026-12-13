using AF.Core;
using HaulHop.Course;
using HaulHop.Drive;
using HaulHop.Stations;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// The course as the two players' scene: everything the network trial has, on the real course, with its mechanisms and with
    /// vehicles that go back to their last checkpoint.
    /// </summary>
    public sealed class CourseCoopScope : NetLabScope
    {
        [SerializeField, Required, Tooltip("The course the scene shows.")]
        private CourseRoot _course;

        [SerializeField, Required, Tooltip("How vehicles are put back on the course.")]
        private CourseDriveConfig _drive;

        [SerializeField, Required, Tooltip("How the course's mechanisms work.")]
        private StationsConfig _stationsConfig;

        [SerializeField, Required, Tooltip("What the course's mechanisms are doing, on the network.")]
        private NetStations _stations;

        protected override void RegisterWorld(IContainerBuilder builder)
        {
            builder.RegisterComponent(_course);
            builder.RegisterComponent(_stations);
            builder.RegisterInstance(_drive);
            builder.RegisterInstance(_stationsConfig);
            builder.Register<CourseRespawn>(Lifetime.Singleton).As<IRespawn>().AsSelf();
            builder.Register<IHudLines, CourseHudLines>(Lifetime.Singleton);
            builder.Register<StationsDrive>(Lifetime.Singleton);
            builder.RegisterEntryPoint<NetStationsDrive>();
        }
    }
}
