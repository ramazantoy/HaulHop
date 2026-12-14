using System.Collections.Generic;

namespace HaulHop.Network
{
    /// <summary>The scene's cargo, in the order of its homes on the course.</summary>
    internal sealed class NetCargoRig
    {
        public NetCargoRig(IReadOnlyList<NetCargo> cargo) => Cargo = cargo;

        public IReadOnlyList<NetCargo> Cargo { get; }
    }
}
