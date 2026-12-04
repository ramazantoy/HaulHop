// Creates the course assets: texture import settings, materials, terrain layers, palette, config, vehicle sizes, terrain data.
// The textures come from FetchPbr.py. Safe to run again.
// Run: unity command script run --file .claude/scripts/CourseSetup.cs --entry ClaudeCourseSetup.Assets --timeout 600
using System.IO;
using HaulHop.Course;
using UnityEditor;
using UnityEngine;

public static class ClaudeCourseSetup
{
    private const string Folder = "Assets/Game/Environment";
    private const string Textures = Folder + "/Textures";

    /// <summary>How far a texture's average colour is pulled to the palette colour (0 = as photographed).</summary>
    private const float TintStrength = 0.6f;

    public static string Assets()
    {
        Directory.CreateDirectory(Folder + "/Materials");
        Directory.CreateDirectory(Folder + "/TerrainLayers");
        AssetDatabase.Refresh();
        ImportTextures();

        var sand = Surface("Sand", "#AD8759");
        var road = Surface("Road", "#866044");
        var rockLight = Surface("RockLight", "#CC8D5C");
        var rockMid = Surface("RockMid", "#AA5532");
        var rockDark = Surface("RockDark", "#633D2C");
        var wood = Surface("Wood", "#8C603C");
        var metal = Surface("Metal", "#77726C");
        var hazard = Surface("Hazard", "#DDA23A");

        var palette = Load<CoursePalette>(Folder + "/CoursePalette.asset", CreateInstance<CoursePalette>);
        var so = new SerializedObject(palette);
        Set(so, "_sand", Floor(Triplanar("Sand", sand, 5f), road));
        Set(so, "_rockLight", Triplanar("RockLight", rockLight, 5f, sand));
        Set(so, "_rockMid", Triplanar("RockMid", rockMid, 7f, sand));
        Set(so, "_rockDark", Triplanar("RockDark", rockDark, 6f, sand));
        Set(so, "_wood", Triplanar("Wood", wood, 2.5f));
        Set(so, "_metal", Triplanar("Metal", metal, 2.5f, null, 0.85f));
        Set(so, "_hazard", Triplanar("Hazard", hazard, 3f, null, 0.25f));
        Set(so, "_water", Water());
        Set(so, "_checkpoint", Mat("Checkpoint", "#F2B93C"));
        Set(so, "_plateTruck", Mat("PlateTruck", "#E8751A"));
        Set(so, "_plateBuggy", Mat("PlateBuggy", "#2AA8D8"));

        var layers = so.FindProperty("_terrainLayers");
        layers.arraySize = 5;
        var terrainLayers = new[]
        {
            Layer("Sand", sand, 6f), Layer("RockLight", rockLight, 9f), Layer("RockMid", rockMid, 12f),
            Layer("RockDark", rockDark, 11f), Layer("Road", road, 5f),
        };
        for (var i = 0; i < terrainLayers.Length; i++) layers.GetArrayElementAtIndex(i).objectReferenceValue = terrainLayers[i];
        Set(so, "_terrain", TerrainMaterial(new[] { sand, rockLight, rockMid, rockDark, road }));
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(palette);
        AssetDatabase.SaveAssetIfDirty(palette);

        DecorAssets(RockMaterial("RockLight"), RockMaterial("RockMid"), RockMaterial("RockDark"));

        var config = Load<CourseConfig>(Folder + "/CourseConfig.asset", CreateInstance<CourseConfig>);
        var configSo = new SerializedObject(config);
        configSo.FindProperty("_heightmapResolution").intValue = 1025;
        configSo.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssetIfDirty(config);
        Load<VehicleSizes>("Assets/Game/Vehicles/VehicleSizes.asset", CreateInstance<VehicleSizes>);
        if (AssetDatabase.LoadAssetAtPath<TerrainData>(Folder + "/CanyonTerrain.asset") == null)
        {
            AssetDatabase.CreateAsset(new TerrainData(), Folder + "/CanyonTerrain.asset");
        }
        return "ok";
    }

    private static T CreateInstance<T>() where T : ScriptableObject => ScriptableObject.CreateInstance<T>();

