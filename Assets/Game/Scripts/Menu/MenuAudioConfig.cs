using AF.Audio;
using AF.Core;
using UnityEngine;

namespace HaulHop.Menu
{
    /// <summary>The menu's music and interface sounds.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Menu Audio", fileName = "MenuAudio")]
    public sealed class MenuAudioConfig : ScriptableObject
    {
        [Header("Music")]
        [SerializeField, Required] private AudioClip _music;

        [SerializeField, Min(0f)] private float _musicFadeIn = 1f;

        [SerializeField, Min(0f), Tooltip("Runs under the loading screen when the menu is left.")]
        private float _musicFadeOut = 1.5f;

        [Header("Interface sounds")]
        [SerializeField, Required] private SoundCue _focus;

        [SerializeField, Required] private SoundCue _confirm;

        [SerializeField, Required] private SoundCue _back;

        [SerializeField, Min(0f), Tooltip("No focus sound this long after the menu opens, a press or a click: that focus is set by code.")]
        private float _focusSilenceSeconds = 0.25f;

        public AudioClip Music => _music;
        public float MusicFadeIn => _musicFadeIn;
        public float MusicFadeOut => _musicFadeOut;
        public SoundCue Focus => _focus;
        public SoundCue Confirm => _confirm;
        public SoundCue Back => _back;
        public float FocusSilenceSeconds => _focusSilenceSeconds;
    }
}
