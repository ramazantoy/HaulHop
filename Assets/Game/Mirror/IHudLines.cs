using System.Text;

namespace HaulHop.Network
{
    /// <summary>What a scene adds to the debug display.</summary>
    internal interface IHudLines
    {
        void Append(StringBuilder text);
    }
}
