namespace HaulHop.Course
{
    /// <summary>What <see cref="CourseRules"/> found wrong.</summary>
    public enum CourseIssueKind
    {
        NoStations,
        NoFinish,
        FinishNotLast,
        StationTooShort,
        ConnectorTooShort,
        ConnectorTooSharp,
        RoadTooSteep,
        RoadTooNarrow,
        LedgeTooNarrow,
        LedgeClimbable,
        OpenEdgeTooLow,
        StepMismatch,
        ConnectorFolds,
        MissingCheckpoint,
        CheckpointOrder,
        TunnelFitsTruck,
        TunnelTooSmallForBuggy,
        GateTooSmallForTruck,
        OpeningsOverlap,
        ElevatorTooSmall,
        PlateTooSmall,
        PlateOutsideRoad,
        PlatesOverlap,
        ObjectOutsideRoad,
        RampTooSteep,
        RampOutsideStation,
        GapTooWide,
        LedgeOutOfOrder,
        OpenEdgeOutsideBasin,
        LandingTooShort,
        LedgeOutOfCraneReach,
        LedgeJumpable,
        PlanksDiffer,
    }

    /// <summary>One problem with the course: what, and in which station (-1 when it is not about one).</summary>
    public readonly struct CourseIssue
    {
        public CourseIssue(CourseIssueKind kind, int station, string message)
        {
            Kind = kind;
            Station = station;
            Message = message;
        }

        public CourseIssueKind Kind { get; }
        public int Station { get; }
        public string Message { get; }

        public override string ToString() => Station < 0 ? $"{Kind}: {Message}" : $"Station {Station}: {Kind}: {Message}";
    }
}
