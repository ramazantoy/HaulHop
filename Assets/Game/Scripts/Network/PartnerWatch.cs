namespace HaulHop.Network
{
    /// <summary>
    /// Tells the host that the other player was here and is gone. A room that never had a second player is just waiting; one
    /// that had one and lost them is a room the host can act on (invite again, or leave). Final results stay final: once the
    /// course is finished nobody is "gone", the result dialog has its own way out.
    /// </summary>
    public sealed class PartnerWatch
    {
        private bool _wasLinked;

        /// <summary>The other player has connected before and is not connected now. Always false on the client.</summary>
        public bool Gone { get; private set; }

        /// <param name="hosting">This machine is the host.</param>
        /// <param name="linked">The other player is connected right now.</param>
        /// <param name="finished">The course is finished.</param>
        public bool Update(bool hosting, bool linked, bool finished)
        {
            if (!hosting)
            {
                Gone = false;
                return Gone;
            }

            if (linked)
                _wasLinked = true;
            Gone = _wasLinked && !linked && !finished;
            return Gone;
        }
    }
}
