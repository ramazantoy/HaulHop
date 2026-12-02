using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The stretch of road that leads into a station: how long, how far it turns and how much it climbs.</summary>
    [Serializable]
    public sealed class ConnectorSettings
    {
        [SerializeField, Min(0f), Tooltip("Length of the road between the previous station and this one (m).")]
        private float _length = 50f;

        [SerializeField, Tooltip("How far the heading turns along the connector (degrees; positive = right).")]
        private float _turnDegrees;

        [SerializeField, Tooltip("Height gained along the connector (m; negative = descends).")]
        private float _climb;

        public float Length => _length;
        public float TurnDegrees => _turnDegrees;
        public float Climb => _climb;

        public ConnectorSettings() { }

        public ConnectorSettings(float length, float turnDegrees, float climb)
        {
            _length = length;
            _turnDegrees = turnDegrees;
            _climb = climb;
        }
    }
}
