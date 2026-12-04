using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The decoration the course is dressed with: shapes, material and placing rule per kind.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Decor Set", fileName = "DecorSet")]
    public sealed class DecorSet : ScriptableObject
    {
        [Serializable]
        public sealed class Group
        {
            public string Name;
            public Mesh[] Meshes;
            public Material Material;
            public bool CastShadows = true;
            public DecorRule Rule;
        }

        [SerializeField]
        private Group[] _groups = Array.Empty<Group>();

        public IReadOnlyList<Group> Groups => _groups;
    }
}
