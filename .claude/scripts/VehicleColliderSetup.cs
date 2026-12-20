// The vehicles' solid colliders, drawn into the prefabs as a "Colliders" child: a rounded chassis, the cab or roll cage, and
// one bumper sphere per wheel, flush with the tyre's outer face. Fitted to the body models (measured in prefab space); the
// chassis underside stays where the old shell's was, so ground clearance and the measured climbing limits do not change.
// Safe to run again: a vehicle that already has "Colliders" keeps it (adjust the boxes by hand in the prefab).
// Run: unity command script run --file .claude/scripts/VehicleColliderSetup.cs --entry ClaudeVehicleColliderSetup.Run
// Run it with the Editor out of Play mode; then rebuild the lab (VehicleLabSetup.cs) only if the lab scene holds old copies.
using HaulHop.Vehicles;
using UnityEditor;
using UnityEngine;

public static class ClaudeVehicleColliderSetup
{
    private const string Vehicles = "Assets/Game/Vehicles";
    private const string MaterialPath = Vehicles + "/VehicleShell.asset";

    public static string Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Leave Play mode first.");
        var material = ShellMaterial();
        var report = new System.Text.StringBuilder();
        report.AppendLine(Fit("Truck", material, (root, config, add) =>
        {
            // Chassis: x +-1.47, y 0.35..1.15, z +-3.15, rounded 0.4 along the bottom edges.
            Chassis(add, 1.47f, 0.35f, 1.15f, -3.15f, 3.15f, 0.4f);
            // Cab: two steps, the roof narrower than the doors.
            add.Box("Cab Lower", new Vector3(0f, 1.4f, 1.8f), new Vector3(2.7f, 0.5f, 2.1f));
            add.Box("Cab Upper", new Vector3(0f, 1.935f, 1.775f), new Vector3(2.3f, 0.57f, 1.95f));
            Bumpers(add, config);
        }));
        report.AppendLine(Fit("Buggy", material, (root, config, add) =>
        {
            // Chassis: x +-0.89, y 0.20..0.65, z -1.90..1.53, rounded 0.3.
            Chassis(add, 0.89f, 0.2f, 0.65f, -1.9f, 1.53f, 0.3f);
            // Roll cage.
            add.Box("Cage", new Vector3(0f, 1.05f, -0.37f), new Vector3(1.2f, 0.8f, 1.06f));
            Bumpers(add, config);
        }));
        AssetDatabase.SaveAssetIfDirty(material);
        return report.ToString();
    }

    private static PhysicsMaterial ShellMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(MaterialPath);
        if (material != null) return material;
        material = new PhysicsMaterial("VehicleShell")
        {
            dynamicFriction = 0.1f,
            staticFriction = 0.1f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
        };
        AssetDatabase.CreateAsset(material, MaterialPath);
        return material;
    }

    private static string Fit(string name, PhysicsMaterial material, System.Action<Transform, VehicleConfig, Adder> draw)
    {
        var path = $"{Vehicles}/Prefabs/{name}.prefab";
        var config = AssetDatabase.LoadAssetAtPath<VehicleConfig>($"{Vehicles}/{name}.asset");
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var mesh = root.GetComponent<MeshCollider>();
            if (mesh != null) Object.DestroyImmediate(mesh);
            var holder = root.transform.Find("Colliders");
            var made = holder == null;
            if (made)
            {
                holder = new GameObject("Colliders").transform;
                holder.SetParent(root.transform, false);
                draw(root.transform, config, new Adder(holder, material));
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
            return $"{name}: {(made ? "drew" : "kept")} {holder.childCount} colliders";
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>
    /// A box chassis whose bottom edges are rounded: a slab on top, a narrower slab below, and a capsule along each of the four
    /// bottom edges (their rounded ends round the corners too), so the vehicle slides over a step's edge.
    /// </summary>
    private static void Chassis(Adder add, float half, float bottom, float top, float back, float front, float round)
    {
        var length = front - back;
        var middle = (front + back) * 0.5f;
        var shoulder = bottom + round;
        add.Box("Chassis Upper", new Vector3(0f, (shoulder + top) * 0.5f, middle), new Vector3(half * 2f, top - shoulder, length));
        add.Box("Chassis Lower", new Vector3(0f, (bottom + shoulder) * 0.5f, middle),
            new Vector3((half - round) * 2f, round, length - round * 2f));
        add.Capsule("Chassis Edge Left", new Vector3(-(half - round), shoulder, middle), round, length, 2);
        add.Capsule("Chassis Edge Right", new Vector3(half - round, shoulder, middle), round, length, 2);
        add.Capsule("Chassis Edge Back", new Vector3(0f, shoulder, back + round), round, half * 2f, 0);
        add.Capsule("Chassis Edge Front", new Vector3(0f, shoulder, front - round), round, half * 2f, 0);
    }

    /// <summary>
    /// A sphere at the top of each suspension, as big as the old bumper (0.9 of the wheel radius) but pulled in so it ends on the
    /// tyre's outer face. It keeps the wheel's ray from passing through a wall and rolls the wheel up low steps.
    /// </summary>
    private static void Bumpers(Adder add, VehicleConfig config)
    {
        var radius = config.WheelRadius * 0.9f;
        for (var i = 0; i < config.Wheels.Length; i++)
        {
            var spot = config.Wheels[i].Position;
            var x = Mathf.Sign(spot.x) * (Mathf.Abs(spot.x) + config.WheelWidth * 0.5f - radius);
            add.Sphere("Bumper " + i, new Vector3(x, spot.y, spot.z), radius);
        }
    }

    private sealed class Adder
    {
        private readonly Transform _holder;
        private readonly PhysicsMaterial _material;

        public Adder(Transform holder, PhysicsMaterial material)
        {
            _holder = holder;
            _material = material;
        }

        public void Box(string name, Vector3 centre, Vector3 size)
        {
            var box = Part<BoxCollider>(name);
            box.center = centre;
            box.size = size;
        }

        public void Sphere(string name, Vector3 centre, float radius)
        {
            var sphere = Part<SphereCollider>(name);
            sphere.center = centre;
            sphere.radius = radius;
        }

        /// <summary>A capsule lying along an axis (0 = x, 1 = y, 2 = z); the length counts both rounded ends.</summary>
        public void Capsule(string name, Vector3 centre, float radius, float length, int axis)
        {
            var capsule = Part<CapsuleCollider>(name);
            capsule.direction = axis;
            capsule.center = centre;
            capsule.radius = radius;
            capsule.height = length;
        }

        private T Part<T>(string name) where T : Collider
        {
            var part = new GameObject(name);
            part.transform.SetParent(_holder, false);
            var collider = part.AddComponent<T>();
            collider.sharedMaterial = _material;
            return collider;
        }
    }
}
