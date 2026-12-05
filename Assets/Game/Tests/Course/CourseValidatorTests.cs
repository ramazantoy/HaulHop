using System.Linq;
using AF.Core.Editor;
using HaulHop.Course;
using HaulHop.Editor;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CourseValidatorTests
    {
        private GameObject _object;
        private CourseRoot _course;
        private CourseConfig _config;

        [SetUp]
        public void SetUp()
        {
            _object = new GameObject("Course");
            _course = _object.AddComponent<CourseRoot>();
            _config = ScriptableObject.CreateInstance<CourseConfig>();
            // The nine-station course: it has the stations these tests tamper with.
            CourseTestHelper.Set(_config, "_spec", CourseSpec.Default());
            CourseTestHelper.Set(_course, "_config", _config);
            CourseTestHelper.Set(_course, "_vehicles", ScriptableObject.CreateInstance<VehicleSizes>());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_object);
            Object.DestroyImmediate(_config);
        }

        private void MarkBuilt() => _course.MarkBuilt(CourseLayout.Compute(_config.Spec).Hash);

        private ValidationReport Check()
        {
            var report = new ValidationReport();
            CourseValidator.Check(_course, "Gameplay.unity", report);
            return report;
        }

        [Test]
        public void ACourseThatWasNeverBuiltIsAnError() =>
            Assert.That(Check().Issues.Select(i => i.Message), Has.Some.Contains("never built"));

        [Test]
        public void ACourseBuiltFromTheCurrentConfigIsClean()
        {
            MarkBuilt();
            Assert.That(Check().ErrorCount, Is.EqualTo(0));
        }

        [Test]
        public void ACourseWhoseConfigChangedSinceTheBuildIsAnError()
        {
            MarkBuilt();
            CourseTestHelper.Set(CourseTestHelper.Station<ChasmSettings>(_config.Spec), "_gapDepth", 25f);
            Assert.That(Check().Issues.Select(i => i.Message), Has.Some.Contains("has changed"));
        }

        [Test]
        public void ARuleBreakingCourseIsAnError()
        {
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(_config.Spec), "_tunnelHeight", 3.5f);
            MarkBuilt();
            Assert.That(Check().Issues.Select(i => i.Message), Has.Some.Contains(nameof(CourseIssueKind.TunnelFitsTruck)));
        }
    }
}
