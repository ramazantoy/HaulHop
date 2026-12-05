namespace HaulHop.Crane
{
    /// <summary>Where the crane's controls come from. Read once per frame.</summary>
    public interface ICraneInput
    {
        CraneControls Read();
    }
}
