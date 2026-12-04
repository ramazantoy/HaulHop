using AF.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace HaulHop.Course
{
    /// <summary>Puts the decoration of a <see cref="DecorSet"/> under the root: meshes only, the course's bounds keep vehicles out.</summary>
    internal static class CourseDecorBuilder
    {
        private const string DECOR = "Decor";

        internal static void Build(CourseRoot root, CourseLayout layout, CanyonHeightField field)
        {
            var set = root.Decor;
            var rules = new DecorRule[set.Groups.Count];
            for (var i = 0; i < rules.Length; i++) rules[i] = set.Groups[i].Rule;

            var parent = new GameObject(DECOR).transform;
            parent.SetParent(root.transform, false);
            var groups = new Transform[rules.Length];
            for (var i = 0; i < groups.Length; i++)
            {
                groups[i] = new GameObject(set.Groups[i].Name).transform;
                groups[i].SetParent(parent, false);
            }

            foreach (var placement in CourseScatter.Compute(layout, field, rules, layout.Seed))
            {
                var group = set.Groups[placement.Rule];
                if (group.Meshes == null || group.Meshes.Length == 0 || group.Material == null)
                {
                    Log.Error($"Decor group {group.Name} needs meshes and a material.", set);
                    return;
                }
                var go = new GameObject(group.Name);
                go.transform.SetParent(groups[placement.Rule], false);
                go.transform.SetPositionAndRotation(placement.Position, placement.Rotation);
                go.transform.localScale = Vector3.one * placement.Size;
                go.AddComponent<MeshFilter>().sharedMesh = group.Meshes[placement.Variant % group.Meshes.Length];
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = group.Material;
                renderer.shadowCastingMode = group.CastShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if (group.CullBelow <= 0f) continue;
                var lods = go.AddComponent<LODGroup>();
                lods.SetLODs(new[] { new LOD(group.CullBelow, new Renderer[] { renderer }) });
                lods.RecalculateBounds();
            }
        }
    }
}
