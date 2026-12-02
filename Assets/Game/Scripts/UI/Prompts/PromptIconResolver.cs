using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace HaulHop.UI
{
    /// <summary>What to draw for one control: its sprite, or, with none, a blank key carrying <see cref="Text"/>.</summary>
    internal readonly struct PromptIcon
    {
        public PromptIcon(Sprite sprite, string text)
        {
            Sprite = sprite;
            Text = text;
        }

        public Sprite Sprite { get; }

        /// <summary>The control's name as the device reports it; shown on the blank key when there is no sprite.</summary>
        public string Text { get; }
    }

    /// <summary>
    /// Finds the picture of the control an action is bound to, for the device family in use. It reads the binding's effective path,
    /// so a rebind is followed, and shows keys as the keyboard layout prints them (the key a QWERTY player calls Q is A on AZERTY).
    /// The same calls serve a rebind screen's "currently bound" display.
    /// </summary>
    internal static class PromptIconResolver
    {
        private const string KEYBOARD_GROUP = "Keyboard&Mouse";
        private const string GAMEPAD_GROUP = "Gamepad";

        /// <summary>
        /// The pictures for the action in the family: the first binding of the family's control scheme, or all parts of a composite.
        /// Empty when the action has no binding there or no such device is connected.
        /// </summary>
        public static void Resolve(InputAction action, PromptFamily family, PromptIcons icons, List<PromptIcon> result)
        {
            result.Clear();
            var bindings = action.bindings;
            for (var i = 0; i < bindings.Count; i++)
            {
                var binding = bindings[i];
                if (binding.isPartOfComposite)
                    continue;

                if (binding.isComposite)
                {
                    for (var part = i + 1; part < bindings.Count && bindings[part].isPartOfComposite; part++)
                        AddIcon(bindings[part], family, icons, result);
                    if (result.Count > 0)
                        return;
                    continue;
                }

                if (AddIcon(binding, family, icons, result))
                    return;
            }
        }

        /// <summary>The picture of a control that exists: the one a rebind screen shows for what is bound now.</summary>
        public static PromptIcon For(InputControl control, PromptFamily family, PromptIcons icons)
        {
            var displayName = (control as KeyControl)?.displayName;
            var key = SpriteKey(displayName, RelativePath(control));
            return icons.TryGet(family, key, out var sprite) ? new PromptIcon(sprite, null) : new PromptIcon(null, Text(control, displayName));
        }

        /// <summary>
        /// The icon-set key of a control. A key that prints one character is that character (a letter on AZERTY, not the QWERTY
        /// key in the same place); any other control, and a key without a character, is its path on the device.
        /// </summary>
        internal static string SpriteKey(string keyDisplayName, string controlPath)
        {
            if (keyDisplayName != null && keyDisplayName.Length == 1 && !char.IsWhiteSpace(keyDisplayName[0]))
                return keyDisplayName.ToLowerInvariant();
            return controlPath;
        }

        private static bool AddIcon(InputBinding binding, PromptFamily family, PromptIcons icons, List<PromptIcon> result)
        {
            if (!BelongsTo(binding, family))
                return false;

            var control = FindControl(binding.effectivePath, family);
            if (control == null)
                return false;

            result.Add(For(control, family, icons));
            return true;
        }

        /// <summary>Whether the binding is one of the family's control scheme; a binding without a scheme is everyone's.</summary>
        private static bool BelongsTo(InputBinding binding, PromptFamily family)
        {
            if (string.IsNullOrEmpty(binding.groups))
                return true;
            var wanted = family == PromptFamily.Keyboard ? KEYBOARD_GROUP : GAMEPAD_GROUP;
            foreach (var group in binding.groups.Split(InputBinding.Separator))
            {
                if (group == wanted)
                    return true;
            }

            return false;
        }

        /// <summary>The connected control the path stands for; keys before the mouse for the keyboard family.</summary>
        private static InputControl FindControl(string path, PromptFamily family)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            InputControl mouse = null;
            using (var matches = InputSystem.FindControls(path))
            {
                foreach (var control in matches)
                {
                    if (family == PromptFamily.Keyboard)
                    {
                        if (control.device is Keyboard)
                            return control;
                        if (control.device is Mouse && mouse == null)
                            mouse = control;
                    }
                    else if (control.device is Gamepad)
                        return control;
                }
            }

            return mouse;
        }

        private static string RelativePath(InputControl control) =>
            control.path.Length > control.device.path.Length ? control.path.Substring(control.device.path.Length + 1) : control.name;

        private static string Text(InputControl control, string keyDisplayName) =>
            string.IsNullOrEmpty(keyDisplayName) ? control.displayName : keyDisplayName;
    }
}
