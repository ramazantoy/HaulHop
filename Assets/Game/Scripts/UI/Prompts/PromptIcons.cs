using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.UI
{
    /// <summary>
    /// The button pictures (Kenney's Input Prompts, CC0): for each family, a control's name to its sprite. A gamepad control is
    /// its name on the device ("buttonSouth", "leftStick/up"); a key is the character it prints ("a", "-") or, for keys that print
    /// nothing, its control name ("escape", "leftShift"). Filled in by .claude/scripts/PromptIconImport.cs.
    /// </summary>
    [CreateAssetMenu(menuName = "HaulHop/Prompt Icons", fileName = "PromptIcons")]
    public sealed class PromptIcons : ScriptableObject
    {
        [SerializeField, Tooltip("The blank key shown with the key's name when a control has no picture of its own.")]
        private Sprite _blankKey;

        [SerializeField, Min(0f), Tooltip("Seconds a different device must keep being the one in use before the hints switch to it.")]
        private float _deviceHoldSeconds = 0.4f;

        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        private Dictionary<(PromptFamily, string), Sprite> _lookup;

        public float DeviceHoldSeconds => _deviceHoldSeconds;

        /// <summary>The empty key cap that carries the text of a control without a picture.</summary>
        public Sprite BlankKey => _blankKey;

        /// <summary>Every control that has a picture, for the coverage test.</summary>
        internal IEnumerable<(PromptFamily Family, string Control)> Controls
        {
            get
            {
                foreach (var entry in _entries)
                    yield return (entry.family, entry.control);
            }
        }

        internal bool TryGet(PromptFamily family, string control, out Sprite sprite)
        {
            if (_lookup == null)
            {
                _lookup = new Dictionary<(PromptFamily, string), Sprite>();
                foreach (var entry in _entries)
                    _lookup[(entry.family, entry.control)] = entry.sprite;
            }

            return _lookup.TryGetValue((family, control), out sprite) && sprite != null;
        }

        /// <summary>For tests: a set built in memory.</summary>
        internal static PromptIcons Create(Sprite blankKey, params (PromptFamily Family, string Control, Sprite Sprite)[] entries)
        {
            var icons = CreateInstance<PromptIcons>();
            icons._blankKey = blankKey;
            icons._entries = new Entry[entries.Length];
            for (var i = 0; i < entries.Length; i++)
                icons._entries[i] = new Entry { family = entries[i].Family, control = entries[i].Control, sprite = entries[i].Sprite };
            return icons;
        }

        [Serializable]
        internal struct Entry
        {
            public PromptFamily family;
            public string control;
            public Sprite sprite;
        }
    }
}
