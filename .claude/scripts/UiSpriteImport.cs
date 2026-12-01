using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ClaudeUiSprites
{
    private const string Folder = "Assets/Game/UI/Sprites";

    /// <summary>Imports every texture under Assets/Game/UI/Sprites as a single sprite with 9-slice borders.</summary>
    public static string Import()
    {
        AssetDatabase.Refresh();
        // 9-slice borders (left, bottom, right, top) in source pixels: bars stretch in the middle only. The Line_* sprites get none:
        // a sliced background ignores background-size and background-position.
        var borders = new Dictionary<string, Vector4>
        {
            { "Plate_Button_A", new Vector4(60, 0, 60, 0) }, { "Plate_Button_B", new Vector4(60, 0, 60, 0) },
            { "Plate_Button_C", new Vector4(60, 0, 60, 0) },
            { "Paper_Panel", new Vector4(140, 140, 140, 140) },
            { "Paper_Card", new Vector4(140, 140, 140, 140) },
            { "Slider_Track", new Vector4(24, 0, 24, 0) },
        };
        var count = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Folder }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = true;
            importer.spritePixelsPerUnit = 100;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.maxTextureSize = 2048;
            var name = System.IO.Path.GetFileNameWithoutExtension(path);
            importer.spriteBorder = borders.TryGetValue(name, out var border) ? border : Vector4.zero;
            importer.SaveAndReimport();
            count++;
        }
        return count + " sprites imported";
    }
}
