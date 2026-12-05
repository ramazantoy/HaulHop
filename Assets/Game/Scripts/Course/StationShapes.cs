using System;

namespace HaulHop.Course
{
    /// <summary>Picks the shape that draws a station's settings.</summary>
    internal static class StationShapes
    {
        internal static void Build(StationSettings settings, StationBuilder builder)
        {
            switch (settings)
            {
                case GateTunnelSettings s: GateTunnelShape.Build(s, builder); break;
                case SquareSettings s: SquareShape.Build(s, builder); break;
                case HighLedgeSettings s: HighLedgeShape.Build(s, builder); break;
                case RavineSettings s: RavineShape.Build(s, builder); break;
                case SeesawSettings s: SeesawShape.Build(s, builder); break;
                case MineSettings s: MineShape.Build(s, builder); break;
                default: throw new ArgumentException($"No shape for {settings?.GetType().Name ?? "null"}.", nameof(settings));
            }
        }

        /// <summary>The shortest the station can be and still hold everything its settings put in it.</summary>
        internal static float RequiredLength(StationSettings settings)
        {
            switch (settings)
            {
                case GateTunnelSettings s: return GateTunnelShape.RequiredLength(s);
                case SquareSettings s: return SquareShape.RequiredLength(s);
                case HighLedgeSettings s: return HighLedgeShape.RequiredLength(s);
                case RavineSettings s: return RavineShape.RequiredLength(s);
                case SeesawSettings s: return SeesawShape.RequiredLength(s);
                case MineSettings s: return MineShape.RequiredLength(s);
                default: throw new ArgumentException($"No shape for {settings?.GetType().Name ?? "null"}.", nameof(settings));
            }
        }
    }
}
