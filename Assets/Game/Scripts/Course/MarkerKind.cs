namespace HaulHop.Course
{
    /// <summary>
    /// What a marker stands for. Checkpoints and plates are drawn; the rest are anchors (gizmo only) where the mechanisms of the
    /// co-op milestones go.
    /// </summary>
    public enum MarkerKind
    {
        CheckpointTruck,
        CheckpointBuggy,
        PlateTruck,
        PlateBuggy,
        Lever,
        Gate,
        Elevator,
        Plank,
        Crate,
        Seesaw,
        LaunchTarget,

        /// <summary>A checkpoint partway through a station, for the truck.</summary>
        MidpointTruck,

        /// <summary>A checkpoint partway through a station, for the buggy.</summary>
        MidpointBuggy,

        /// <summary>Where a plank is meant to be laid; <see cref="Plank"/> is where one waits.</summary>
        PlankSeat,

        /// <summary>The truck's plate at the end of the course; with the buggy's, standing on both ends it.</summary>
        FinishTruck,

        /// <summary>The buggy's plate at the end of the course.</summary>
        FinishBuggy,
    }
}
