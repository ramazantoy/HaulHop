using System.Threading.Tasks;
using AF.Core;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Samples a <see cref="CanyonHeightField"/> into the root's terrain data and puts a Terrain under the root.</summary>
    internal static class CourseTerrainBuilder
    {
        private const string TERRAIN = "Terrain";
        private const int LayerCount = 5;

        internal static CanyonHeightField Build(CourseRoot root, CourseLayout layout)
        {
            var palette = root.Palette;
            if (palette.Terrain == null)
            {
                Log.Error("The course palette needs a terrain material.", palette);
                return null;
            }
            if (palette.TerrainLayers == null || palette.TerrainLayers.Length != LayerCount || System.Array.IndexOf(palette.TerrainLayers, null) >= 0)
            {
                Log.Error("The course palette needs five terrain layers: sand, light rock, mid rock, dark rock and road.", palette);
                return null;
            }

            var field = new CanyonHeightField(layout);
            var data = root.TerrainData;
            var area = field.Area;
            var low = field.MinHeight;
            var span = Mathf.Max(1f, field.MaxHeight - low);

            FillHeights(data, field, area, low, span, root.Config.HeightmapResolution);
            FillLayers(data, field, area, palette.TerrainLayers, root.Config.AlphamapResolution);

            var go = Terrain.CreateTerrainGameObject(data);
            go.name = TERRAIN;
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(area.xMin, low, area.yMin);
            var terrain = go.GetComponent<Terrain>();
            terrain.heightmapPixelError = root.Config.PixelError;
            terrain.drawInstanced = false;
            terrain.materialTemplate = TerrainMaterial(palette.Terrain, data, area);
            terrain.allowAutoConnect = false;
            return field;
        }

        /// <summary>This terrain's own copy of the material (saved in the scene), pointing at its control maps.</summary>
        private static Material TerrainMaterial(Material template, TerrainData data, Rect area)
        {
            var material = new Material(template) { name = TERRAIN };
            var maps = data.alphamapTextures;
            material.SetTexture("_Control0", maps[0]);
            material.SetTexture("_Control1", maps[1]);
            material.SetVector("_AreaOrigin", new Vector4(area.xMin, area.yMin, area.width, area.height));
            return material;
        }

        private static void FillHeights(TerrainData data, CanyonHeightField field, Rect area, float low, float span, int resolution)
        {
            data.heightmapResolution = resolution;
            data.size = new Vector3(area.width, span, area.height);
            var heights = new float[resolution, resolution];
            var stepX = area.width / (resolution - 1);
            var stepZ = area.height / (resolution - 1);
            Parallel.For(0, resolution, row =>
            {
                var z = area.yMin + row * stepZ;
                for (var column = 0; column < resolution; column++)
                {
                    heights[row, column] = Mathf.Clamp01((field.Height(area.xMin + column * stepX, z) - low) / span);
                }
            });
            data.SetHeights(0, 0, heights);
        }

        private static void FillLayers(TerrainData data, CanyonHeightField field, Rect area, TerrainLayer[] layers, int resolution)
        {
            data.alphamapResolution = resolution;
            data.terrainLayers = layers;
            var maps = new float[resolution, resolution, LayerCount];
            var stepX = area.width / resolution;
            var stepZ = area.height / resolution;
            Parallel.For(0, resolution, row =>
            {
                var z = area.yMin + (row + 0.5f) * stepZ;
                for (var column = 0; column < resolution; column++)
                {
                    var sample = field.Sample(area.xMin + (column + 0.5f) * stepX, z);
                    maps[row, column, 0] = sample.Sand;
                    maps[row, column, 1] = sample.RockLight;
                    maps[row, column, 2] = sample.RockMid;
                    maps[row, column, 3] = sample.RockDark;
                    maps[row, column, 4] = sample.Road;
                }
            });
            data.SetAlphamaps(0, 0, maps);
        }
    }
}
