using AF.Core;
using HaulHop.Course;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Fly
{
    /// <summary>The gameplay scene's scope. For now: the course and, in development builds, the free camera that flies through it.</summary>
    public sealed class GameplayScope : SceneScope
    {
        [SerializeField, Required, Tooltip("The scene's camera.")]
        private Camera _camera;

        [SerializeField, Required, Tooltip("How the free camera flies.")]
        private FreeCameraConfig _freeCamera;

        [SerializeField, Required, Tooltip("The course the scene shows. Kept here so the scope sees it is there.")]
        private CourseRoot _course;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_camera);
            builder.RegisterInstance(_freeCamera);
            builder.RegisterComponent(_course);
            if (Debug.isDebugBuild) builder.RegisterEntryPoint<FreeCamera>();
        }
    }
}
