namespace HaulHop.Network
{
    /// <summary>The health of the connection to the other player, as this machine sees it.</summary>
    public interface ILinkSource
    {
        LinkState Link { get; }
    }
}
