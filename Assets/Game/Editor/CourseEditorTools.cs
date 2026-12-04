using HaulHop.Course;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HaulHop.Editor
{
    /// <summary>Rebuilds a course in the Editor: the build itself, then what only the Editor can do (static flags, saving).</summary>
    public static class CourseEditorTools
    {
        private const string MARKERS = "Markers";

        // No ContributeGI: the course is lit in real time, and baking the sky must not lightmap it. No BatchingStatic: the
        // floor shader places the road's track in the slab's own space, which batching would bake away (the SRP Batcher batches).
        private const StaticEditorFlags StaticFlags = StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
                                                      StaticEditorFlags.ReflectionProbeStatic;

        public static CourseLayout Rebuild(CourseRoot root)
        {
            var layout = CourseBuilder.Rebuild(root);
            foreach (Transform child in root.transform)
            {
                if (child.name == MARKERS) continue;
                foreach (var transform in child.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(transform.gameObject, StaticFlags);
            }

            EditorUtility.SetDirty(root);
            EditorUtility.SetDirty(root.TerrainData);
            if (Application.isPlaying) return layout;

            AssetDatabase.SaveAssetIfDirty(root.TerrainData);
            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            return layout;
        }
    }
}
