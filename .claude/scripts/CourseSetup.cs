// Creates the course assets (materials, terrain layers, palette, config, vehicle sizes, terrain data) if they are missing.
// Run: unity command script run --file .claude/scripts/CourseSetup.cs --entry ClaudeCourseSetup.Assets
using System.IO;
using HaulHop.Course;
using UnityEditor;
using UnityEngine;

public static class ClaudeCourseSetup
{
    private const string Folder = "Assets/Game/Environment";

    public static string Assets()
    {
        Directory.CreateDirectory(Folder + "/Materials");
        Directory.CreateDirectory(Folder + "/TerrainLayers");
        AssetDatabase.Refresh();

        var palette = Load<CoursePalette>(Folder + "/CoursePalette.asset", CreateInstance<CoursePalette>);
        var so = new SerializedObject(palette);
        Set(so, "_sand", Mat("Sand", "#DDB67C"));
        Set(so, "_rockLight", Mat("RockLight", "#E69A5C"));
        Set(so, "_rockMid", Mat("RockMid", "#B8512A"));
        Set(so, "_rockDark", Mat("RockDark", "#5E3424"));
        Set(so, "_wood", Mat("Wood", "#8A5A33"));
        Set(so, "_metal", Mat("Metal", "#6E6A66"));
        Set(so, "_hazard", Mat("Hazard", "#F2B93C"));
        Set(so, "_water", Mat("Water", "#5C8C96", 0.85f));
        Set(so, "_checkpoint", Mat("Checkpoint", "#F2B93C"));
        Set(so, "_plateTruck", Mat("PlateTruck", "#E8751A"));
        Set(so, "_plateBuggy", Mat("PlateBuggy", "#2AA8D8"));

        var layers = so.FindProperty("_terrainLayers");
        layers.arraySize = 4;
        var colors = new[] { "#DDB67C", "#E69A5C", "#B8512A", "#5E3424" };
        var names = new[] { "Sand", "RockLight", "RockMid", "RockDark" };
        for (var i = 0; i < 4; i++) layers.GetArrayElementAtIndex(i).objectReferenceValue = Layer(names[i], colors[i]);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(palette);
        AssetDatabase.SaveAssetIfDirty(palette);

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

    private static Material Mat(string name, string hex, float smoothness = 0.08f)
    {
        var path = $"{Folder}/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", Hex(hex));
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }

    private static TerrainLayer Layer(string name, string hex)
    {
        var texturePath = $"{Folder}/TerrainLayers/{name}.png";
        if (true)
        {
            File.WriteAllBytes(texturePath, NoiseTexture(Hex(hex)).EncodeToPNG());
            AssetDatabase.ImportAsset(texturePath);
        }
        var layerPath = $"{Folder}/TerrainLayers/{name}.terrainlayer";
        var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(layerPath);
        if (layer == null)
        {
            layer = new TerrainLayer();
            AssetDatabase.CreateAsset(layer, layerPath);
        }
        layer.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        layer.tileSize = new Vector2(24f, 24f);
        layer.smoothness = 0.05f;
        layer.metallic = 0f;
        EditorUtility.SetDirty(layer);
        AssetDatabase.SaveAssetIfDirty(layer);
        return layer;
    }

    /// <summary>A small tiling texture of the colour with a few percent of brightness noise, so large areas are not dead flat.</summary>
    private static Texture2D NoiseTexture(Color color)
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var n = Mathf.PerlinNoise(x / 8f % 8f + Mathf.Sin(x * 0.1f), y / 8f % 8f);
                var f = 0.94f + 0.12f * Mathf.PerlinNoise(x * 0.25f, y * 0.25f) * (0.6f + 0.4f * n);
                texture.SetPixel(x, y, new Color(color.r * f, color.g * f, color.b * f, 1f));
            }
        }
        texture.Apply();
        return texture;
    }
}
