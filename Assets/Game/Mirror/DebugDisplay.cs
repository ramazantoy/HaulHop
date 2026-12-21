namespace HaulHop.Network
{
    /// <summary>
    /// Whether the debug display exists: in the Editor and in Development builds, never in a Release or store build. Unity defines
    /// <c>DEVELOPMENT_BUILD</c> only for a development player, which is what the build menu's Development kind makes.
    /// A property rather than a constant, so the branch it picks does not read as unreachable code in either build.
    /// </summary>
    internal static class DebugDisplay
    {
        public static bool Enabled
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return true;
#else
                return false;
#endif
            }
        }
    }
}
