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
                case BumpsSettings s: BumpsShape.Build(s, builder); break;
                case GateTunnelSettings s: GateTunnelShape.Build(s, builder); break;
                case CliffLiftSettings s: CliffLiftShape.Build(s, builder); break;
                case ChasmSettings s: ChasmShape.Build(s, builder); break;
                case CrateStepSettings s: CrateStepShape.Build(s, builder); break;
                case WeightGateSettings s: WeightGateShape.Build(s, builder); break;
                case CatapultSettings s: CatapultShape.Build(s, builder); break;
                case RiverCrossingSettings s: RiverCrossingShape.Build(s, builder); break;
                case FinishSettings s: FinishShape.Build(s, builder); break;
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
                case BumpsSettings s: return BumpsShape.RequiredLength(s);
                case GateTunnelSettings s: return GateTunnelShape.RequiredLength(s);
                case CliffLiftSettings s: return CliffLiftShape.RequiredLength(s);
                case ChasmSettings s: return ChasmShape.RequiredLength(s);
                case CrateStepSettings s: return CrateStepShape.RequiredLength(s);
                case WeightGateSettings s: return WeightGateShape.RequiredLength(s);
                case CatapultSettings s: return CatapultShape.RequiredLength(s);
                case RiverCrossingSettings s: return RiverCrossingShape.RequiredLength(s);
                case FinishSettings s: return FinishShape.RequiredLength(s);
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
