using HaulHop.Network;

namespace HaulHop.UI
{
    /// <summary>Which vehicle the local player sits in; <see cref="Seat.None"/> until they are in one.</summary>
    public interface ISeatSource
    {
        Seat Seat { get; }
    }
}
