using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Base of every station's settings. Measurements are relative to the station (x right, z forward from its entry, y up from the
    /// floor at the entry), so a wider chasm moves everything after it and nothing else.
    /// </summary>
    [Serializable]
    public abstract class StationSettings
    {
        [SerializeField, Tooltip("Localization key suffix of the station's name.")]
        private string _nameKey = "station";

        [SerializeField, Min(10f), Tooltip("Length of the station along the road (m).")]
        private float _length = 50f;

        [SerializeField, Tooltip("The road that leads into this station. Ignored for the first station.")]
        private ConnectorSettings _connector = new ConnectorSettings();

        public abstract StationKind Kind { get; }
        public string NameKey => _nameKey;
        public float Length => _length;
        public ConnectorSettings Connector => _connector;

        internal void Configure(string nameKey, float length, ConnectorSettings connector)
        {
            _nameKey = nameKey;
            _length = length;
            _connector = connector;
        }
    }
}
