using System.Text;
using HaulHop.Stations;

namespace HaulHop.Network
{
    /// <summary>The course's debug lines: the stations left behind and what the mechanisms are doing.</summary>
    internal sealed class CourseHudLines : IHudLines
    {
        private readonly StationsDrive _stations;
        private readonly CourseRespawn _respawn;

        public CourseHudLines(StationsDrive stations, CourseRespawn respawn)
        {
            _stations = stations;
            _respawn = respawn;
        }

        public void Append(StringBuilder text)
        {
            text.Append("stations cleared ").Append(_respawn.StationsCleared).Append('\n');
            for (var i = 0; i < _stations.SwitchCount; i++) text.Append("plate ").Append(i).Append(_stations.IsOn(i) ? " ON  " : " off ");
            for (var i = 0; i < _stations.MoverCount; i++) text.AppendFormat("gate {0} {1:0}%  ", i, _stations.Open(i) * 100f);
            if (_stations.SwitchCount + _stations.MoverCount > 0) text.Append('\n');
            if (_stations.DoorDelaySeconds >= 0f) text.AppendFormat("plate seen to gate moving {0:0} ms\n", _stations.DoorDelaySeconds * 1000f);
        }
    }
}
