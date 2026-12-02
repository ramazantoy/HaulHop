using UnityEngine;

namespace HaulHop.Menu
{
    /// <summary>Numbers of the settings screen.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Settings Screen", fileName = "SettingsConfig")]
    public sealed class SettingsConfig : ScriptableObject
    {
        [SerializeField, Range(0.001f, 0.1f), Tooltip("How far a volume slider moves per Left or Right press (0-1 range). The Unity default is 0.01.")]
        private float _volumeStep = 0.012f;

        public float VolumeStep => _volumeStep;
    }
}
