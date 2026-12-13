namespace HaulHop.Stations
{
    /// <summary>What shows a switch, a plate or a lever, as working or not.</summary>
    public interface ISwitchView
    {
        void Show(bool on);
    }
}
