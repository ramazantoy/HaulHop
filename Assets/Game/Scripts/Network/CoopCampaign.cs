using AF.Save;
using Cysharp.Threading.Tasks;
using VContainer;

namespace HaulHop.Network
{
    /// <summary>The host's saved progress through the course. Fields are only ever added; a breaking change uses a new key.</summary>
    public sealed class CoopCampaignData
    {
        /// <summary>The furthest station both vehicles have entered (0 is the start square).</summary>
        public int station;

        /// <summary>The run's time when that station was entered (s).</summary>
        public float elapsed;
    }

    /// <summary>The course progress that outlives the session: the host resumes from the last station both vehicles reached.</summary>
    public interface ICoopCampaign
    {
        /// <summary>The station the run resumes at.</summary>
        int Station { get; }

        /// <summary>The run's time at that station (s).</summary>
        float Elapsed { get; }

        /// <summary>True once a station past the start is saved: there is something to continue.</summary>
        bool HasProgress { get; }

        /// <summary>Notes that both vehicles entered <paramref name="station"/> at <paramref name="elapsed"/>. A station not past the saved one is ignored.</summary>
        bool Advance(int station, float elapsed);

        /// <summary>Forgets the progress: the next run starts at the start square.</summary>
        void Reset();

        /// <summary>Writes the progress to disk; the result is not awaited.</summary>
        void Save();
    }

    /// <summary>Only the host's machine reads and writes this; a client's own file is never used.</summary>
    public sealed class CoopCampaign : Savable<CoopCampaignData>, ICoopCampaign
    {
        private readonly ISaveService _save;
        private int _station;
        private float _elapsed;

        [Inject]
        public CoopCampaign(ISaveService save)
        {
            _save = save;
        }

        // Tests: no disk.
        internal CoopCampaign()
        {
        }

        public override string Key => "coop.campaign";
        public override SaveDocument Document => SaveDocument.Global;

        public int Station => _station;
        public float Elapsed => _elapsed;
        public bool HasProgress => _station > 0;

        public bool Advance(int station, float elapsed)
        {
            if (station <= _station) return false;
            _station = station;
            _elapsed = Sanitize(elapsed);
            return true;
        }

        public void Reset()
        {
            _station = 0;
            _elapsed = 0f;
        }

        public void Save() => _save?.SaveGlobal().Forget();

        protected override CoopCampaignData Capture() => new CoopCampaignData { station = _station, elapsed = _elapsed };

        protected override void Restore(CoopCampaignData data)
        {
            _station = data.station < 0 ? 0 : data.station;
            _elapsed = _station == 0 ? 0f : Sanitize(data.elapsed);
        }

        private static float Sanitize(float seconds) => float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f ? 0f : seconds;
    }
}
