using AF.Core.Editor;
using HaulHop.Course;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HaulHop.Editor
{
    /// <summary>A course that was never built, that its config has moved on from, or that breaks the course rules for the vehicles.</summary>
    public sealed class CourseValidator : IValidator
    {
        public void ValidateScene(Scene scene, ValidationReport report)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var course in root.GetComponentsInChildren<CourseRoot>(true)) Check(course, scene.path, report);
            }
        }

        internal static void Check(CourseRoot course, string location, ValidationReport report)
        {
            if (course.Config == null || course.Vehicles == null) return;
            if (!course.IsBuilt) report.Error($"{location}: the course was never built. Press Rebuild on the Course object.", course);
            else if (course.IsStale) report.Error($"{location}: the course config has changed since it was built. Press Rebuild on the Course object.", course);
            foreach (var issue in CourseRules.Validate(course.Config.Spec, course.Vehicles.Truck, course.Vehicles.Buggy, course.Vehicles.Limits))
            {
                report.Error($"{location}: {issue}", course);
            }
        }
    }
}
