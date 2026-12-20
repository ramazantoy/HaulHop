using System.Text;
using HaulHop.Stations;

namespace HaulHop.Network
{
    /// <summary>The course's debug lines: the stations left behind, what the mechanisms are doing and the last launch.</summary>
    internal sealed class CourseHudLines : IHudLines
    {
        private readonly StationsDrive _stations;
        private readonly CatapultDrive _catapult;
        private readonly CourseRespawn _respawn;

        public CourseHudLines(StationsDrive stations, CatapultDrive catapult, CourseRespawn respawn)
        {
            _stations = stations;
            _catapult = catapult;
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
            AppendLaunch(text);
        }

        private void AppendLaunch(StringBuilder text)
        {
            var launch = _catapult.Launches;
            if (!launch.HasLaunched) return;
            text.AppendFormat("launch: peak {0:0.0} m", launch.Peak);
            if (launch.HasLanded) text.AppendFormat(", came down at z {0:0.0}, y {1:0.0}", launch.Landed.z, launch.Landed.y);
            else text.Append(", in the air");
            text.Append('\n');
        }
    }
}
