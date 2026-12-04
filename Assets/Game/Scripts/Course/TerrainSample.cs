namespace HaulHop.Course
{
    /// <summary>The terrain at one point: its height and how much of each surface layer covers it (the five weights add up to 1).</summary>
    public readonly struct TerrainSample
    {
        public TerrainSample(float height, float sand, float rockLight, float rockMid, float rockDark, float road)
        {
            Height = height;
            Sand = sand;
            RockLight = rockLight;
            RockMid = rockMid;
            RockDark = rockDark;
            Road = road;
        }

        /// <summary>World height.</summary>
        public float Height { get; }

        public float Sand { get; }
        public float RockLight { get; }
        public float RockMid { get; }
        public float RockDark { get; }

        /// <summary>The driven strip down the middle of the road.</summary>
        public float Road { get; }
    }
}
