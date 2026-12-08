// Draws Assets/Game/UI/Sprites/Dim_Wash.png: the ink wash behind pop-up cards. White with an alpha channel (tinted in USS): a loose
// brush-streaked wash, darker toward the corners, with grain. Run: unity command script run --file .claude/scripts/DimWashGen.cs --entry ClaudeDimWash.Run
// then ClaudeUiSprites.Import.
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ClaudeDimWash
{
    private const int W = 1280;
    private const int H = 720;

    public static string Run()
    {
        var pixels = new Color32[W * H];
        for (var y = 0; y < H; y++)
        {
            for (var x = 0; x < W; x++)
            {
                var nx = (x / (float)W - 0.5f) * 2f;
                var ny = (y / (float)H - 0.5f) * 2f;
                var d = Mathf.Sqrt(nx * nx * 0.8f + ny * ny);
                var vignette = Mathf.SmoothStep(0.62f, 0.93f, Mathf.Clamp01(Mathf.InverseLerp(0.15f, 1.15f, d)));
                // Long, slightly tilted brush strokes: noise stretched along x, bent by a slower one.
                var bend = Fbm(x * 0.0021f, y * 0.004f, 11) * 38f;
                var strokes = Fbm((x + bend) * 0.0016f, (y + bend * 0.3f) * 0.021f, 23);
                var fine = Fbm(x * 0.07f, y * 0.07f, 37);
                var grain = Hash(x, y, 5) - 0.5f;
                var a = vignette + (strokes - 0.5f) * 0.20f + (fine - 0.5f) * 0.05f + grain * 0.035f;
                pixels[y * W + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
            }
        }

        var texture = new Texture2D(W, H, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        File.WriteAllBytes("Assets/Game/UI/Sprites/Dim_Wash.png", texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.Refresh();
        return "wrote Dim_Wash.png";
    }

    private static float Fbm(float x, float y, int seed)
    {
        var sum = 0f;
        var amp = 0.5f;
        var norm = 0f;
        for (var o = 0; o < 4; o++)
        {
            sum += amp * Noise(x, y, seed + o);
            norm += amp;
            x *= 2f;
            y *= 2f;
            amp *= 0.5f;
        }

        return sum / norm;
    }

    private static float Noise(float x, float y, int seed)
    {
        var xi = Mathf.FloorToInt(x);
        var yi = Mathf.FloorToInt(y);
        var tx = Mathf.SmoothStep(0f, 1f, x - xi);
        var ty = Mathf.SmoothStep(0f, 1f, y - yi);
        var a = Hash(xi, yi, seed);
        var b = Hash(xi + 1, yi, seed);
        var c = Hash(xi, yi + 1, seed);
        var d = Hash(xi + 1, yi + 1, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    private static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            var h = (uint)(x * 374761393 + y * 668265263 + seed * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }
}
