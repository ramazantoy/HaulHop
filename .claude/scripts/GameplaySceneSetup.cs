// Builds the Gameplay scene's environment: GameplayScope, Course, light, sky, fog, volume, camera. Safe to run again.
// Run: unity command script run --file .claude/scripts/GameplaySceneSetup.cs --entry ClaudeGameplaySceneSetup.Run --timeout 300
using System.IO;
using HaulHop.Course;
using HaulHop.Editor;
using HaulHop.Fly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class ClaudeGameplaySceneSetup
{
    private const string ScenePath = "Assets/Game/Scenes/Gameplay.unity";
    private const string Folder = "Assets/Game/Environment";

    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var sky = SkyMaterial();
        var volumeProfile = VolumeProfile();
        var freeCamera = LoadOrCreate<FreeCameraConfig>(Folder + "/FreeCameraConfig.asset");
        var palette = AssetDatabase.LoadAssetAtPath<CoursePalette>(Folder + "/CoursePalette.asset");
        var config = AssetDatabase.LoadAssetAtPath<CourseConfig>(Folder + "/CourseConfig.asset");
        var vehicles = AssetDatabase.LoadAssetAtPath<VehicleSizes>("Assets/Game/Vehicles/VehicleSizes.asset");
        var terrain = AssetDatabase.LoadAssetAtPath<TerrainData>(Folder + "/CanyonTerrain.asset");

        var camera = Object.FindFirstObjectByType<Camera>();
        var light = Object.FindFirstObjectByType<Light>();
        SetupLight(light);
        SetupCamera(camera);
        SetupRenderSettings(sky, light);
        SetupVolume(volumeProfile);

        var course = Find<CourseRoot>("Course");
        var so = new SerializedObject(course);
        so.FindProperty("_config").objectReferenceValue = config;
        so.FindProperty("_palette").objectReferenceValue = palette;
        so.FindProperty("_vehicles").objectReferenceValue = vehicles;
        so.FindProperty("_terrainData").objectReferenceValue = terrain;
        so.ApplyModifiedPropertiesWithoutUndo();

        SetupScope(camera, freeCamera, course);
        CourseEditorTools.Rebuild(course);

        EditorSceneManager.SaveScene(scene);
        return "ok";
    }

    private static T Find<T>(string name) where T : Component
    {
        var existing = Object.FindFirstObjectByType<T>();
        if (existing != null) return existing;
        return new GameObject(name).AddComponent<T>();
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void SetupScope(Camera camera, FreeCameraConfig freeCamera, CourseRoot course)
    {
        var host = GameObject.Find("SceneScope");
        var scope = host.GetComponent<GameplayScope>();
        if (scope == null)
        {
            var old = host.GetComponent<AF.Core.SceneScope>();
            var bootTarget = new SerializedObject(old).FindProperty("_bootTarget").intValue;
            Object.DestroyImmediate(old);
            scope = host.AddComponent<GameplayScope>();
            var fresh = new SerializedObject(scope);
            fresh.FindProperty("_bootTarget").intValue = bootTarget;
            fresh.ApplyModifiedPropertiesWithoutUndo();
        }
        var so = new SerializedObject(scope);
        so.FindProperty("_camera").objectReferenceValue = camera;
        so.FindProperty("_freeCamera").objectReferenceValue = freeCamera;
        so.FindProperty("_course").objectReferenceValue = course;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetupLight(Light light)
    {
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.85f, 0.66f);
        light.intensity = 1.7f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.85f;
        light.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
    }

    private static void SetupCamera(Camera camera)
    {
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 2500f;
        camera.fieldOfView = 65f;
        camera.transform.SetPositionAndRotation(new Vector3(0f, 7f, -12f), Quaternion.Euler(12f, 0f, 0f));
        var data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;
    }

    private static void SetupRenderSettings(Material sky, Light sun)
    {
        RenderSettings.skybox = sky;
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.68f, 0.85f);
        RenderSettings.ambientEquatorColor = new Color(0.80f, 0.66f, 0.55f);
        RenderSettings.ambientGroundColor = new Color(0.42f, 0.30f, 0.23f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0032f;
        RenderSettings.fogColor = new Color(0.93f, 0.78f, 0.62f);
        DynamicGI.UpdateEnvironment();
    }

    private static Material SkyMaterial()
    {
        var path = Folder + "/SkyCanyon.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetFloat("_SunSize", 0.05f);
        material.SetFloat("_SunSizeConvergence", 4f);
        material.SetFloat("_AtmosphereThickness", 0.85f);
        material.SetColor("_SkyTint", new Color(0.42f, 0.58f, 0.85f));
        material.SetColor("_GroundColor", new Color(0.78f, 0.64f, 0.45f));
        material.SetFloat("_Exposure", 1.05f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }

    private static VolumeProfile VolumeProfile()
    {
        var path = Folder + "/GameplayVolume.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        foreach (var old in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (old is VolumeComponent) AssetDatabase.RemoveObjectFromAsset(old);
        }
        profile.components.Clear();

        var tonemapping = AddTo<Tonemapping>(profile);
        tonemapping.mode.Override(TonemappingMode.ACES);

        var colors = AddTo<ColorAdjustments>(profile);
        colors.postExposure.Override(0.15f);
        colors.contrast.Override(14f);
        colors.saturation.Override(20f);

        var bloom = AddTo<Bloom>(profile);
        bloom.intensity.Override(0.3f);
        bloom.threshold.Override(0.95f);

        var vignette = AddTo<Vignette>(profile);
        vignette.intensity.Override(0.2f);
        vignette.smoothness.Override(0.5f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssetIfDirty(profile);
        return profile;
    }

    /// <summary>VolumeProfile.Add makes the component in memory only; it has to be stored in the profile's asset.</summary>
    private static T AddTo<T>(VolumeProfile profile) where T : VolumeComponent
    {
        var component = profile.Add<T>();
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    private static void SetupVolume(VolumeProfile profile)
    {
        var volume = Object.FindFirstObjectByType<Volume>();
        if (volume == null) volume = new GameObject("Global Volume").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;
    }
}
