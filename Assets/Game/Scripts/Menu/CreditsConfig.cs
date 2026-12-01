using UnityEngine;

namespace HaulHop.Menu
{
    /// <summary>How the credits roll.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Credits", fileName = "CreditsConfig")]
    public sealed class CreditsConfig : ScriptableObject
    {
        [SerializeField, Min(1f), Tooltip("Pixels per second the text moves up (1080p reference).")]
        private float _scrollSpeed = 70f;

        public float ScrollSpeed => _scrollSpeed;
    }
}
