// Puts the plank and crate models (Assets/Game/Stations/Art/<Name>) on the cargo prefabs: the "Look" child gets the model's mesh and
// texture, fitted to the prefab's collider box. The collider and everything physical stay as they are. Can be run again.
// Run: unity command script run --file .claude/scripts/CargoArtSetup.cs --entry ClaudeCargoArtSetup.Run
using UnityEditor;
using UnityEngine;

public static class ClaudeCargoArtSetup
{
    private const string Art = "Assets/Game/Stations/Art";
    private const string Cargo = "Assets/Game/Stations/Cargo";

    public static string Run()
    {
        // The plank's long axis in the model is X; the prefab's is Z.
        var log = Dress("Plank", 90f);
        // The crate is the same on every side.
        log += "\n" + Dress("Crate", 0f);
        return log;
    }

    private static string Dress(string name, float yaw)
    {
        var meshPath = $"{Art}/{name}/{name}.fbx";
        var mesh = Mesh(meshPath);
        if (mesh == null) return $"{name}: no model yet";

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Art}/{name}/{name}_base_color.png");
        var materialPath = $"{Cargo}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, materialPath);
        }
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Smoothness", 0.15f);
        material.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);

        var prefabPath = $"{Cargo}/{name}.prefab";
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var size = root.GetComponent<BoxCollider>().size;
            var look = root.transform.Find("Look");
            var rotation = Quaternion.Euler(0f, yaw, 0f);
            var bounds = mesh.bounds;
            // After the turn the model's X lies along the box's Z (and the model's Z along the box's X) for the plank.
            var fitted = Mathf.Approximately(yaw, 90f) ? new Vector3(size.z, size.y, size.x) : size;
            var scale = new Vector3(fitted.x / bounds.size.x, fitted.y / bounds.size.y, fitted.z / bounds.size.z);
            look.localRotation = rotation;
            look.localScale = scale;
            look.localPosition = -(rotation * Vector3.Scale(bounds.center, scale));
            look.GetComponent<MeshFilter>().sharedMesh = mesh;
            look.GetComponent<MeshRenderer>().sharedMaterial = material;
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            return $"{name}: dressed, box {size}, scale {scale}";
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static Mesh Mesh(string path)
    {
        if (AssetDatabase.LoadMainAssetAtPath(path) == null) return null;
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Mesh mesh) return mesh;
        }
        return null;
    }
}
