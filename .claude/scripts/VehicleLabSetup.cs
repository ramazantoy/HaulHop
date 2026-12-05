// Builds the vehicle lab: vehicle configs, then the VehicleLab scene with its test ground, both vehicle prefabs,
// camera, light, volume, debug display and scope. Configs that already exist keep their tuned numbers; the scene is rebuilt.
// Run: unity command script run --file .claude/scripts/VehicleLabSetup.cs --entry ClaudeVehicleLabSetup.Run --timeout 300
using HaulHop.Crane;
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
        TruckConfig();
        BuggyConfig();
        LoadOrCreate<BuggyAbilitiesConfig>(Folder + "/BuggyAbilities.asset", out _);
        var chase = LoadOrCreate<ChaseCameraConfig>(Folder + "/ChaseCamera.asset", out _);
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

        var truck = Vehicle("Truck", new Vector3(-6f, 1.1f, 0f));
        var buggy = Vehicle("Buggy", new Vector3(6f, 0.9f, 0f));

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
        so.FindProperty("_crane").objectReferenceValue = truck.GetComponent<TruckCrane>();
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

    /// <summary>The vehicle prefabs come from VehicleArtSetup.cs.</summary>
    private static VehicleBody Vehicle(string name, Vector3 position)
    {
        var path = $"{Folder}/Prefabs/{name}.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) throw new System.IO.FileNotFoundException("Vehicle prefab missing: run VehicleArtSetup.cs.", path);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = position;
        return instance.GetComponent<VehicleBody>();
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
        Static(Box("Floor", root, new Vector3(0f, -0.5f, 20f), new Vector3(240f, 1f, 560f), sand));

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

        Measure(root, rock, light, dark, metal);
        CraneYard(root, light, hazard);
    }

    /// <summary>Beside the start: ledges to set the buggy on and a crate to pick up.</summary>
    private static void CraneYard(Transform root, Material ledge, Material cargo)
    {
        var yard = Group(root, "Crane Yard");
        Block(yard, "Ledge 3", 30f, 8f, -10f, 2f, 3f, ledge);
        Block(yard, "Ledge 5", 46f, 8f, -10f, 2f, 5f, ledge);

        var crate = Box("Crate", yard, new Vector3(18f, 0.75f, 8f), Vector3.one * 1.5f, cargo);
        var body = crate.AddComponent<Rigidbody>();
        body.mass = 300f;
        var so = new SerializedObject(crate.AddComponent<Magnetic>());
        so.FindProperty("_body").objectReferenceValue = body;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---- course measurements, behind the start -------------------------------------------------------------------------

    /// <summary>
    /// Pieces that settle the course's numbers. Built facing +z and then turned around, so a driver who heads back from the
    /// start meets them with x growing to the right.
    /// </summary>
    private static void Measure(Transform root, Material rock, Material light, Material dark, Material metal)
    {
        var measure = Group(root, "Measure");

        // Long climbs, steeper from left to right.
        var grades = new[] { 0.10f, 0.15f, 0.20f, 0.25f, 0.30f };
        for (var i = 0; i < grades.Length; i++)
        {
            var group = Group(measure, $"Grade {Mathf.RoundToInt(grades[i] * 100f)}");
            var x = -100f + i * 14f;
            var angle = Mathf.Atan(grades[i]);
            var top = new Vector3(x, 60f * Mathf.Sin(angle), 60f * Mathf.Cos(angle));
            Incline(group, "Slope", new Vector3(x, 0f, 0f), top, 10f, rock);
            Block(group, "Plateau", x, 10f, top.z, top.z + 20f, top.y, light);
        }

        // Up 5 m, along, down again at 0.20 into the launch ramp: what the descent gives the buggy before a gap.
        var gaps = new[] { 10f, 14f };
        for (var i = 0; i < gaps.Length; i++)
        {
            var group = Group(measure, $"Descent Gap {gaps[i]}");
            var x = i * 20f;
            Incline(group, "Up", new Vector3(x, 0f, 0f), new Vector3(x, 5f, 25f), 8f, rock);
            Block(group, "Top", x, 8f, 25f, 40f, 5f, light);
            Incline(group, "Down", new Vector3(x, 5f, 40f), new Vector3(x, 0f, 65f), 8f, rock);
            Jump(group, "Jump", new Vector3(x, 0f, 70f), gaps[i], rock, light, dark);
        }

        // Passages between high walls with a dead end, to feel the width and turn around in.
        var widths = new[] { 14f, 16f, 18f };
        var centres = new[] { -90f, -68f, -44f };
        for (var i = 0; i < widths.Length; i++)
        {
            var group = Group(measure, $"Passage {widths[i]}");
            var half = widths[i] * 0.5f;
            Block(group, "Left", centres[i] - half - 0.5f, 1f, 140f, 200f, 10f, metal);
            Block(group, "Right", centres[i] + half + 0.5f, 1f, 140f, 200f, 10f, metal);
            Block(group, "End", centres[i], widths[i] + 2f, 200f, 201f, 10f, metal);
        }

        // A 16 m passage 6 m up with a wall on the left and a cliff on the right.
        var edge = Group(measure, "Open Edge");
        Incline(edge, "Up", new Vector3(-12f, 0f, 140f), new Vector3(-12f, 6f, 170f), 16f, rock);
        Block(edge, "Road", -12f, 16f, 170f, 230f, 6f, light);
        Block(edge, "Wall", -20.5f, 1f, 170f, 230f, 16f, metal);

        // Two levels: a 12 m low road, an 8 m shelf beside it and the outer wall behind the shelf. A ramp leads up.
        var shelves = new[] { 4f, 5f, 6f };
        for (var i = 0; i < shelves.Length; i++)
        {
            var group = Group(measure, $"Shelf {shelves[i]}");
            var left = 10f + i * 25f;
            var height = shelves[i];
            var start = 140f + height * 4f;
            Block(group, "Low Road", left + 6f, 12f, start, start + 50f, 0.02f, dark);
            Incline(group, "Up", new Vector3(left + 16f, 0f, 140f), new Vector3(left + 16f, height, start), 8f, rock);
            Block(group, "Shelf", left + 16f, 8f, start, start + 50f, height, light);
            Block(group, "Outer Wall", left + 20.5f, 1f, start, start + 50f, height + 8f, metal);
        }

        measure.SetPositionAndRotation(new Vector3(0f, 0f, -15f), Quaternion.Euler(0f, 180f, 0f));
    }

    /// <summary>A slab whose top surface runs from one point to another.</summary>
    private static void Incline(Transform parent, string name, Vector3 from, Vector3 to, float width, Material material)
    {
        var along = to - from;
        var slab = Box(name, parent, Vector3.zero, new Vector3(width, 1f, along.magnitude), material);
        slab.transform.rotation = Quaternion.LookRotation(along);
        slab.transform.position = (from + to) * 0.5f - slab.transform.up * 0.5f;
        Static(slab);
    }

    /// <summary>A box standing on the ground, given by its centre line, width, z range and height.</summary>
    private static void Block(Transform parent, string name, float x, float width, float fromZ, float toZ, float height, Material material) =>
        Static(Box(name, parent, new Vector3(x, height * 0.5f, (fromZ + toZ) * 0.5f), new Vector3(width, height, toZ - fromZ), material));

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
        return box;
    }

    private static void Static(GameObject go) => GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);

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
