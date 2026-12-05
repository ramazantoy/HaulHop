using HaulHop.Course;
using UnityEditor;
using UnityEngine;

namespace HaulHop.Editor
{
    /// <summary>The Course object's inspector: whether it is up to date, what the rules object to, and the Rebuild button.</summary>
    [CustomEditor(typeof(CourseRoot))]
    public sealed class CourseRootEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var root = (CourseRoot)target;
            EditorGUILayout.Space();
            if (root.Config == null || root.Palette == null || root.Vehicles == null || root.TerrainData == null)
            {
                EditorGUILayout.HelpBox("Assign the config, palette, vehicle sizes and terrain data first.", MessageType.Warning);
                return;
            }

            if (!root.IsBuilt) EditorGUILayout.HelpBox("Not built yet.", MessageType.Warning);
            else if (root.IsStale) EditorGUILayout.HelpBox("The config has changed since the course was built.", MessageType.Warning);
            else EditorGUILayout.HelpBox("Up to date.", MessageType.Info);

            foreach (var issue in CourseRules.Validate(root.Config.Spec, root.Vehicles.Truck, root.Vehicles.Buggy, root.Vehicles.Limits))
            {
                EditorGUILayout.HelpBox(issue.ToString(), MessageType.Warning);
            }

            if (GUILayout.Button("Rebuild")) CourseEditorTools.Rebuild(root);
        }
    }
}
