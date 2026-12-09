// Builds the network trial: the TruckNet and BuggyNet prefab variants, the NetLab config and the NetLab scene with a small
// test ground, Mirror's manager, the shared room and the scope. The config keeps its tuned numbers; the rest is rebuilt.
// Run: unity command script run --file .claude/scripts/NetLabSetup.cs --entry ClaudeNetLabSetup.Run --timeout 300
using System;
using HaulHop.Crane;
using HaulHop.Network;
using HaulHop.Vehicles;
using kcp2k;
using Mirror;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

public static class ClaudeNetLabSetup
{
    private const string ScenePath = "Assets/Game/Scenes/NetLab.unity";
    private const string Folder = "Assets/Game/Network";
    private const string Vehicles = "Assets/Game/Vehicles";
    private const string Environment = "Assets/Game/Environment";

    public static string Run()
    {
        Directory("Assets/Game", "Network");
        Directory(Folder, "Prefabs");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Assets after the scene: opening a scene unloads assets nothing references.
        var config = LoadOrCreate<NetLabConfig>(Folder + "/NetLab.asset");
        var truckPrefab = TruckVariant();
        var buggyPrefab = BuggyVariant();

        var camera = Look();
        Ground();

        var truck = Place(truckPrefab, new Vector3(0f, 1.1f, 0f));
        var buggy = Place(buggyPrefab, new Vector3(4.8f, 0.9f, 0f));

        var network = new GameObject("Network");
        var kcp = network.AddComponent<KcpTransport>();
        var latency = network.AddComponent<LatencySimulation>();
        latency.wrap = kcp;
        latency.latency = 0f;
        latency.jitter = 0f;
        latency.unreliableLoss = 0f;
        latency.unreliableScramble = 0f;
        var manager = network.AddComponent<NetLabNetworkManager>();
        manager.transport = latency;
        manager.dontDestroyOnLoad = false;
        // The session turns Run In Background on for as long as it lasts and puts it back.
        manager.runInBackground = false;
        // Mirror sends a scene's objects to a ready client only if its connection has a player: each gets an empty one. Without
        // it a client connects and waits behind the loading screen for a world that never comes.
        manager.autoCreatePlayer = true;
        manager.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Mirror/NetPlayer.prefab");
        manager.offlineScene = "";
        manager.onlineScene = "";
        manager.maxConnections = 2;
        manager.networkAddress = "localhost";

        var roomHost = new GameObject("Net Room");
        roomHost.AddComponent<NetworkIdentity>();
        var room = roomHost.AddComponent<NetRoom>();

        var hud = new GameObject("Net Hud").AddComponent<UIDocument>();
        hud.panelSettings = Load<PanelSettings>("Assets/Game/UI/HaulHopPanel.asset");
        hud.visualTreeAsset = Load<VisualTreeAsset>("Assets/Game/UI/Debug/VehicleHud.uxml");

        var hints = new GameObject("Control Hints").AddComponent<UIDocument>();
        hints.panelSettings = Load<PanelSettings>("Assets/Game/UI/HaulHopPanel.asset");
        hints.visualTreeAsset = Load<VisualTreeAsset>("Assets/Game/UI/Hints/ControlHints.uxml");

        var pauseMenu = new GameObject("Pause Menu").AddComponent<UIDocument>();
        pauseMenu.panelSettings = Load<PanelSettings>("Assets/Game/UI/HaulHopPanel.asset");
        pauseMenu.visualTreeAsset = Load<VisualTreeAsset>("Assets/Game/UI/Pause/Pause.uxml");
        // Above the hints and the debug display.
        pauseMenu.sortingOrder = 10;

        var host = new GameObject("SceneScope");
        host.SetActive(false);
        var scope = host.AddComponent<NetLabScope>();
        Refer(scope, "_camera", camera);
        Refer(scope, "_chaseCamera", Load<ChaseCameraConfig>(Vehicles + "/ChaseCamera.asset"));
        Refer(scope, "_config", config);
        Refer(scope, "_manager", manager);
        Refer(scope, "_latency", latency);
        Refer(scope, "_room", room);
        Refer(scope, "_truck", truck.GetComponent<NetVehicle>());
        Refer(scope, "_buggy", buggy.GetComponent<NetVehicle>());
        Refer(scope, "_crane", truck.GetComponent<NetCrane>());
        Refer(scope, "_hud", hud);
        Refer(scope, "_hints", hints);
        Refer(scope, "_menuAudio", Load<HaulHop.Menu.MenuAudioConfig>("Assets/Game/Audio/MenuAudio.asset"));
        Refer(scope, "_pauseDocument", pauseMenu);
        Refer(scope, "_settingsConfig", Load<HaulHop.Menu.SettingsConfig>("Assets/Game/UI/Menu/SettingsConfig.asset"));
        Refer(scope, "_promptIcons", Load<HaulHop.UI.PromptIcons>("Assets/Game/UI/Prompts/PromptIcons.asset"));
        host.SetActive(true);

        EditorSceneManager.SaveScene(scene, ScenePath);
        var report = "";
        var missing = false;
        foreach (var identity in Object.FindObjectsByType<NetworkIdentity>(FindObjectsSortMode.None))
        {
            report += $"{identity.name} sceneId {identity.sceneId:X}; ";
            missing |= identity.sceneId == 0;
        }
        return (missing ? "MISSING SCENE ID: " : "ok: ") + report;
    }