    private static T Load<T>(string path, System.Func<T> create) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        asset = create();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void Set(SerializedObject so, string field, Object value) => so.FindProperty(field).objectReferenceValue = value;

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out var color);
        return color;
    }

    private static void ImportTextures()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Textures }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var normal = path.Contains("_Normal");
            var mask = path.Contains("_Mask");
            var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType == type && importer.sRGBTexture == !(normal || mask) && importer.anisoLevel == 4) continue;
            importer.textureType = type;
            importer.sRGBTexture = !(normal || mask);
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.maxTextureSize = 2048;
            importer.anisoLevel = 4;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }

    private struct SurfaceTextures
    {
        public Texture2D BaseColor;
        public Texture2D Normal;
        public Texture2D Mask;

        /// <summary>Linear multiplier that pulls the texture's average colour towards the palette colour.</summary>
        public Color Tint;
    }

    private static SurfaceTextures Surface(string name, string hex)
    {
        var prefix = $"{Textures}/{name}/{name}";
        var average = AverageLinear(prefix + "_BaseColor.jpg");
        var target = Hex(hex).linear;
        return new SurfaceTextures
        {
            BaseColor = Texture(prefix + "_BaseColor.jpg"),
            Normal = Texture(prefix + "_Normal.jpg"),
            Mask = Texture(prefix + "_Mask.png"),
            Tint = new Color(Pull(target.r, average.r), Pull(target.g, average.g), Pull(target.b, average.b), 1f),
        };
    }

    private static float Pull(float target, float average) => Mathf.Lerp(1f, Mathf.Clamp(target / Mathf.Max(average, 0.01f), 0.25f, 4f), TintStrength);

    private static Texture2D Texture(string path)
    {
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null) throw new FileNotFoundException("Run FetchPbr.py first.", path);
        return texture;
    }

    private static Color AverageLinear(string path)
    {
        var texture = new Texture2D(2, 2);
        texture.LoadImage(File.ReadAllBytes(path));
        var pixels = texture.GetPixels32();
        double r = 0, g = 0, b = 0;
        var count = 0;
        for (var i = 0; i < pixels.Length; i += 37)
        {
            var linear = ((Color)pixels[i]).linear;
            r += linear.r;
            g += linear.g;
            b += linear.b;
            count++;
        }
        Object.DestroyImmediate(texture);
        return new Color((float)(r / count), (float)(g / count), (float)(b / count), 1f);
    }

    private static Material MaterialAt(string name, string shader)
    {
        var path = $"{Folder}/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find(shader);
        return material;
    }

    private static Material Save(Material material)
    {
        material.enableInstancing = true;
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }

    private static Material Triplanar(string name, SurfaceTextures textures, float tileSize, SurfaceTextures? top = null, float metallic = 0f)
    {
        var material = MaterialAt(name, "HaulHop/Course Triplanar");
        material.SetTexture("_BaseMap", textures.BaseColor);
        material.SetTexture("_BumpMap", textures.Normal);
        material.SetTexture("_MaskMap", textures.Mask);
        material.SetColor("_BaseColor", textures.Tint.gamma);
        material.SetFloat("_TileSize", tileSize);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", metallic > 0f ? 0.8f : 0.55f);
        material.SetFloat("_UseTop", top.HasValue ? 1f : 0f);
        if (top.HasValue)
        {
            material.EnableKeyword("_TOPLAYER");
            material.SetTexture("_TopMap", top.Value.BaseColor);
            material.SetTexture("_TopBumpMap", top.Value.Normal);
            material.SetTexture("_TopMaskMap", top.Value.Mask);
            material.SetColor("_TopColor", top.Value.Tint.gamma);
            material.SetFloat("_TopTileSize", 5f);
            material.SetFloat("_TopStart", 0.8f);
        }
        else material.DisableKeyword("_TOPLAYER");
        return Save(material);
    }

    /// <summary>The floor slabs carry the same driven track as the terrain, so the road runs on across them.</summary>
    private static Material Floor(Material material, SurfaceTextures road)
    {
        material.SetFloat("_UseTrack", 1f);
        material.EnableKeyword("_TRACK");
        material.SetTexture("_TrackMap", road.BaseColor);
        material.SetTexture("_TrackBumpMap", road.Normal);
        material.SetTexture("_TrackMaskMap", road.Mask);
        material.SetColor("_TrackColor", road.Tint.gamma);
        material.SetFloat("_TrackTileSize", 5f);
        material.SetFloat("_Smoothness", 0.35f);
        return Save(material);
    }

    private static Material RockMaterial(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Folder}/Materials/{name}.mat");

    private static void DecorAssets(Material light, Material mid, Material dark)
    {
        Directory.CreateDirectory(Folder + "/Art/Rocks");
        AssetDatabase.Refresh();
        var rocks = new Mesh[6];
        for (var i = 0; i < rocks.Length; i++) rocks[i] = RockMesh($"{Folder}/Art/Rocks/Rock{i + 1}.asset", 31 + i * 17, 3);
        var pebbles = new Mesh[3];
        for (var i = 0; i < pebbles.Length; i++) pebbles[i] = RockMesh($"{Folder}/Art/Rocks/Pebble{i + 1}.asset", 211 + i * 13, 1);

        var set = Load<DecorSet>(Folder + "/DecorSet.asset", CreateInstance<DecorSet>);
        var so = new SerializedObject(set);
        var groups = so.FindProperty("_groups");
        groups.arraySize = 4;
        Group(groups, 0, "Foot boulders", rocks, mid, true, new DecorRule(4f, -0.5f, 0.5f, 1f, 3.4f, 1.3f, 0.08f));
        Group(groups, 1, "Foot rubble", rocks, light, true, new DecorRule(3.2f, -0.6f, 0.5f, 0.45f, 1.2f, 1.1f, 0.2f));
        Group(groups, 2, "Rim rocks", rocks, light, true, new DecorRule(7f, 7f, 22f, 1.5f, 6f, 0f, 0.15f));
        Group(groups, 3, "Pebbles", pebbles, dark, false, new DecorRule(1.5f, -1.8f, 0.3f, 0.12f, 0.45f, 2.2f, 0.3f));
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(set);
        AssetDatabase.SaveAssetIfDirty(set);
    }

    private static void Group(SerializedProperty groups, int index, string name, Mesh[] meshes, Material material, bool shadows, DecorRule rule)
    {
        var group = groups.GetArrayElementAtIndex(index);
        group.FindPropertyRelative("Name").stringValue = name;
        var list = group.FindPropertyRelative("Meshes");
        list.arraySize = meshes.Length;
        for (var i = 0; i < meshes.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = meshes[i];
        group.FindPropertyRelative("Material").objectReferenceValue = material;
        group.FindPropertyRelative("CastShadows").boolValue = shadows;
        var target = group.FindPropertyRelative("Rule");
        target.FindPropertyRelative("Spacing").floatValue = rule.Spacing;
        target.FindPropertyRelative("OffsetMin").floatValue = rule.OffsetMin;
        target.FindPropertyRelative("OffsetMax").floatValue = rule.OffsetMax;
        target.FindPropertyRelative("SizeMin").floatValue = rule.SizeMin;
        target.FindPropertyRelative("SizeMax").floatValue = rule.SizeMax;
        target.FindPropertyRelative("Intrusion").floatValue = rule.Intrusion;
        target.FindPropertyRelative("Sink").floatValue = rule.Sink;
    }

    /// <summary>
    /// A faceted boulder about one metre across: a subdivided icosahedron, pushed in and out by noise and sliced by a few
    /// planes, with hard edges.
    /// </summary>
    private static Mesh RockMesh(string path, int seed, int subdivisions)
    {
        var random = new System.Random(seed);
        float Next() => (float)random.NextDouble();
        var t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var corners = new[]
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        int[] faces =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };
        var triangles = new System.Collections.Generic.List<Vector3>();
        foreach (var index in faces) triangles.Add(corners[index].normalized);
        for (var level = 0; level < subdivisions; level++)
        {
            var finer = new System.Collections.Generic.List<Vector3>();
            for (var i = 0; i < triangles.Count; i += 3)
            {
                Vector3 a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                Vector3 ab = (a + b).normalized, bc = (b + c).normalized, ca = (c + a).normalized;
                finer.AddRange(new[] { a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca });
            }
            triangles = finer;
        }

        var offset = new Vector3(Next(), Next(), Next()) * 50f;
        var planes = new Vector4[9];
        for (var i = 0; i < planes.Length; i++)
        {
            var normal = new Vector3(Next() - 0.5f, Next() - 0.5f, Next() - 0.5f).normalized;
            planes[i] = new Vector4(normal.x, normal.y, normal.z, 0.34f + 0.14f * Next());
        }
        var squash = new Vector3(0.9f + 0.3f * Next(), 0.6f + 0.35f * Next(), 0.9f + 0.3f * Next());
        var vertices = new Vector3[triangles.Count];
        var indices = new int[triangles.Count];
        for (var i = 0; i < vertices.Length; i++)
        {
            var d = triangles[i];
            var p = d * 1.7f + offset;
            var noise = (Mathf.PerlinNoise(p.x, p.y) + Mathf.PerlinNoise(p.y + 11f, p.z) + Mathf.PerlinNoise(p.z + 23f, p.x)) / 3f;
            var fine = (Mathf.PerlinNoise(p.x * 3f, p.z * 3f + p.y) - 0.5f) * 0.12f;
            var v = d * (0.55f * (1f + (noise - 0.5f) * 1.1f + fine));
            foreach (var plane in planes)
            {
                var normal = new Vector3(plane.x, plane.y, plane.z);
                var over = Vector3.Dot(v, normal) - plane.w;
                if (over > 0f) v -= normal * over;
            }
            vertices[i] = Vector3.Scale(v, squash);
            indices[i] = i;
        }

        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        var isNew = mesh == null;
        if (isNew) mesh = new Mesh();
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = indices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mesh.name = Path.GetFileNameWithoutExtension(path);
        if (isNew) AssetDatabase.CreateAsset(mesh, path);
        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssetIfDirty(mesh);
        return mesh;
    }

    private static Material Water()
    {
        var material = MaterialAt("Water", "HaulHop/Course Water");
        material.SetTexture("_BumpMap", Texture(Textures + "/Water/Water_Normal.png"));
        return Save(material);
    }

    private static Material Mat(string name, string hex, float smoothness = 0.35f)
    {
        var material = MaterialAt(name, "Universal Render Pipeline/Lit");
        material.SetColor("_BaseColor", Hex(hex));
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Metallic", 0f);
        return Save(material);
    }

    private static Material TerrainMaterial(SurfaceTextures[] layers)
    {
        var material = MaterialAt("Terrain", "HaulHop/Course Terrain");
        for (var i = 0; i < layers.Length; i++)
        {
            material.SetTexture("_Albedo" + i, layers[i].BaseColor);
            material.SetTexture("_Bump" + i, layers[i].Normal);
            material.SetTexture("_Mask" + i, layers[i].Mask);
            material.SetColor("_Tint" + i, layers[i].Tint.gamma);
        }
        material.SetVector("_TileSizes", new Vector4(5f, 9f, 12f, 11f));
        material.SetFloat("_Macro", 0.35f);
        material.SetFloat("_RoadTileSize", 5f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }

    private static TerrainLayer Layer(string name, SurfaceTextures textures, float tileSize)
    {
        var path = $"{Folder}/TerrainLayers/{name}.terrainlayer";
        var layer = Load<TerrainLayer>(path, () => new TerrainLayer());
        layer.diffuseTexture = textures.BaseColor;
        layer.normalMapTexture = textures.Normal;
        layer.maskMapTexture = textures.Mask;
        layer.normalScale = 1f;
        layer.tileSize = new Vector2(tileSize, tileSize);
        layer.diffuseRemapMin = Vector4.zero;
        layer.diffuseRemapMax = new Vector4(textures.Tint.r, textures.Tint.g, textures.Tint.b, 1f);
        layer.maskMapRemapMin = Vector4.zero;
        layer.maskMapRemapMax = new Vector4(0f, 1f, 1f, 0.55f);
        layer.metallic = 0f;
        layer.smoothness = 0.2f;
        EditorUtility.SetDirty(layer);
        AssetDatabase.SaveAssetIfDirty(layer);
        return layer;
    }
}
