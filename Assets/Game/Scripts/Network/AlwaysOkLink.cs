namespace HaulHop.Network
{
    /// <summary>The link of a game without a network: always fine.</summary>
    public sealed class AlwaysOkLink : ILinkSource
    {
        public LinkState Link => LinkState.Ok;
    }
}
