namespace HaulHop.Course
{
    /// <summary>What a piece of course geometry is. Everything but Water has a collider; Bound has no mesh.</summary>
    public enum PieceKind
    {
        /// <summary>A floor slab a vehicle drives on.</summary>
        Ground,

        /// <summary>A solid block: platforms, cliff faces, the filling under a floor.</summary>
        Block,

        /// <summary>A wall across the road: the mine wall, the gate wall, the finish wall.</summary>
        Wall,

        /// <summary>A tilted slab: bumps and ramps.</summary>
        Slope,

        /// <summary>An invisible wall along the road edge that keeps vehicles inside.</summary>
        Bound,

        /// <summary>Water at the bottom of a chasm or river. Mesh only.</summary>
        Water,
    }
}
