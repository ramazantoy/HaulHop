using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Builds Assets/Game/UI/Prompts from Kenney's Input Prompts (CC0, https://kenney.nl/assets/input-prompts):
//   unity command script run --file .claude/scripts/PromptIconImport.cs --entry ClaudePromptIcons.Import --args '["<folder the zip was extracted to>"]'
// Copies the filled "Default" 64px PNGs it needs, sets them up as sprites and writes PromptIcons.asset (family + control -> sprite).
// Control names are the Input System's: a gamepad control by its path on the device, a key by the character it prints or its
// control name (PromptIconResolver.SpriteKey). Run again to refresh; the asset is rebuilt from the table below.
public static class ClaudePromptIcons
{
    private const string OUT = "Assets/Game/UI/Prompts";
    private const string ICONS_ASSET = OUT + "/PromptIcons.asset";

    // PromptFamily values, as serialized.
    private const int KEYBOARD = 0, XBOX = 1, PS4 = 2, PS5 = 3;

    private sealed class Pick
    {
        public int Family;
        public string Control;
        public string Folder;   // output folder name under OUT
        public string Source;   // path under the extracted pack, without ".png"
    }

    public static string Import(string packRoot)
    {
        var picks = Table();
        var copied = new Dictionary<string, string>();   // source -> asset path
        foreach (var pick in picks)
        {
            if (copied.ContainsKey(pick.Source))
                continue;
            var from = Path.Combine(packRoot, pick.Source + ".png");
            if (!File.Exists(from))
                throw new FileNotFoundException("Not in the pack", from);
            var to = $"{OUT}/{pick.Folder}/{Path.GetFileName(from)}";
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            File.Copy(from, to, true);
            copied[pick.Source] = to;
        }

        var blankSource = "Keyboard & Mouse/Default/keyboard";
        var blankTo = $"{OUT}/Keyboard/keyboard.png";
        Directory.CreateDirectory(Path.GetDirectoryName(blankTo));
        File.Copy(Path.Combine(packRoot, blankSource + ".png"), blankTo, true);
        File.Copy(Path.Combine(packRoot, "License.txt"), $"{OUT}/Kenney-License.txt", true);

        AssetDatabase.Refresh();
        var all = copied.Values.Concat(new[] { blankTo }).Distinct().ToList();
        foreach (var path in all)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = 64;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 128;
            importer.SaveAndReimport();
        }

        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ICONS_ASSET);
        if (asset == null)
        {
            var type = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("HaulHop.UI.PromptIcons")).First(t => t != null);
            asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, ICONS_ASSET);
        }

        var serialized = new SerializedObject(asset);
        serialized.FindProperty("_blankKey").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(blankTo);
        var entries = serialized.FindProperty("_entries");
        entries.arraySize = picks.Count;
        for (var i = 0; i < picks.Count; i++)
        {
            var entry = entries.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("family").enumValueIndex = picks[i].Family;
            entry.FindPropertyRelative("control").stringValue = picks[i].Control;
            entry.FindPropertyRelative("sprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(copied[picks[i].Source]);
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssetIfDirty(asset);
        return $"{picks.Count} entries, {all.Count} sprites";
    }

    private static List<Pick> Table()
    {
        var picks = new List<Pick>();

        // Gamepads. dpad and the sticks come as "<name>" and "<name>/<direction>".
        Pad(picks, XBOX, "Xbox", "Xbox Series/Default/xbox_", new Dictionary<string, string>
        {
            ["buttonSouth"] = "button_a", ["buttonEast"] = "button_b", ["buttonWest"] = "button_x", ["buttonNorth"] = "button_y",
            ["leftShoulder"] = "lb", ["rightShoulder"] = "rb", ["leftTrigger"] = "lt", ["rightTrigger"] = "rt",
            ["leftStickPress"] = "ls", ["rightStickPress"] = "rs", ["start"] = "button_menu", ["select"] = "button_view",
        }, "dpad", "stick_l", "stick_r");

        var ps = new Dictionary<string, string>
        {
            ["buttonSouth"] = "button_cross", ["buttonEast"] = "button_circle", ["buttonWest"] = "button_square",
            ["buttonNorth"] = "button_triangle", ["leftShoulder"] = "trigger_l1", ["rightShoulder"] = "trigger_r1",
            ["leftTrigger"] = "trigger_l2", ["rightTrigger"] = "trigger_r2", ["leftStickPress"] = "button_l3",
            ["rightStickPress"] = "button_r3",
        };
        var ps4 = new Dictionary<string, string>(ps) { ["start"] = "4_button_options", ["select"] = "4_button_share", ["touchpadButton"] = "4_touchpad_press" };
        var ps5 = new Dictionary<string, string>(ps) { ["start"] = "5_button_options", ["select"] = "5_button_create", ["touchpadButton"] = "5_touchpad_press" };
        Pad(picks, PS4, "PlayStation", "PlayStation Series/Default/playstation", ps4.ToDictionary(p => p.Key, p => (char.IsDigit(p.Value[0]) ? "" : "_") + p.Value), "_dpad", "_stick_l", "_stick_r");
        Pad(picks, PS5, "PlayStation", "PlayStation Series/Default/playstation", ps5.ToDictionary(p => p.Key, p => (char.IsDigit(p.Value[0]) ? "" : "_") + p.Value), "_dpad", "_stick_l", "_stick_r");

        // Keyboard: the character a key prints.
        const string KB = "Keyboard & Mouse/Default/keyboard_";
        for (var c = 'a'; c <= 'z'; c++)
            Key(picks, c.ToString(), KB + c);
        for (var d = '0'; d <= '9'; d++)
            Key(picks, d.ToString(), KB + d);
        for (var f = 1; f <= 12; f++)
            Key(picks, "f" + f, KB + "f" + f);

        var characters = new Dictionary<string, string>
        {
            ["-"] = "minus", ["+"] = "plus", ["="] = "equals", ["["] = "bracket_open", ["]"] = "bracket_close", [";"] = "semicolon",
            [":"] = "colon", ["'"] = "apostrophe", ["\""] = "quote", [","] = "comma", ["."] = "period", ["/"] = "slash_forward",
            ["\\"] = "slash_back", ["`"] = "tilde", ["~"] = "tilde", ["!"] = "exclamation", ["?"] = "question", ["*"] = "asterisk",
            ["_"] = "underscore", ["<"] = "bracket_less", [">"] = "bracket_greater", ["^"] = "caret",
        };
        foreach (var pair in characters)
            Key(picks, pair.Key, KB + pair.Value);

        // Keys that print nothing, and the same punctuation keys by control name for layouts that report none.
        var named = new Dictionary<string, string>
        {
            ["escape"] = "escape", ["enter"] = "enter", ["numpadEnter"] = "numpad_enter", ["space"] = "space", ["tab"] = "tab",
            ["backspace"] = "backspace", ["delete"] = "delete", ["insert"] = "insert", ["home"] = "home", ["end"] = "end",
            ["pageUp"] = "page_up", ["pageDown"] = "page_down", ["upArrow"] = "arrow_up", ["downArrow"] = "arrow_down",
            ["leftArrow"] = "arrow_left", ["rightArrow"] = "arrow_right", ["leftShift"] = "shift", ["rightShift"] = "shift",
            ["leftCtrl"] = "ctrl", ["rightCtrl"] = "ctrl", ["leftAlt"] = "alt", ["rightAlt"] = "alt", ["leftMeta"] = "win",
            ["rightMeta"] = "win", ["capsLock"] = "capslock", ["numLock"] = "numlock", ["scrollLock"] = "scroll_lock",
            ["printScreen"] = "printscreen", ["pause"] = "pause", ["numpadPlus"] = "numpad_plus", ["minus"] = "minus",
            ["equals"] = "equals", ["leftBracket"] = "bracket_open", ["rightBracket"] = "bracket_close", ["semicolon"] = "semicolon",
            ["quote"] = "apostrophe", ["comma"] = "comma", ["period"] = "period", ["slash"] = "slash_forward",
            ["backslash"] = "slash_back", ["backquote"] = "tilde",
        };
        foreach (var pair in named)
            Key(picks, pair.Key, KB + pair.Value);

        // The mouse sits in the keyboard family.
        var mouse = new Dictionary<string, string>
        {
            ["leftButton"] = "left", ["rightButton"] = "right", ["middleButton"] = "scroll", ["forwardButton"] = "side_forward",
            ["backButton"] = "side_back", ["scroll"] = "scroll_vertical", ["scroll/up"] = "scroll_up", ["scroll/down"] = "scroll_down",
            ["position"] = "move", ["delta"] = "move",
        };
        foreach (var pair in mouse)
            picks.Add(new Pick { Family = KEYBOARD, Control = pair.Key, Folder = "Mouse", Source = "Keyboard & Mouse/Default/mouse_" + pair.Value });

        return picks;
    }

    private static void Key(List<Pick> picks, string control, string source) =>
        picks.Add(new Pick { Family = KEYBOARD, Control = control, Folder = "Keyboard", Source = source });

    private static void Pad(List<Pick> picks, int family, string folder, string prefix, Dictionary<string, string> buttons, string dpad,
        string leftStick, string rightStick)
    {
        foreach (var pair in buttons)
            picks.Add(new Pick { Family = family, Control = pair.Key, Folder = folder, Source = prefix + pair.Value });

        Directions(picks, family, folder, prefix + dpad, "dpad");
        Directions(picks, family, folder, prefix + leftStick, "leftStick");
        Directions(picks, family, folder, prefix + rightStick, "rightStick");
    }

    private static void Directions(List<Pick> picks, int family, string folder, string source, string control)
    {
        picks.Add(new Pick { Family = family, Control = control, Folder = folder, Source = source });
        foreach (var direction in new[] { "up", "down", "left", "right" })
            picks.Add(new Pick { Family = family, Control = control + "/" + direction, Folder = folder, Source = source + "_" + direction });
    }
}
