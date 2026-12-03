// Builds the vehicle lab: vehicle configs and materials, then the VehicleLab scene with its test ground, both vehicles,
// camera, light, volume, debug display and scope. Configs that already exist keep their tuned numbers; the scene is rebuilt.
// Run: unity command script run --file .claude/scripts/VehicleLabSetup.cs --entry ClaudeVehicleLabSetup.Run --timeout 300
using HaulHop.VehicleLab;
using HaulHop.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public static class ClaudeVehicleLabSetup
{
    private const string ScenePath = "Assets/Game/Scenes/VehicleLab.unity";
    private const string Folder = "Assets/Game/Vehicles";
    private const string Environment = "Assets/Game/Environment";

    public static string Run()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Assets after the scene: opening a scene unloads assets nothing references.
        var truckConfig = TruckConfig();
        var buggyConfig = BuggyConfig();
        var abilities = LoadOrCreate<BuggyAbilitiesConfig>(Folder + "/BuggyAbilities.asset", out _);
        var chase = LoadOrCreate<ChaseCameraConfig>(Folder + "/ChaseCamera.asset", out _);
        var truckPaint = Material(Folder + "/Materials/TruckPaint.mat", new Color(0.85f, 0.51f, 0.17f));
        var buggyPaint = Material(Folder + "/Materials/BuggyPaint.mat", new Color(0.18f, 0.55f, 0.55f));
        var tyre = Material(Folder + "/Materials/Tyre.mat", new Color(0.16f, 0.14f, 0.13f));
        var glass = Material(Folder + "/Materials/Glass.mat", new Color(0.2f, 0.25f, 0.3f));

        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.85f, 0.66f);
        light.intensity = 1.7f;
        light.shadows = LightShadows.Soft;
        light.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/SkyCanyon.mat");
        RenderSettings.sun = light;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.68f, 0.85f);
        RenderSettings.ambientEquatorColor = new Color(0.80f, 0.66f, 0.55f);
        RenderSettings.ambientGroundColor = new Color(0.42f, 0.30f, 0.23f);

        var volume = new GameObject("Global Volume").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(Environment + "/GameplayVolume.asset");

        var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1500f;
        camera.fieldOfView = 65f;
        var cameraData = camera.GetUniversalAdditionalCameraData();
        cameraData.renderPostProcessing = true;
        cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

        Ground();

        var truck = Vehicle("Truck", truckConfig, null, truckPaint, tyre, glass, new Vector3(-6f, 1.1f, 0f));
        var buggy = Vehicle("Buggy", buggyConfig, abilities, buggyPaint, tyre, glass, new Vector3(6f, 0.9f, 0f));

        var hud = new GameObject("Vehicle Hud").AddComponent<UIDocument>();
        hud.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Game/UI/HaulHopPanel.asset");
        hud.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Game/UI/Debug/VehicleHud.uxml");

        var host = new GameObject("SceneScope");
        host.SetActive(false);
        var scope = host.AddComponent<VehicleLabScope>();
        var so = new SerializedObject(scope);
        so.FindProperty("_camera").objectReferenceValue = camera;
        so.FindProperty("_chaseCamera").objectReferenceValue = chase;
        so.FindProperty("_truck").objectReferenceValue = truck;
        so.FindProperty("_buggy").objectReferenceValue = buggy;
        so.FindProperty("_hud").objectReferenceValue = hud;
        so.ApplyModifiedPropertiesWithoutUndo();
        host.SetActive(true);

        EditorSceneManager.SaveScene(scene, ScenePath);
        return "ok";
    }

    // ---- configs -------------------------------------------------------------------------------------------------------

    private static VehicleConfig TruckConfig()
    {
        var config = LoadOrCreate<VehicleConfig>(Folder + "/Truck.asset", out var created);
        if (!created) return config;
        var so = new SerializedObject(config);
        Set(so, "_mass", 6000f);
        Set(so, "_centerOfMass", new Vector3(0f, 0.3f, -0.4f));
        Set(so, "_colliderCenter", new Vector3(0f, 1.375f, 0f));
        Set(so, "_colliderSize", new Vector3(3.44f, 2.05f, 6.3f));
        Set(so, "_chamfer", 0.4f);
        Wheels(so, new[]
        {
            new WheelSpot(new Vector3(-1.45f, 0f, 2.1f), true, false, false),
            new WheelSpot(new Vector3(1.45f, 0f, 2.1f), true, false, false),
            new WheelSpot(new Vector3(-1.45f, 0f, -1.4f), false, true, true),
            new WheelSpot(new Vector3(1.45f, 0f, -1.4f), false, true, true),
            new WheelSpot(new Vector3(-1.45f, 0f, -2.6f), false, true, true),
            new WheelSpot(new Vector3(1.45f, 0f, -2.6f), false, true, true),
        });
        Set(so, "_wheelRadius", 0.6f);
        Set(so, "_wheelWidth", 0.55f);
        Set(so, "_travel", 0.5f);
        Set(so, "_spring", 49000f);
        Set(so, "_damper", 5000f);
        Set(so, "_antiRoll", 40000f);
        Set(so, "_driveForce", 15000f);
        Set(so, "_maxSpeed", 16f);
        Set(so, "_maxReverseSpeed", 5f);
        Set(so, "_brakeForce", 36000f);
        Set(so, "_rollingResistance", 1800f);
        Set(so, "_steerAngle", 32f);
        Set(so, "_steerAngleAtMaxSpeed", 12f);
        Set(so, "_steerSpeed", 90f);
        Set(so, "_handbrakeSideGrip", 0.4f);
        Set(so, "_wheelMass", 80f);
        Set(so, "_forceAppPointDistance", 0.3f);
        Set(so, "_cameraDistance", 13f);
        Set(so, "_cameraLookHeight", 2f);
        so.ApplyModifiedPropertiesWithoutUndo();
        Save(config);
        return config;
    }

    private static VehicleConfig BuggyConfig()
    {
        var config = LoadOrCreate<VehicleConfig>(Folder + "/Buggy.asset", out var created);
        if (!created) return config;
        var so = new SerializedObject(config);
        Set(so, "_mass", 900f);
        Set(so, "_centerOfMass", new Vector3(0f, 0.05f, 0.1f));
        Set(so, "_colliderCenter", new Vector3(0f, 0.69f, 0f));
        Set(so, "_colliderSize", new Vector3(2.52f, 0.98f, 3f));
        Set(so, "_chamfer", 0.3f);
        Wheels(so, new[]
        {
            new WheelSpot(new Vector3(-1f, 0f, 1.15f), true, false, false),
            new WheelSpot(new Vector3(1f, 0f, 1.15f), true, false, false),
            new WheelSpot(new Vector3(-1f, 0f, -1.15f), false, true, true),
            new WheelSpot(new Vector3(1f, 0f, -1.15f), false, true, true),
        });
        Set(so, "_wheelRadius", 0.45f);
        Set(so, "_wheelWidth", 0.45f);
        Set(so, "_travel", 0.45f);
        Set(so, "_spring", 12000f);
        Set(so, "_damper", 1300f);
        Set(so, "_antiRoll", 6000f);
        Set(so, "_driveForce", 6300f);
        Set(so, "_maxSpeed", 26f);
        Set(so, "_maxReverseSpeed", 7f);
        Set(so, "_brakeForce", 8100f);
        Set(so, "_rollingResistance", 270f);
        Set(so, "_steerAngle", 30f);
        Set(so, "_steerAngleAtMaxSpeed", 10f);
        Set(so, "_steerSpeed", 150f);
        Set(so, "_handbrakeSideGrip", 0.3f);
        Set(so, "_wheelMass", 25f);
        Set(so, "_forceAppPointDistance", 0.2f);
        Set(so, "_cameraDistance", 8f);
        Set(so, "_cameraLookHeight", 1.2f);
        so.ApplyModifiedPropertiesWithoutUndo();
        Save(config);
        return config;
    }

    private static void Wheels(SerializedObject so, WheelSpot[] wheels)
    {
        var list = so.FindProperty("_wheels");
        list.arraySize = wheels.Length;
        for (var i = 0; i < wheels.Length; i++)
        {
            var item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Position").vector3Value = wheels[i].Position;
            item.FindPropertyRelative("Steers").boolValue = wheels[i].Steers;
            item.FindPropertyRelative("Driven").boolValue = wheels[i].Driven;
            item.FindPropertyRelative("Handbrake").boolValue = wheels[i].Handbrake;
        }
    }

    // ---- vehicles ------------------------------------------------------------------------------------------------------

    private static VehicleBody Vehicle(string name, VehicleConfig config, BuggyAbilitiesConfig abilities, Material paint, Material tyre,
        Material glass, Vector3 position)
    {
        var root = new GameObject(name);
        root.SetActive(false);
        root.transform.position = position;
        var body = root.AddComponent<Rigidbody>();
        // VehicleBody gives it the bevelled shell mesh when it wakes.
        var collider = root.AddComponent<MeshCollider>();
        collider.convex = true;

        var shell = Box("Body", root.transform, config.ColliderCenter, config.ColliderSize, paint);
        var size = config.ColliderSize;
        Box("Windshield", shell.transform.parent,
            config.ColliderCenter + new Vector3(0f, size.y * 0.2f, size.z * 0.5f),
            new Vector3(size.x * 0.8f, size.y * 0.4f, 0.05f), glass);

        var wheelRoot = new GameObject("Wheels").transform;
        wheelRoot.SetParent(root.transform, false);
        var visuals = new Transform[config.Wheels.Length];
        for (var i = 0; i < visuals.Length; i++)
        {
            var wheel = new GameObject("Wheel " + i).transform;
            wheel.SetParent(wheelRoot, false);
            wheel.localPosition = config.Wheels[i].Position + Vector3.down * config.Travel * 0.5f;
            var mesh = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(mesh.GetComponent<Collider>());
            mesh.name = "Mesh";
            mesh.transform.SetParent(wheel, false);
            mesh.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            mesh.transform.localScale = new Vector3(config.WheelRadius * 2f, config.WheelWidth * 0.5f, config.WheelRadius * 2f);
            mesh.GetComponent<MeshRenderer>().sharedMaterial = tyre;
            visuals[i] = wheel;
        }

        var vehicle = root.AddComponent<VehicleBody>();
        var so = new SerializedObject(vehicle);
        so.FindProperty("_config").objectReferenceValue = config;
        so.FindProperty("_abilities").objectReferenceValue = abilities;
        so.FindProperty("_body").objectReferenceValue = body;
        so.FindProperty("_collider").objectReferenceValue = collider;
        so.FindProperty("_displayName").stringValue = name;
        var list = so.FindProperty("_wheelVisuals");
        list.arraySize = visuals.Length;
        for (var i = 0; i < visuals.Length; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = visuals[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        root.SetActive(true);
        return vehicle;
    }

    // ---- test ground ---------------------------------------------------------------------------------------------------

    private static void Ground()
    {
        var sand = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/Sand.mat");
        var rock = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/RockMid.mat");
        var light = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/RockLight.mat");
        var dark = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/RockDark.mat");
        var hazard = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/Hazard.mat");
        var metal = AssetDatabase.LoadAssetAtPath<Material>(Environment + "/Materials/Metal.mat");

        var root = new GameObject("Lab").transform;
        Static(Box("Floor", root, new Vector3(0f, -0.5f, 100f), new Vector3(240f, 1f, 400f), sand));

        // Bumps: ridges across the lane, straight ahead of the start.
        var bumps = Group(root, "Bumps");
        for (var i = 0; i < 8; i++)
        {
            var ridge = Box("Ridge " + i, bumps, new Vector3(0f, 0f, 30f + i * 4f), new Vector3(14f, 0.6f, 0.6f), rock);
            ridge.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
            Static(ridge);
        }

        // Ramps of 10, 20 and 30 degrees up to a plateau and a drop back down.
        var ramps = Group(root, "Ramps");
        Ramp(ramps, "Ramp 10", new Vector3(-40f, 0f, 20f), 10f, 16f, 8f, rock, light);
        Ramp(ramps, "Ramp 20", new Vector3(-28f, 0f, 20f), 20f, 16f, 8f, rock, light);
        Ramp(ramps, "Ramp 30", new Vector3(-16f, 0f, 20f), 30f, 16f, 8f, rock, light);

        // Steps of rising height, each its own lane.
        var steps = Group(root, "Steps");
        var heights = new[] { 0.3f, 0.6f, 1f };
        for (var i = 0; i < heights.Length; i++)
            Static(Box("Step " + heights[i], steps, new Vector3(16f + i * 9f, heights[i] * 0.5f, 30f), new Vector3(8f, heights[i], 10f), light));

        // Jumps: the course chasm's 12 degree launch ramp, gaps of 8 m (the course) and 12 m.
        var jumps = Group(root, "Jumps");
        Jump(jumps, "Gap 8", new Vector3(46f, 0f, 20f), 8f, rock, light, dark);
        Jump(jumps, "Gap 12", new Vector3(60f, 0f, 20f), 12f, rock, light, dark);

        // A corridor the truck just fits through (4 m) and one only the buggy fits through (3 m).
        var corridors = Group(root, "Corridors");
        Corridor(corridors, "Corridor 4", new Vector3(-4f, 0f, 90f), 4f, metal);
        Corridor(corridors, "Corridor 3", new Vector3(8f, 0f, 90f), 3f, metal);

        // Slalom cones.
        var slalom = Group(root, "Slalom");
        for (var i = 0; i < 8; i++)
            Static(Box("Cone " + i, slalom, new Vector3(i % 2 == 0 ? -3f : 3f, 0.4f, 140f + i * 12f), new Vector3(0.6f, 0.8f, 0.6f), hazard));

        // A side slope of 15 degrees to drive along.
        var slope = Box("Side Slope", Group(root, "Side Slope"), new Vector3(-75f, 1.5f, 80f), new Vector3(20f, 1f, 80f), rock);
        slope.transform.rotation = Quaternion.Euler(0f, 0f, -15f);
        Static(slope);
    }

    private static void Ramp(Transform parent, string name, Vector3 start, float angle, float length, float width, Material slope, Material top)
    {
        var group = Group(parent, name);
        var radians = angle * Mathf.Deg2Rad;
        var height = length * Mathf.Sin(radians);
        var run = length * Mathf.Cos(radians);
        const float thickness = 1f;
        var ramp = Box("Slope", group, Vector3.zero, new Vector3(width, thickness, length), slope);
        ramp.transform.rotation = Quaternion.Euler(-angle, 0f, 0f);
        // The slab's top surface runs from the start up to the plateau's edge.
        ramp.transform.position = start + new Vector3(0f, height * 0.5f, run * 0.5f) - ramp.transform.up * thickness * 0.5f;
        Static(ramp);
        Static(Box("Plateau", group, start + new Vector3(0f, height * 0.5f, run + 6f), new Vector3(width, height, 12f), top));
    }

    private static void Jump(Transform parent, string name, Vector3 start, float gap, Material slope, Material top, Material pit)
    {
        var group = Group(parent, name);
        const float angle = 12f;
        const float length = 10f;
        var radians = angle * Mathf.Deg2Rad;
        var height = length * Mathf.Sin(radians);
        var run = length * Mathf.Cos(radians);
        var ramp = Box("Launch", group, Vector3.zero, new Vector3(6f, 1f, length), slope);
        ramp.transform.rotation = Quaternion.Euler(-angle, 0f, 0f);
        ramp.transform.position = start + new Vector3(0f, height * 0.5f, run * 0.5f) - ramp.transform.up * 0.5f;
        Static(ramp);
        Static(Box("Lip", group, start + new Vector3(0f, height * 0.5f, run + 2f), new Vector3(6f, height, 4f), top));
        var landingZ = run + 4f + gap;
        Static(Box("Landing", group, start + new Vector3(0f, height * 0.5f, landingZ + 10f), new Vector3(10f, height, 20f), top));
        // A dark pit floor marks the gap.
        Static(Box("Pit", group, start + new Vector3(0f, 0.01f, run + 4f + gap * 0.5f), new Vector3(10f, 0.02f, gap), pit));
    }

    private static void Corridor(Transform parent, string name, Vector3 start, float width, Material wall)
    {
        var group = Group(parent, name);
        const float length = 25f;
        const float height = 2.5f;
        Static(Box("Left", group, start + new Vector3(-width * 0.5f - 0.5f, height * 0.5f, length * 0.5f), new Vector3(1f, height, length), wall));
        Static(Box("Right", group, start + new Vector3(width * 0.5f + 0.5f, height * 0.5f, length * 0.5f), new Vector3(1f, height, length), wall));
    }

    // ---- helpers -------------------------------------------------------------------------------------------------------

    private static Transform Group(Transform parent, string name)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    private static GameObject Box(string name, Transform parent, Vector3 localPosition, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPosition;
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = material;
        // Vehicle visuals carry no colliders; the body's own box collider stands in for them.
        if (parent.GetComponentInParent<Rigidbody>(true) != null) Object.DestroyImmediate(box.GetComponent<Collider>());
        return box;
    }

    private static void Static(GameObject go) => GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

    private static Material Material(string path, Color color)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            if (!AssetDatabase.IsValidFolder(Folder + "/Materials")) AssetDatabase.CreateFolder(Folder, "Materials");
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.25f);
        Save(material);
        return material;
    }

    private static T LoadOrCreate<T>(string path, out bool created) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        created = asset == null;
        if (!created) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void Set(SerializedObject so, string name, float value) => so.FindProperty(name).floatValue = value;
    private static void Set(SerializedObject so, string name, Vector3 value) => so.FindProperty(name).vector3Value = value;

    private static void Save(Object asset)
    {
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssetIfDirty(asset);
    }
}
