using System;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// The state of every mechanism in one short byte array for the network: a bit per switch (on or off), then a byte per mover
    /// (how far open, in 255 steps). Both ends know how many of each there are from the course, so nothing else travels.
    /// </summary>
    public static class StationsPacking
    {
        private const float Steps = 255f;
        private const int BitsPerByte = 8;

        public static int Size(int switches, int movers) => (switches + BitsPerByte - 1) / BitsPerByte + movers;

        /// <summary>Writes the state into <paramref name="into"/>, which holds <see cref="Size"/> bytes.</summary>
        public static void Write(byte[] into, bool[] switchesOn, float[] moversOpen)
        {
            Array.Clear(into, 0, into.Length);
            for (var i = 0; i < switchesOn.Length; i++)
            {
                if (switchesOn[i]) into[i / BitsPerByte] |= (byte)(1 << (i % BitsPerByte));
            }
            var start = (switchesOn.Length + BitsPerByte - 1) / BitsPerByte;
            for (var i = 0; i < moversOpen.Length; i++) into[start + i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(moversOpen[i]) * Steps);
        }

        public static bool SwitchOn(byte[] data, int index) => (data[index / BitsPerByte] & (1 << (index % BitsPerByte))) != 0;

        public static float MoverOpen(byte[] data, int switches, int index) =>
            data[(switches + BitsPerByte - 1) / BitsPerByte + index] / Steps;
    }
}
