using HaulHop.Course;
using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEditor;

namespace HaulHop.Tests.Vehicles
{
    /// <summary>The course keeps its own copy of the wheel radii; the vehicles' configs are the truth.</summary>
    public sealed class VehicleSizesTests
    {
        private const string FOLDER = "Assets/Game/Vehicles/";

        [TestCase("Truck.asset", true)]
        [TestCase("Buggy.asset", false)]
        public void TheCourseMeasuresAgainstTheVehiclesWheels(string asset, bool truck)
        {
            var sizes = AssetDatabase.LoadAssetAtPath<VehicleSizes>(FOLDER + "VehicleSizes.asset");
            var config = AssetDatabase.LoadAssetAtPath<VehicleConfig>(FOLDER + asset);
            var box = truck ? sizes.Truck : sizes.Buggy;
            Assert.That(box.wheelRadius, Is.EqualTo(config.WheelRadius).Within(0.001f));
        }
    }
}
