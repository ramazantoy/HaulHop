// The vehicle and crane sounds and effects, dust and sparks. Assets: import settings of the synthesized clips and the dust texture (SynthVehicleFx.py makes them),
// the dust and flame materials, the sound cues, the landing dust prefab and one VehicleFxConfig per vehicle. Prefabs: gives
// the two vehicle prefabs their dust emitters, the buggy its nitro flame, and a VehicleFxView that ties them to the config.
// Both are safe to run again: cues, materials and prefabs are rewritten, a config that already exists keeps its tuned numbers
// (only its references are set again). After VehicleArtSetup.Prefabs (which writes the prefabs from scratch) run Prefabs here.
// Run: python .claude/scripts/SynthVehicleFx.py
//      unity command script run --file .claude/scripts/VehicleFxSetup.cs --entry ClaudeVehicleFxSetup.Assets
//      unity command script run --file .claude/scripts/VehicleFxSetup.cs --entry ClaudeVehicleFxSetup.Prefabs
using System.Collections.Generic;
using System.IO;
using AF.Audio;
using HaulHop.Crane;
using HaulHop.Fx;
using HaulHop.Vehicles;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public static class ClaudeVehicleFxSetup
{
    private const string AudioFolder = "Assets/Game/Audio/Vehicles";
    private const string CueFolder = "Assets/Game/Audio/Cues/Vehicles";
    private const string FxFolder = "Assets/Game/Vehicles/Fx";
    private const string VehicleFolder = "Assets/Game/Vehicles";
    private const string MixerPath = "Assets/Game/Audio/GameMixer.mixer";
    private const string SfxGroup = "SFX";

    private static readonly Color _dust = new Color(0.78f, 0.66f, 0.5f, 0.5f);

    public static string Assets()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Leave Play mode first.");
        AssetDatabase.Refresh();
        foreach (var path in Directory.GetFiles(AudioFolder, "*.wav")) ImportClip(path.Replace('\\', '/'));
        ImportTexture(FxFolder + "/DustPuff.png");
        var puff = AssetDatabase.LoadAssetAtPath<Texture2D>(FxFolder + "/DustPuff.png");
        var dustMaterial = MakeMaterial(FxFolder + "/DustPuff.mat", puff, additive: false);
        var flameMaterial = MakeMaterial(FxFolder + "/FlamePuff.mat", puff, additive: true);
        var burst = BurstPrefab(dustMaterial);

        var group = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath).FindMatchingGroups(SfxGroup)[0];
        if (!AssetDatabase.IsValidFolder(CueFolder)) AssetDatabase.CreateFolder("Assets/Game/Audio/Cues", "Vehicles");
        var truckIdle = Cue("TruckEngineIdle", group, true, 0.55f, 4f, 60f, "truck_idle");
        var truckLoad = Cue("TruckEngineLoad", group, true, 0.6f, 4f, 60f, "truck_load");
        var buggyIdle = Cue("BuggyEngineIdle", group, true, 0.5f, 3f, 55f, "buggy_idle");
        var buggyLoad = Cue("BuggyEngineLoad", group, true, 0.5f, 3f, 55f, "buggy_load");
        var roll = Cue("TyreRoll", group, true, 0.5f, 2f, 35f, "tire_roll");
        var skid = Cue("TyreSkid", group, true, 0.5f, 2f, 40f, "tire_skid");
        var nitro = Cue("Nitro", group, true, 0.6f, 3f, 45f, "nitro_loop");
        var jump = Cue("VehicleJump", group, false, 0.7f, 3f, 40f, "jump");
        var hit = Cue("VehicleHit", group, false, 0.9f, 3f, 50f, "impact_1", "impact_2", "impact_3");

        Config("Truck", truckIdle, truckLoad, roll, skid, null, hit, null, burst, idlePitch: (0.85f, 1.1f), loadPitch: (0.75f, 1.45f), topSpeed: 16f);
        Config("Buggy", buggyIdle, buggyLoad, roll, skid, nitro, hit, jump, burst, idlePitch: (0.9f, 1.25f), loadPitch: (0.8f, 1.8f), topSpeed: 26f);
        CraneAssets(group, flameMaterial);
        return "ok";
    }

    /// <summary>Only the crane's sounds on the truck prefab: for a prefab that already has its dust emitters, so nothing else is rewritten.</summary>
    public static string Crane() => CraneView();

    public static string Prefabs()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Leave Play mode first.");
        var dust = AssetDatabase.LoadAssetAtPath<Material>(FxFolder + "/DustPuff.mat");
        var flame = AssetDatabase.LoadAssetAtPath<Material>(FxFolder + "/FlamePuff.mat");
        return string.Join("\n", Vehicle("Truck", dust, null), Vehicle("Buggy", dust, flame), CraneView());
    }

    // ---- Crane ----

    private static void CraneAssets(AudioMixerGroup group, Material sparkMaterial)
    {
        var hydraulic = Cue("CraneHydraulic", group, true, 0.5f, 3f, 40f, "crane_hydraulic");
        var winch = Cue("CraneWinch", group, true, 0.5f, 2f, 35f, "crane_winch");
        var hum = Cue("MagnetHum", group, true, 0.45f, 2f, 30f, "magnet_hum");
        var on = Cue("MagnetOn", group, false, 0.7f, 2f, 30f, "magnet_on");
        var off = Cue("MagnetOff", group, false, 0.6f, 2f, 30f, "magnet_off");
        var grip = Cue("MagnetGrip", group, false, 0.9f, 3f, 45f, "magnet_grip");
        var release = Cue("MagnetRelease", group, false, 0.8f, 3f, 40f, "magnet_release");
        var sparks = SparkPrefab(sparkMaterial);

        var path = $"{VehicleFolder}/Crane.Fx.asset";
        var config = AssetDatabase.LoadAssetAtPath<CraneFxConfig>(path);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<CraneFxConfig>();
            AssetDatabase.CreateAsset(config, path);
        }
        // Only references: the tuned numbers stay.
        var so = new SerializedObject(config);
        so.FindProperty("_hydraulic").objectReferenceValue = hydraulic;
        so.FindProperty("_winch").objectReferenceValue = winch;
        so.FindProperty("_hum").objectReferenceValue = hum;
        so.FindProperty("_magnetOn").objectReferenceValue = on;
        so.FindProperty("_magnetOff").objectReferenceValue = off;
        so.FindProperty("_grip").objectReferenceValue = grip;
        so.FindProperty("_release").objectReferenceValue = release;
        so.FindProperty("_sparks").objectReferenceValue = sparks;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssetIfDirty(config);
    }

    private static ParticleBurst SparkPrefab(Material material)
    {
        var root = new GameObject("SparkBurst");
        var system = root.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.16f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.45f, 1f), new Color(1f, 0.55f, 0.2f, 1f));
        main.gravityModifier = 1.4f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 32;
        main.stopAction = ParticleSystemStopAction.None;
        var emission = system.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });
        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.2f;
        // Hemisphere's dome faces +Z: turned to look down, the sparks fly out and down from the face.
        shape.rotation = new Vector3(90f, 0f, 0f);
        var color = system.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        Render(system, material);

        var burst = root.AddComponent<ParticleBurst>();
        var so = new SerializedObject(burst);
        so.FindProperty("_system").objectReferenceValue = system;
        so.FindProperty("_seconds").floatValue = 1f;
        so.ApplyModifiedPropertiesWithoutUndo();
        var saved = PrefabUtility.SaveAsPrefabAsset(root, FxFolder + "/SparkBurst.prefab");
        Object.DestroyImmediate(root);
        return saved.GetComponent<ParticleBurst>();
    }

    /// <summary>Gives the truck's TruckCrane its sounds and sparks.</summary>
    private static string CraneView()
    {
        var path = $"{VehicleFolder}/Prefabs/Truck.prefab";
        var config = AssetDatabase.LoadAssetAtPath<CraneFxConfig>($"{VehicleFolder}/Crane.Fx.asset");
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var crane = root.GetComponent<TruckCrane>();
            var so = new SerializedObject(crane);
            so.FindProperty("_fx").objectReferenceValue = config;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        return "Truck: crane sounds set";
    }

    // ---- Assets ----

    private static void ImportClip(string path)
    {
        var importer = (AudioImporter)AssetImporter.GetAtPath(path);
        importer.forceToMono = true;
        importer.loadInBackground = false;
        var settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = AudioCompressionFormat.ADPCM;
        settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
    }

    private static void ImportTexture(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    private static Material MakeMaterial(string path, Texture2D texture, bool additive)
    {
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", Color.white);
        // Transparent, alpha blended (or added for the flame), no depth write: what the material inspector sets for the surface type.
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", additive ? 2f : 0f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_SoftParticlesEnabled", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster", false);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
        return material;
    }

    private static SoundCue Cue(string name, AudioMixerGroup group, bool loop, float volume, float min, float max, params string[] clips)
    {
        var path = $"{CueFolder}/{name}.asset";
        var cue = AssetDatabase.LoadAssetAtPath<SoundCue>(path);
        if (cue == null)
        {
            cue = ScriptableObject.CreateInstance<SoundCue>();
            AssetDatabase.CreateAsset(cue, path);
        }
        var so = new SerializedObject(cue);
        var list = so.FindProperty("_clips");
        list.arraySize = clips.Length;
        for (var i = 0; i < clips.Length; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}/{clips[i]}.wav");
        so.FindProperty("_output").objectReferenceValue = group;
        so.FindProperty("_volume").floatValue = volume;
        so.FindProperty("_loop").boolValue = loop;
        so.FindProperty("_playWhilePaused").boolValue = false;
        so.FindProperty("_minDistance").floatValue = min;
        so.FindProperty("_maxDistance").floatValue = max;
        so.FindProperty("_rolloff").enumValueIndex = (int)AudioRolloffMode.Logarithmic;
        so.FindProperty("_dopplerLevel").floatValue = 0f;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssetIfDirty(cue);
        return cue;
    }

    private static ParticleBurst BurstPrefab(Material material)
    {
        var root = new GameObject("DustBurst");
        var system = root.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.3f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 1.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.8f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(_dust);
        main.gravityModifier = -0.04f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = 48;
        main.stopAction = ParticleSystemStopAction.None;
        var emission = system.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 24) });
        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.9f;
        shape.radiusThickness = 1f;
        shape.rotation = new Vector3(90f, 0f, 0f);
        Fade(system, 1f, 0.5f, 1.8f);
        Render(system, material);

        var burst = root.AddComponent<ParticleBurst>();
        var so = new SerializedObject(burst);
        so.FindProperty("_system").objectReferenceValue = system;
        so.ApplyModifiedPropertiesWithoutUndo();
        var saved = PrefabUtility.SaveAsPrefabAsset(root, FxFolder + "/DustBurst.prefab");
        Object.DestroyImmediate(root);
        return saved.GetComponent<ParticleBurst>();
    }

    private static void Config(string name, SoundCue idle, SoundCue load, SoundCue roll, SoundCue skid, SoundCue nitro, SoundCue hit, SoundCue jump,
        ParticleBurst burst, (float Low, float High) idlePitch, (float Low, float High) loadPitch, float topSpeed)
    {
        var path = $"{VehicleFolder}/{name}.Fx.asset";
        var config = AssetDatabase.LoadAssetAtPath<VehicleFxConfig>(path);
        var created = config == null;
        if (created)
        {
            config = ScriptableObject.CreateInstance<VehicleFxConfig>();
            AssetDatabase.CreateAsset(config, path);
        }
        var so = new SerializedObject(config);
        so.FindProperty("_engineIdle").objectReferenceValue = idle;
        so.FindProperty("_engineLoad").objectReferenceValue = load;
        so.FindProperty("_roll").objectReferenceValue = roll;
        so.FindProperty("_skid").objectReferenceValue = skid;
        so.FindProperty("_nitro").objectReferenceValue = nitro;
        so.FindProperty("_hit").objectReferenceValue = hit;
        so.FindProperty("_jump").objectReferenceValue = jump;
        so.FindProperty("_landingDust").objectReferenceValue = burst;
        if (created)
        {
            // First numbers per vehicle; after that they are tuned in the asset.
            so.FindProperty("_idlePitch").animationCurveValue = AnimationCurve.Linear(0f, idlePitch.Low, 1f, idlePitch.High);
            so.FindProperty("_loadPitch").animationCurveValue = AnimationCurve.Linear(0f, loadPitch.Low, 1f, loadPitch.High);
            so.FindProperty("_rollVolume").animationCurveValue =
                new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0.25f), new Keyframe(topSpeed, 1f));
            so.FindProperty("_rollPitch").animationCurveValue = AnimationCurve.Linear(0f, 0.8f, topSpeed, 1.4f);
            so.FindProperty("_dustFullSpeed").floatValue = topSpeed * 0.85f;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssetIfDirty(config);
    }

    // ---- Prefabs ----

    private static string Vehicle(string name, Material dust, Material flameMaterial)
    {
        var path = $"{VehicleFolder}/Prefabs/{name}.prefab";
        var config = AssetDatabase.LoadAssetAtPath<VehicleFxConfig>($"{VehicleFolder}/{name}.Fx.asset");
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var old = root.transform.Find("Fx");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var old2 = root.GetComponent<VehicleFxView>();
            if (old2 != null) Object.DestroyImmediate(old2);

            var body = root.GetComponent<VehicleBody>();
            var vehicle = body.Config;
            var fx = new GameObject("Fx").transform;
            fx.SetParent(root.transform, false);
            var systems = new List<ParticleSystem>();
            for (var i = 0; i < vehicle.Wheels.Length; i++)
            {
                var spot = vehicle.Wheels[i].Position;
                var contact = new Vector3(spot.x, spot.y - vehicle.Travel * 0.5f - vehicle.WheelRadius, spot.z);
                systems.Add(WheelDust("Dust " + i, fx, contact, vehicle.WheelRadius, dust));
            }
            ParticleSystem flame = null;
            if (flameMaterial != null) flame = Flame(fx, root, flameMaterial);

            var view = root.AddComponent<VehicleFxView>();
            var so = new SerializedObject(view);
            so.FindProperty("_body").objectReferenceValue = body;
            so.FindProperty("_config").objectReferenceValue = config;
            var list = so.FindProperty("_wheelDust");
            list.arraySize = systems.Count;
            for (var i = 0; i < systems.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = systems[i];
            so.FindProperty("_flame").objectReferenceValue = flame;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        return $"{name}: dust emitters and view added";
    }

    private static ParticleSystem WheelDust(string name, Transform parent, Vector3 position, float wheelRadius, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        // Up and back: the cone's axis is its +Z; this turns it to +Y and a little towards the tail.
        go.transform.localRotation = Quaternion.Euler(-110f, 0f, 0f);
        var system = go.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = true;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(wheelRadius * 0.9f, wheelRadius * 1.9f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(_dust);
        main.gravityModifier = -0.03f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 64;
        var emission = system.emission;
        emission.rateOverTime = 0f;
        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 28f;
        shape.radius = wheelRadius * 0.4f;
        Fade(system, 1f, 0.5f, 1.6f);
        Render(system, material);
        return system;
    }

    private static ParticleSystem Flame(Transform parent, GameObject root, Material material)
    {
        var bounds = new Bounds(root.transform.position, Vector3.zero);
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true)) bounds.Encapsulate(renderer.bounds);
        var go = new GameObject("Nitro Flame");
        go.transform.SetParent(parent, false);
        // At the tail, burning backwards.
        go.transform.localPosition = new Vector3(0f, bounds.center.y, bounds.min.z + 0.1f);
        go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        var system = go.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = false;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.6f, 0.2f, 1f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 60;
        var emission = system.emission;
        emission.rateOverTime = 70f;
        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 6f;
        shape.radius = 0.05f;
        var color = system.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.85f, 0.4f), 0f), new GradientColorKey(new Color(0.9f, 0.3f, 0.1f), 0.5f), new GradientColorKey(new Color(0.2f, 0.3f, 1f), 1f) },
            new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        var size = system.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
        Render(system, material);
        return system;
    }

    /// <summary>Fades the particles out over their life and grows them from <paramref name="from"/> to <paramref name="to"/> times their size.</summary>
    private static void Fade(ParticleSystem system, float startAlpha, float from, float to)
    {
        var color = system.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(startAlpha * 0.6f, 0.4f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        var size = system.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, from, 1f, to));
    }

    private static void Render(ParticleSystem system, Material material)
    {
        var renderer = system.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }
}
