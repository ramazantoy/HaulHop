using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>
    /// Whether a seat takes a plank. It is generous on purpose: the crane does not reach far enough to set a long plank down on
    /// its seat, so the plank is let go of near it and slides the rest of the way.
    /// </summary>
    public static class PlankSeatRule
    {
        /// <summary>A plank this far under its seat has fallen past it (m).</summary>
        private const float Below = 0.5f;

        public static bool Captures(in Pose plank, in Pose seat, in SeatCapture capture)
        {
            var local = Quaternion.Inverse(seat.rotation) * (plank.position - seat.position);
            if (Mathf.Abs(local.z) > capture.Along || Mathf.Abs(local.x) > capture.Across || local.y < -Below) return false;
            var heading = Quaternion.Inverse(seat.rotation) * (plank.rotation * Vector3.forward);
            heading.y = 0f;
            var off = Vector3.Angle(heading, Vector3.forward);
            return Mathf.Min(off, 180f - off) <= capture.Yaw;
        }

        /// <summary>The seat's heading, or its opposite if the plank is nearer to that: it does not spin round to be seated.</summary>
        public static Quaternion Settled(Quaternion plank, Quaternion seat) =>
            Quaternion.Angle(plank, seat) <= 90f ? seat : seat * Quaternion.Euler(0f, 180f, 0f);
    }
}