    // ---- prefabs -------------------------------------------------------------------------------------------------------

    private static GameObject TruckVariant() => Variant("Truck", root =>
    {
        var crane = root.GetComponent<TruckCrane>();
        var parts = new SerializedObject(crane);
        var turret = (Transform)parts.FindProperty("_turret").objectReferenceValue;
        var boom = (Transform)parts.FindProperty("_boom").objectReferenceValue;
        var magnet = (Rigidbody)parts.FindProperty("_magnet").objectReferenceValue;

        root.AddComponent<NetworkIdentity>();
        AddVehicle(root);
        var magnetSync = Sync(root, magnet.transform, CoordinateSpace.World, true);
        Sync(root, turret, CoordinateSpace.Local, false);
        Sync(root, boom, CoordinateSpace.Local, false);
        var net = root.AddComponent<NetCrane>();
        Refer(net, "_crane", crane);
        Refer(net, "_magnetSync", magnetSync);
    });

    private static GameObject BuggyVariant() => Variant("Buggy", root =>
    {
        root.AddComponent<NetworkIdentity>();
        AddVehicle(root);
    });

    private static void AddVehicle(GameObject root)
    {
        var sync = Sync(root, root.transform, CoordinateSpace.World, true);
        var net = root.AddComponent<NetVehicle>();
        Refer(net, "_body", root.GetComponent<VehicleBody>());
        Refer(net, "_bodySync", sync);
    }

    /// <summary>
    /// Every transform is sent every send interval, unrounded: a load drawn from a different moment than its magnet, or with
    /// a rounded rotation, would shake against it.
    /// </summary>
    private static NetworkTransformUnreliable Sync(GameObject root, Transform target, CoordinateSpace space, bool position)
    {
        var sync = root.AddComponent<NetworkTransformUnreliable>();
        sync.target = target;
        sync.coordinateSpace = space;
        sync.syncPosition = position;
        sync.syncRotation = true;
        sync.syncScale = false;
        sync.onlySyncOnChange = false;
        sync.compressRotation = false;
        // Adding the component set it up for a client that moves itself.
        sync.syncDirection = SyncDirection.ServerToClient;
        sync.syncInterval = 0f;
        return sync;
    }

    private static GameObject Variant(string name, Action<GameObject> add)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"{Vehicles}/Prefabs/{name}.prefab"));
        try
        {
            add(instance);
            return PrefabUtility.SaveAsPrefabAsset(instance, $"{Folder}/Prefabs/{name}Net.prefab");
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }

    private static GameObject Place(GameObject prefab, Vector3 position)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = position;
        return instance;
    }

    // ---- scene ---------------------------------------------------------------------------------------------------------

    private static Camera Look()
    {
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.85f, 0.66f);
        light.intensity = 1.7f;
        light.shadows = LightShadows.Soft;
        light.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        RenderSettings.skybox = Load<Material>(Environment + "/SkyCanyon.mat");
        RenderSettings.sun = light;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.68f, 0.85f);
        RenderSettings.ambientEquatorColor = new Color(0.80f, 0.66f, 0.55f);
        RenderSettings.ambientGroundColor = new Color(0.42f, 0.30f, 0.23f);

        var volume = new GameObject("Global Volume").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = Load<VolumeProfile>(Environment + "/GameplayVolume.asset");

        var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1500f;
        camera.fieldOfView = 65f;
        camera.transform.SetPositionAndRotation(new Vector3(0f, 7f, -16f), Quaternion.Euler(18f, 0f, 0f));
        var data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        return camera;
    }

    private static void Ground()
    {
        var sand = Load<Material>(Environment + "/Materials/Sand.mat");
        var rock = Load<Material>(Environment + "/Materials/RockMid.mat");
        var light = Load<Material>(Environment + "/Materials/RockLight.mat");
        var root = new GameObject("Lab").transform;
        Box("Floor", root, new Vector3(0f, -0.5f, 0f), new Vector3(140f, 1f, 140f), sand);
        // Left of the truck: the ledge to set the buggy on, within the boom's reach.
        Box("Ledge 3", root, new Vector3(-6.5f, 1.5f, 1f), new Vector3(7f, 3f, 12f), light);
        // A few ridges to drive over.
        for (var i = 0; i < 5; i++)
        {
            var ridge = Box("Ridge " + i, root, new Vector3(0f, 0f, 20f + i * 4f), new Vector3(14f, 0.5f, 0.5f), rock);
            ridge.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        }
    }

    private static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = material;
        GameObjectUtility.SetStaticEditorFlags(box, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI);
        return box;
    }

    // ---- helpers -------------------------------------------------------------------------------------------------------

    private static void Refer(Object owner, string field, Object value)
    {
        var so = new SerializedObject(owner);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) throw new System.IO.FileNotFoundException("Asset missing.", path);
        return asset;
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssetIfDirty(asset);
        return asset;
    }

    private static void Directory(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }
}
