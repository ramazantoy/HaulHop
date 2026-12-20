// The vehicle models. Assets: model and texture import settings and one URP Lit material per part, with Meshy's separate
// metallic and roughness maps packed into the mask URP reads. Prefabs: the two vehicle prefabs, their models fitted to the
// numbers in the vehicle configs (the configs themselves are not touched). The hand-drawn "Colliders" child of an existing
// prefab is carried over; VehicleColliderSetup.cs makes it the first time. Both are safe to run again; after Prefabs,
// rebuild the lab with VehicleLabSetup.cs and run VehicleFxSetup.Prefabs (it re-adds the effects the prefabs lose here).
// Run: unity command script run --file .claude/scripts/VehicleArtSetup.cs --entry ClaudeVehicleArtSetup.Assets --timeout 500
//      unity command script run --file .claude/scripts/VehicleArtSetup.cs --entry ClaudeVehicleArtSetup.Prefabs
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HaulHop.Crane;
using HaulHop.Vehicles;
using UnityEditor;
using UnityEngine;

public static class ClaudeVehicleArtSetup
{
    private const string Art = "Assets/Game/Vehicles/Art";
    private const string Materials = "Assets/Game/Vehicles/Materials";
    private const string Vehicles = "Assets/Game/Vehicles";

    // Model units are what an imported part measures at scale one (about 0.95 at its longest); models face +X.
    private const float BodyYaw = -90f;

    // Truck body: length fits the collider, width is stretched a little towards the wheels.
    private static readonly Vector3 _truckBodyScale = new Vector3(6.65f, 6.65f, 7.3f);
    private static readonly Vector3 _truckBodyPosition = new Vector3(0f, 0.87f, 0f);

    // Buggy body: scaled so its hubs sit on the wheel spots; the pivot is midway between the model's axles.
    private static readonly Vector3 _buggyBodyScale = new Vector3(3.6f, 3.6f, 3.65f);
    private static readonly Vector3 _buggyBodyPivot = new Vector3(0.0545f, 0f, 0f);
    private static readonly Vector3 _buggyBodyPosition = new Vector3(0f, 0.51f, 0f);

    // The buggy body comes with a hub at the end of each suspension arm. The hubs belong to the wheels: they are cut out
    // of the body (the pieces this far out and low, in model units) and hung inside their wheels, flattened along the axle
    // so the rim's own centre stays in front of them.
    private const float HubOut = 0.24f;
    private const float HubLow = -0.14f;
    private const float HubFlatten = 0.5f;
    private const float HubInset = 0.13f;

    // Crane, folded forward over the cab.
    private const float TurretScale = 1.8f;
    private const float TurretZ = -1.3f;
    private const float BoomPitch = 14f;
    private const float BoomLength = 5.4f;
    private const float CableLength = 0.35f;
    private static readonly Vector3 _turretFoot = new Vector3(0f, -0.297f, 0f);
    private static readonly Vector3 _turretPin = new Vector3(0f, 0.93f, -0.19f);
    private static readonly Vector3 _boomPivot = new Vector3(0.44f, 0.0104f, 0f);
    private static readonly Vector3 _boomScale = new Vector3(BoomLength / 0.889f, 4.2f, 4.2f);
    private static readonly Vector3 _boomHead = new Vector3(0f, -0.33f, BoomLength);
    private static readonly Vector3 _magnetRing = new Vector3(0f, 0.34f, 0f);
    private const float MagnetScale = 0.9f;

    private static readonly (string Folder, string Name, int Size)[] _parts =
    {
        ("Truck", "TruckBody", 2048),
        ("Truck", "TruckWheel", 1024),
        ("Truck", "CraneTurret", 1024),
        ("Truck", "CraneBoom", 1024),
        ("Truck", "CraneMagnet", 1024),
        ("Buggy", "BuggyBody", 2048),
        ("Buggy", "BuggyWheel", 1024),
    };

