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
        TruckRamp,
        Seesaw,
        LaunchTarget,
        Bridge,
        Raft,
    }
}
