using System;

namespace AF.Audio
{
    /// <summary>Which emitters get the limited voices: the ones with the lowest keys.</summary>
    internal static class EmitterBudget
    {
        /// <summary>
        /// Writes into <paramref name="picked"/> the indexes of the at most <paramref name="max"/> lowest of the first
        /// <paramref name="count"/> <paramref name="keys"/>, lowest first, and returns how many. A key of positive infinity is
        /// never picked; equal keys go in index order. <paramref name="picked"/> must hold at least min(max, count) entries.
        /// </summary>
        public static int Pick(float[] keys, int count, int max, int[] picked)
        {
            var taken = 0;
            var limit = Math.Min(max, count);
            while (taken < limit)
            {
                var best = -1;
                for (var i = 0; i < count; i++)
                {
                    if (float.IsPositiveInfinity(keys[i]) || IsPicked(picked, taken, i))
                        continue;
                    if (best < 0 || keys[i] < keys[best])
                        best = i;
                }
                if (best < 0)
                    break;
                picked[taken++] = best;
            }
            return taken;
        }

        private static bool IsPicked(int[] picked, int taken, int index)
        {
            for (var i = 0; i < taken; i++)
            {
                if (picked[i] == index)
                    return true;
            }
            return false;
        }
    }
}