    public static string Assets()
    {
        AssetDatabase.Refresh();
        foreach (var part in _parts)
        {
            var path = $"{Art}/{part.Folder}/{part.Name}";
            Model(path + ".fbx");
            PackMask(path);
            Texture(path + "_BaseColor.png", part.Size, true, false);
            Texture(path + "_Normal.png", part.Size, false, true);
            Texture(path + "_Mask.png", part.Size, false, false);
            Look(part.Name, path);
        }
        return "ok";
    }

    public static string Prefabs()
    {
        // In Play the vehicle wakes while it is being built and its runtime colliders would be saved into the prefab.
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Leave Play mode first.");
        if (!AssetDatabase.IsValidFolder(Vehicles + "/Prefabs")) AssetDatabase.CreateFolder(Vehicles, "Prefabs");
        var truck = Vehicle("Truck", Vehicles + "/Truck.asset", null, (root, config) =>
        {
            var body = Part("Body", root, "Truck", "TruckBody", Vector3.zero, _truckBodyScale, BodyYaw);
            body.localPosition = _truckBodyPosition;
            Crane(root, body);
            Wheels(root, config, "Truck", "TruckWheel");
        }, WireCrane);
        var buggy = Vehicle("Buggy", Vehicles + "/Buggy.asset", Vehicles + "/BuggyAbilities.asset", (root, config) =>
        {
            var body = Part("Body", root, "Buggy", "BuggyBody", _buggyBodyPivot, _buggyBodyScale, BodyYaw);
            body.localPosition = _buggyBodyPosition;
            Wheels(root, config, "Buggy", "BuggyWheel");
            MoveHubs(root, body);
        }, MakeMagnetic);
        return truck + "\n" + buggy;
    }

