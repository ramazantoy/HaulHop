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
            for (var i = 0; i < _stations.SwitchCount; i++) text.Append("switch ").Append(i).Append(_stations.IsOn(i) ? " ON  " : " off ");
            for (var i = 0; i < _stations.MoverCount; i++) text.AppendFormat("mover {0} {1:0}%  ", i, _stations.Open(i) * 100f);
            if (_stations.SwitchCount + _stations.MoverCount > 0) text.Append('\n');
            if (!float.IsNaN(_stations.RideMin)) text.AppendFormat("truck over the platform {0:0.00} to {1:0.00} m\n", _stations.RideMin, _stations.RideMax);
            if (_stations.DoorDelaySeconds >= 0f) text.AppendFormat("plate seen to gate moving {0:0} ms\n", _stations.DoorDelaySeconds * 1000f);
        }
    }
}
