// Gives the course palette the gate, plate, elevator and lever models (Assets/Game/Stations/Art): their materials, and the meshes out of the FBX files.
// Run: unity command script run --file .claude/scripts/StationArtSetup.cs --entry ClaudeStationArtSetup.Run
// Then rebuild the course (GameplaySceneSetup.cs, or the Course's Rebuild button).
using HaulHop.Course;
using UnityEditor;
using UnityEngine;

public static class ClaudeStationArtSetup
{
    private const string Art = "Assets/Game/Stations/Art";

    public static string Run()
    {
        var gate = Mesh($"{Art}/Gate/Gate.fbx");
        var plate = Mesh($"{Art}/Plate/Plate.fbx");
        var gateMaterial = Material($"{Art}/Materials/Gate.mat", $"{Art}/Gate/Gate_base_color.png");
        var plateMaterial = Material($"{Art}/Materials/Plate.mat", $"{Art}/Plate/Plate_base_color.png");

        var elevatorMaterial = Material($"{Art}/Materials/Elevator.mat", $"{Art}/Elevator/Elevator_base_color.png");
        var leverMaterial = Material($"{Art}/Materials/Lever.mat", $"{Art}/Lever/Lever_base_color.png");

        var palette = AssetDatabase.LoadAssetAtPath<CoursePalette>("Assets/Game/Environment/CoursePalette.asset");
        var so = new SerializedObject(palette);
        so.FindProperty("_gateMesh").objectReferenceValue = gate;
        so.FindProperty("_gateMaterial").objectReferenceValue = gateMaterial;
        so.FindProperty("_plateMesh").objectReferenceValue = plate;
        so.FindProperty("_plateMaterial").objectReferenceValue = plateMaterial;
        so.FindProperty("_elevatorMesh").objectReferenceValue = Mesh($"{Art}/Elevator/Elevator.fbx");
        so.FindProperty("_elevatorMaterial").objectReferenceValue = elevatorMaterial;
        so.FindProperty("_leverMesh").objectReferenceValue = Mesh($"{Art}/Lever/Lever.fbx");
        so.FindProperty("_leverMaterial").objectReferenceValue = leverMaterial;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(palette);
        AssetDatabase.SaveAssetIfDirty(palette);
        return "ok";
    }

    private static Mesh Mesh(string path)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Mesh mesh) return mesh;
        }
        throw new System.IO.FileNotFoundException("No mesh in the model.", path);
    }

    private static Material Material(string path, string texturePath)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            if (!AssetDatabase.IsValidFolder($"{Art}/Materials")) AssetDatabase.CreateFolder(Art, "Materials");
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Smoothness", 0.15f);
        material.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }
}