    private static string Vehicle(string name, string configPath, string abilitiesPath, System.Action<Transform, VehicleConfig> look,
        System.Action<GameObject, VehicleBody> equip)
    {
        var config = AssetDatabase.LoadAssetAtPath<VehicleConfig>(configPath);
        if (config == null) throw new FileNotFoundException("Vehicle config missing.", configPath);
        var root = new GameObject(name);
        root.SetActive(false);
        var body = root.AddComponent<Rigidbody>();
        look(root.transform, config);
        // The solid colliders are drawn by hand (VehicleColliderSetup.cs); a rebuilt prefab keeps the ones it had.
        var old = AssetDatabase.LoadAssetAtPath<GameObject>($"{Vehicles}/Prefabs/{name}.prefab");
        var kept = old == null ? null : old.transform.Find("Colliders");
        if (kept != null) Object.Instantiate(kept.gameObject, root.transform).name = "Colliders";

        var vehicle = root.AddComponent<VehicleBody>();
        var so = new SerializedObject(vehicle);
        so.FindProperty("_config").objectReferenceValue = config;
        so.FindProperty("_abilities").objectReferenceValue =
            abilitiesPath == null ? null : AssetDatabase.LoadAssetAtPath<BuggyAbilitiesConfig>(abilitiesPath);
        so.FindProperty("_body").objectReferenceValue = body;
        so.FindProperty("_displayName").stringValue = name;
        var wheels = root.transform.Find("Wheels");
        var list = so.FindProperty("_wheelVisuals");
        list.arraySize = wheels.childCount;
        for (var i = 0; i < wheels.childCount; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = wheels.GetChild(i);
        so.ApplyModifiedPropertiesWithoutUndo();
        equip(root, vehicle);

        var bounds = Bounds(root);
        root.SetActive(true);
        PrefabUtility.SaveAsPrefabAsset(root, $"{Vehicles}/Prefabs/{name}.prefab");
        Object.DestroyImmediate(root);
        return $"{name}: visual min {bounds.min:F2} max {bounds.max:F2} size {bounds.size:F2}";
    }

    private static Bounds Bounds(GameObject root)
    {
        var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
        var bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        return bounds;
    }

    /// <summary>
    /// A holder whose origin is the model's pivot point (in model units): the holder turns, the child below it scales along
    /// the model's own axes, so a turned part never shears.
    /// </summary>
    private static Transform Part(string name, Transform parent, string folder, string model, Vector3 pivot, Vector3 scale, float yaw)
    {
        var holder = new GameObject(name).transform;
        holder.SetParent(parent, false);
        var turn = new GameObject("Mesh").transform;
        turn.SetParent(holder, false);
        turn.localRotation = Quaternion.Euler(0f, yaw, 0f);
        var fit = new GameObject("Fit").transform;
        fit.SetParent(turn, false);
        fit.localScale = scale;
        fit.localPosition = -Vector3.Scale(pivot, scale);
        var source = AssetDatabase.LoadAssetAtPath<GameObject>($"{Art}/{folder}/{model}.fbx");
        if (source == null) throw new FileNotFoundException("Model missing.", model);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
        instance.transform.SetParent(fit, false);
        instance.GetComponentInChildren<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>($"{Materials}/{model}.mat");
        return holder;
    }

    /// <summary>One visual per wheel spot, in the config's order: VehicleBody drives each from its WheelCollider.</summary>
    private static void Wheels(Transform root, VehicleConfig config, string folder, string model)
    {
        var wheels = new GameObject("Wheels").transform;
        wheels.SetParent(root, false);
        var mesh = AssetDatabase.LoadAssetAtPath<GameObject>($"{Art}/{folder}/{model}.fbx");
        var sample = (GameObject)Object.Instantiate(mesh);
        var size = sample.GetComponentInChildren<MeshRenderer>().bounds.size;
        Object.DestroyImmediate(sample);
        // The model's axle runs along its Z, the rim's face towards +Z.
        var radial = config.WheelRadius * 2f / Mathf.Max(size.x, size.y);
        var scale = new Vector3(radial, radial, config.WheelWidth / size.z);
        for (var i = 0; i < config.Wheels.Length; i++)
        {
            var spot = config.Wheels[i].Position;
            var wheel = Part("Wheel " + i, wheels, folder, model, Vector3.zero, scale, spot.x > 0f ? 90f : -90f);
            wheel.localPosition = spot + Vector3.down * config.Travel * 0.5f;
        }
    }

    private static void MoveHubs(Transform root, Transform body)
    {
        var filter = body.GetComponentInChildren<MeshFilter>(true);
        var source = AssetDatabase.LoadAssetAtPath<GameObject>($"{Art}/Buggy/BuggyBody.fbx").GetComponentInChildren<MeshFilter>();
        var mesh = source.sharedMesh;
        var toModel = source.transform.localToWorldMatrix;
        var points = mesh.vertices.Select(v => toModel.MultiplyPoint3x4(v)).ToArray();
        var triangles = mesh.triangles;
        var pieces = Pieces(points, triangles);
        var hubs = pieces.Where(p => Mathf.Abs(p.Bounds.center.z) > HubOut && p.Bounds.center.y < HubLow).ToList();
        var rest = pieces.Except(hubs).SelectMany(p => p.Triangles).ToList();
        filter.sharedMesh = Cut(mesh, rest, Vector3.zero, $"{Art}/Buggy/BuggyBodyTrimmed.asset");

        var wheels = root.Find("Wheels");
        for (var i = 0; i < wheels.childCount; i++)
        {
            var wheel = wheels.GetChild(i);
            var left = wheel.localPosition.x < 0f;
            var front = wheel.localPosition.z > 0f;
            // The model faces +X, so its +Z is the vehicle's left.
            var mine = hubs.Where(p => p.Bounds.center.z > 0f == left && p.Bounds.center.x > _buggyBodyPivot.x == front).ToList();
            if (mine.Count == 0) throw new System.InvalidOperationException("No hub found for " + wheel.name);
            // The disc is the largest piece; its middle goes on the axle.
            var centre = mine.OrderByDescending(p => p.Triangles.Count).First().Bounds.center;
            var offset = source.transform.worldToLocalMatrix.MultiplyPoint3x4(centre);
            var hub = Cut(mesh, mine.SelectMany(p => p.Triangles).ToList(), offset, $"{Art}/Buggy/BuggyHub{i}.asset");

            var scale = new Vector3(_buggyBodyScale.x, _buggyBodyScale.y, _buggyBodyScale.z * HubFlatten);
            var holder = Part("Hub", wheel, "Buggy", "BuggyBody", Vector3.zero, scale, BodyYaw);
            holder.localPosition = new Vector3(left ? HubInset : -HubInset, 0f, 0f);
            holder.GetComponentInChildren<MeshFilter>(true).sharedMesh = hub;
        }
    }

    private sealed class Piece
    {
        public Bounds Bounds;
        public readonly List<int> Triangles = new List<int>();
    }

    /// <summary>The mesh's connected pieces (vertices welded by position); Meshy's smart topology keeps parts apart.</summary>
    private static List<Piece> Pieces(Vector3[] points, int[] triangles)
    {
        var parent = Enumerable.Range(0, points.Length).ToArray();
        int Find(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        void Join(int a, int b) => parent[Find(a)] = Find(b);
        var seen = new Dictionary<Vector3Int, int>();
        for (var i = 0; i < points.Length; i++)
        {
            var key = Vector3Int.RoundToInt(points[i] * 20000f);
            if (seen.TryGetValue(key, out var other)) Join(i, other);
            else seen[key] = i;
        }
        for (var t = 0; t < triangles.Length; t += 3)
        {
            Join(triangles[t], triangles[t + 1]);
            Join(triangles[t], triangles[t + 2]);
        }
        var pieces = new Dictionary<int, Piece>();
        for (var t = 0; t < triangles.Length; t += 3)
        {
            var key = Find(triangles[t]);
            if (!pieces.TryGetValue(key, out var piece)) pieces[key] = piece = new Piece { Bounds = new Bounds(points[triangles[t]], Vector3.zero) };
            for (var k = 0; k < 3; k++)
            {
                piece.Bounds.Encapsulate(points[triangles[t + k]]);
                piece.Triangles.Add(triangles[t + k]);
            }
        }
        return pieces.Values.ToList();
    }

    /// <summary>A mesh asset of these triangles of the source, moved so <paramref name="origin"/> is its zero.</summary>
    private static Mesh Cut(Mesh source, List<int> triangles, Vector3 origin, string path)
    {
        var map = new Dictionary<int, int>();
        var indices = new int[triangles.Count];
        for (var i = 0; i < indices.Length; i++)
        {
            if (!map.TryGetValue(triangles[i], out var index)) map[triangles[i]] = index = map.Count;
            indices[i] = index;
        }
        var order = map.OrderBy(pair => pair.Value).Select(pair => pair.Key).ToArray();
        var vertices = source.vertices;
        var normals = source.normals;
        var tangents = source.tangents;
        var uv = source.uv;
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        var isNew = mesh == null;
        if (isNew) mesh = new Mesh();
        mesh.Clear();
        mesh.vertices = order.Select(i => vertices[i] - origin).ToArray();
        mesh.normals = order.Select(i => normals[i]).ToArray();
        mesh.tangents = order.Select(i => tangents[i]).ToArray();
        mesh.uv = order.Select(i => uv[i]).ToArray();
        mesh.triangles = indices;
        mesh.RecalculateBounds();
        mesh.name = Path.GetFileNameWithoutExtension(path);
        if (isNew) AssetDatabase.CreateAsset(mesh, path);
        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssetIfDirty(mesh);
        return mesh;
    }

    /// <summary>The crane's parts; <see cref="WireCrane"/> makes them work once the truck has its VehicleBody.</summary>
    private static void Crane(Transform root, Transform body)
    {
        var crane = new GameObject("Crane").transform;
        crane.SetParent(root, false);
        var turret = Part("CraneTurret", crane, "Truck", "CraneTurret", _turretFoot, Vector3.one * TurretScale, 180f);
        turret.localPosition = new Vector3(0f, BedHeight(body, TurretZ), TurretZ);
        var boom = Part("CraneBoom", turret, "Truck", "CraneBoom", _boomPivot, _boomScale, 90f);
        boom.localPosition = _turretPin;
        boom.localRotation = Quaternion.Euler(-BoomPitch, 0f, 0f);
        var tip = new GameObject("BoomTip").transform;
        tip.SetParent(boom, false);
        tip.localPosition = _boomHead;
        // The magnet hangs plumb whatever the boom's pitch.
        tip.localRotation = Quaternion.Euler(BoomPitch, 0f, 0f);
        var magnet = Part("CraneMagnet", tip, "Truck", "CraneMagnet", _magnetRing, Vector3.one * MagnetScale, 0f);
        magnet.localPosition = Vector3.down * CableLength;
    }

    /// <summary>The magnet's body, the cable and marker lines and the TruckCrane that runs them.</summary>
    private static void WireCrane(GameObject root, VehicleBody vehicle)
    {
        var config = AssetDatabase.LoadAssetAtPath<CraneConfig>(Vehicles + "/Crane.asset");
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<CraneConfig>();
            AssetDatabase.CreateAsset(config, Vehicles + "/Crane.asset");
        }
        var turret = root.transform.Find("Crane/CraneTurret");
        var boom = turret.Find("CraneBoom");
        var tip = boom.Find("BoomTip");
        var magnet = tip.Find("CraneMagnet");

        // The magnet hangs upright with the truck at the origin, so its renderers' world box is its own box.
        var renderers = magnet.GetComponentsInChildren<MeshRenderer>(true);
        var bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        var magnetBody = magnet.gameObject.AddComponent<Rigidbody>();
        var box = magnet.gameObject.AddComponent<BoxCollider>();
        box.center = magnet.InverseTransformPoint(bounds.center);
        box.size = bounds.size;

        var crane = root.AddComponent<TruckCrane>();
        Wire(crane, ("_config", config), ("_vehicle", vehicle), ("_turret", turret), ("_boom", boom), ("_tip", tip),
            ("_magnet", magnetBody), ("_magnetCollider", box));

        var parent = root.transform.Find("Crane");
        var rope = Line("Cable", parent, Flat("Cable", new Color(0.16f, 0.14f, 0.13f)));
        Wire(rope.gameObject.AddComponent<CraneRope>(), ("_crane", crane), ("_line", rope));
        var ring = Line("Drop Marker", parent, Flat("CraneMarker", new Color(1f, 0.78f, 0.1f)));
        Wire(ring.gameObject.AddComponent<MagnetDropMarker>(), ("_crane", crane), ("_line", ring));
    }

    private static void MakeMagnetic(GameObject root, VehicleBody vehicle)
    {
        var magnetic = root.AddComponent<Magnetic>();
        Wire(magnetic, ("_body", root.GetComponent<Rigidbody>()), ("_vehicle", vehicle));
    }

    private static void Wire(Object target, params (string Field, Object Value)[] fields)
    {
        var so = new SerializedObject(target);
        foreach (var field in fields) so.FindProperty(field.Field).objectReferenceValue = field.Value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static LineRenderer Line(string name, Transform parent, Material material)
    {
        var line = new GameObject(name).AddComponent<LineRenderer>();
        line.transform.SetParent(parent, false);
        line.sharedMaterial = material;
        line.useWorldSpace = true;
        line.generateLightingData = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.numCornerVertices = 2;
        line.positionCount = 0;
        return line;
    }

    /// <summary>The cargo bed's floor under this point of the truck, found on the body mesh itself.</summary>
    private static float BedHeight(Transform body, float z)
    {
        var filter = body.GetComponentInChildren<MeshFilter>(true);
        var probe = new GameObject("Probe");
        probe.transform.SetPositionAndRotation(filter.transform.position, filter.transform.rotation);
        probe.transform.localScale = filter.transform.lossyScale;
        // The fit's scale runs along the model's axes, the same axes as the mesh's own, so lossyScale is exact here.
        var collider = probe.AddComponent<MeshCollider>();
        collider.sharedMesh = filter.sharedMesh;
        Physics.SyncTransforms();
        var hit = collider.Raycast(new Ray(new Vector3(0f, 10f, z), Vector3.down), out var info, 20f);
        Object.DestroyImmediate(probe);
        if (!hit) throw new System.InvalidOperationException("No cargo bed under the crane.");
        return info.point.y;
    }

    /// <summary>An unlit one-colour material for a line; an existing one is left as it is.</summary>
    private static Material Flat(string name, Color color)
    {
        var path = $"{Materials}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetColor("_BaseColor", color);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void Model(string path)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        if (importer == null) throw new FileNotFoundException("Model missing.", path);
        // The turned parts shade in fans with Meshy's normals; recalculated with hard edges they stay flat.
        var hard = path.Contains("CraneTurret") || path.Contains("CraneMagnet");
        var normals = hard ? ModelImporterNormals.Calculate : ModelImporterNormals.Import;
        if (importer.materialImportMode == ModelImporterMaterialImportMode.None && importer.generateMeshLods &&
            importer.importNormals == normals) return;
        importer.importNormals = normals;
        importer.normalSmoothingAngle = 35f;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importAnimation = false;
        importer.animationType = ModelImporterAnimationType.None;
        importer.importCameras = false;
        importer.importLights = false;
        importer.generateMeshLods = true;
        importer.SaveAndReimport();
    }

    /// <summary>URP Lit reads metallic from red and smoothness from alpha. The two source maps go once packed.</summary>
    private static void PackMask(string path)
    {
        var metallicPath = path + "_Metallic.png";
        var roughnessPath = path + "_Roughness.png";
        if (!File.Exists(metallicPath) || !File.Exists(roughnessPath)) return;
        var metallic = Read(metallicPath);
        var roughness = Read(roughnessPath);
        var width = roughness.width;
        var height = roughness.height;
        var rough = roughness.GetPixels32();
        var mask = new Color32[rough.Length];
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var i = y * width + x;
                var metal = (byte)Mathf.RoundToInt(metallic.GetPixelBilinear((x + 0.5f) / width, (y + 0.5f) / height).r * 255f);
                mask[i] = new Color32(metal, metal, metal, (byte)(255 - rough[i].r));
            }
        var packed = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
        packed.SetPixels32(mask);
        File.WriteAllBytes(path + "_Mask.png", packed.EncodeToPNG());
        Object.DestroyImmediate(packed);
        Object.DestroyImmediate(metallic);
        Object.DestroyImmediate(roughness);
        AssetDatabase.ImportAsset(path + "_Mask.png");
        AssetDatabase.DeleteAsset(metallicPath);
        AssetDatabase.DeleteAsset(roughnessPath);
    }

    private static Texture2D Read(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        texture.LoadImage(File.ReadAllBytes(path));
        return texture;
    }

    private static void Texture(string path, int size, bool colour, bool normal)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) throw new FileNotFoundException("Texture missing.", path);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        if (!normal)
        {
            importer.sRGBTexture = colour;
            importer.alphaSource = colour ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
        }
        importer.maxTextureSize = size;
        importer.SaveAndReimport();
    }

    private static void Look(string name, string path)
    {
        var assetPath = $"{Materials}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, assetPath);
        }
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_BaseColor.png"));
        material.SetColor("_BaseColor", Color.white);
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_Normal.png"));
        material.EnableKeyword("_NORMALMAP");
        // The sand rims are marked as metal and turn into dark mirrors under the canyon sky: wheels stay paint.
        var painted = name.EndsWith("Wheel");
        material.SetTexture("_MetallicGlossMap", painted ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path + "_Mask.png"));
        if (painted) material.DisableKeyword("_METALLICSPECGLOSSMAP");
        else material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", painted ? 0.3f : 0.6f);
        material.enableInstancing = true;
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
    }
}
