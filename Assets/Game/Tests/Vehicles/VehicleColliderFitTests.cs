using System.Collections.Generic;
using System.Linq;
using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    /// <summary>The vehicles' hand-drawn colliders stay on their models: inside the body and wheels, flush with the tyres.</summary>
    public sealed class VehicleColliderFitTests
    {
        private const string FOLDER = "Assets/Game/Vehicles/";

        /// <summary>How far a collider may poke out of the model before it counts as too wide (m).</summary>
        private const float Slack = 0.02f;

        private GameObject _root;
        private VehicleConfig _config;

        [TearDown]
        public void TearDown()
        {
            if (_root != null) PrefabUtility.UnloadPrefabContents(_root);
        }

        private void Load(string name)
        {
            _root = PrefabUtility.LoadPrefabContents($"{FOLDER}Prefabs/{name}.prefab");
            _config = AssetDatabase.LoadAssetAtPath<VehicleConfig>($"{FOLDER}{name}.asset");
        }

        [TestCase("Truck")]
        [TestCase("Buggy")]
        public void TheCollidersStayInsideTheBodyAndWheels(string vehicle)
        {
            Load(vehicle);
            var body = ModelBounds("Body");
            var withWheels = ModelBounds("Body", "Wheels");
            body.Expand(Slack * 2f);
            withWheels.Expand(Slack * 2f);
            foreach (var part in SolidColliders())
            {
                // Only the bumpers reach out to the tyres; the chassis and cab stay inside the body's own mesh.
                var model = part.name.StartsWith("Bumper") ? withWheels : body;
                var box = LocalBounds(part);
                Assert.That(model.Contains(box.min) && model.Contains(box.max), Is.True,
                    $"{part.name} reaches {box.min:F2} to {box.max:F2}, outside the model {model.min:F2} to {model.max:F2}");
            }
        }

        [TestCase("Truck")]
        [TestCase("Buggy")]
        public void EachWheelHasABumperThatEndsOnTheTyresOuterFace(string vehicle)
        {
            Load(vehicle);
            var spots = _config.Wheels;
            for (var i = 0; i < spots.Length; i++)
            {
                var bumper = _root.transform.Find("Colliders/Bumper " + i)?.GetComponent<SphereCollider>();
                Assert.That(bumper, Is.Not.Null, "Bumper " + i);
                var outer = Mathf.Abs(bumper.center.x) + bumper.radius;
                var face = Mathf.Abs(spots[i].Position.x) + _config.WheelWidth * 0.5f;
                Assert.That(outer, Is.LessThanOrEqualTo(face + 0.001f), $"Bumper {i} sticks out past the tyre");
                Assert.That(outer, Is.GreaterThan(face - 0.1f), $"Bumper {i} is far inside the tyre's face");
            }
        }

        [TestCase("Truck")]
        [TestCase("Buggy")]
        public void EverySolidColliderIsAPrimitiveWithTheShellMaterial(string vehicle)
        {
            Load(vehicle);
            var shell = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(FOLDER + "VehicleShell.asset");
            Assert.That(shell, Is.Not.Null);
            Assert.That(_root.GetComponentsInChildren<MeshCollider>(true), Is.Empty);
            var all = SolidColliders().ToArray();
            Assert.That(all, Is.Not.Empty);
            foreach (var part in all) Assert.That(part.sharedMaterial, Is.EqualTo(shell), part.name);
        }

        private IEnumerable<Collider> SolidColliders() => _root.transform.Find("Colliders").GetComponentsInChildren<Collider>(true);

        /// <summary>These parts' meshes in the vehicle's own space (the crane is left out: it has no collider).</summary>
        private Bounds ModelBounds(params string[] parts)
        {
            var toRoot = _root.transform.worldToLocalMatrix;
            var points = new List<Vector3>();
            foreach (var part in parts)
                foreach (var filter in _root.transform.Find(part).GetComponentsInChildren<MeshFilter>(true))
                {
                    var matrix = toRoot * filter.transform.localToWorldMatrix;
                    points.AddRange(filter.sharedMesh.vertices.Select(v => matrix.MultiplyPoint3x4(v)));
                }
            var bounds = new Bounds(points[0], Vector3.zero);
            foreach (var point in points) bounds.Encapsulate(point);
            return bounds;
        }

        /// <summary>A primitive's extent in the vehicle's space (the holder objects sit at the origin, unscaled).</summary>
        private Bounds LocalBounds(Collider collider)
        {
            var matrix = _root.transform.worldToLocalMatrix * collider.transform.localToWorldMatrix;
            switch (collider)
            {
                case BoxCollider box:
                    return Transformed(matrix, box.center, box.size * 0.5f);
                case SphereCollider sphere:
                    return Transformed(matrix, sphere.center, Vector3.one * sphere.radius);
                case CapsuleCollider capsule:
                    var half = Vector3.one * capsule.radius;
                    half[capsule.direction] = Mathf.Max(capsule.height * 0.5f, capsule.radius);
                    return Transformed(matrix, capsule.center, half);
                default:
                    Assert.Fail(collider.GetType().Name + " is not a primitive the fit test knows.");
                    return default;
            }
        }

        private static Bounds Transformed(Matrix4x4 matrix, Vector3 center, Vector3 half)
        {
            var bounds = new Bounds(matrix.MultiplyPoint3x4(center), Vector3.zero);
            for (var i = 0; i < 8; i++)
            {
                var corner = center + new Vector3(i % 2 == 0 ? -half.x : half.x, i / 2 % 2 == 0 ? -half.y : half.y, i / 4 == 0 ? -half.z : half.z);
                bounds.Encapsulate(matrix.MultiplyPoint3x4(corner));
            }
            return bounds;
        }
    }
}
