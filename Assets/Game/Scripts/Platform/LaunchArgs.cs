using System;

namespace HaulHop.Platform
{
    /// <summary>Reads the command line Steam starts the game with when the player accepts an invite from the friends list.</summary>
    public static class LaunchArgs
    {
        private const string CONNECT_LOBBY = "+connect_lobby";

        /// <summary>The lobby id after <c>+connect_lobby</c>, or 0 when the argument is missing or not a number.</summary>
        public static ulong ConnectLobby(string[] args)
        {
            if (args == null)
                return 0;
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (!string.Equals(args[i], CONNECT_LOBBY, StringComparison.Ordinal))
                    continue;
                return ulong.TryParse(args[i + 1], out var id) ? id : 0;
            }

            return 0;
        }
    }
}
