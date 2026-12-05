using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The size of the two vehicles the course is measured against, taken from their models: height from the ground to the
    /// highest part, length of what stands on the ground (the folded crane reaches past the truck's nose, above head height).
    /// </summary>
    [CreateAssetMenu(menuName = "HaulHop/Vehicle Sizes", fileName = "VehicleSizes")]
    public sealed class VehicleSizes : ScriptableObject
    {
        [SerializeField, Tooltip("The crane truck.")]
        private VehicleBox _truck = new VehicleBox(3.44f, 3.3f, 6.3f, 0.6f);

        [SerializeField, Tooltip("The buggy.")]
        private VehicleBox _buggy = new VehicleBox(2.52f, 1.9f, 3f, 0.45f);

        [SerializeField, Tooltip("What the vehicles can drive.")]
        private CourseLimits _limits = new CourseLimits();

        public VehicleBox Truck => _truck;
        public VehicleBox Buggy => _buggy;
        public CourseLimits Limits => _limits;
    }
}
