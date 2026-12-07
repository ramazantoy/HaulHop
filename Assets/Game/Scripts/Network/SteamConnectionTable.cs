using System.Collections.Generic;

namespace HaulHop.Network
{
    /// <summary>
    /// Maps the store's connection handles (unsigned, any value) to the small positive ids Mirror numbers its connections with.
    /// Id 0 is Mirror's local connection and is never handed out; an id is not reused within a session, so a late message from
    /// a closed connection cannot reach a newer one.
    /// </summary>
    public sealed class SteamConnectionTable
    {
        private readonly Dictionary<uint, int> _idByHandle = new Dictionary<uint, int>();
        private readonly Dictionary<int, uint> _handleById = new Dictionary<int, uint>();
        private int _lastId;

        public int Count => _idByHandle.Count;

        /// <summary>The id of the handle, assigning a new one the first time the handle is seen.</summary>
        public int Add(uint handle)
        {
            if (_idByHandle.TryGetValue(handle, out var existing))
                return existing;
            var id = ++_lastId;
            _idByHandle[handle] = id;
            _handleById[id] = handle;
            return id;
        }

        public bool TryGetId(uint handle, out int id) => _idByHandle.TryGetValue(handle, out id);

        public bool TryGetHandle(int id, out uint handle) => _handleById.TryGetValue(id, out handle);

        /// <summary>Forgets the handle; false if it was unknown.</summary>
        public bool Remove(uint handle)
        {
            if (!_idByHandle.TryGetValue(handle, out var id))
                return false;
            _idByHandle.Remove(handle);
            _handleById.Remove(id);
            return true;
        }

        public void Clear()
        {
            _idByHandle.Clear();
            _handleById.Clear();
        }
    }
}
