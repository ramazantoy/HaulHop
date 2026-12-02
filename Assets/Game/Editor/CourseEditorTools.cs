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

        private const StaticEditorFlags StaticFlags = StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
                                                      StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic |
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
