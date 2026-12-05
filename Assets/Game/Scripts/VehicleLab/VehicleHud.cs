using System.Text;
using AF.Core;
using HaulHop.Vehicles;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.VehicleLab
{
    /// <summary>
    /// The lab's debug display: the driven vehicle's numbers and each wheel's state, refreshed a few times a second. Numbers
    /// only, so not localized.
    /// </summary>
    internal sealed class VehicleHud : IStartable, ITickable
    {
        private const string TEXT = "vehicleHudText";
        private const float RefreshSeconds = 0.1f;

        private readonly UIDocument _document;
        private readonly VehicleRoster _vehicles;
        private readonly IGameClock _clock;
        private readonly StringBuilder _text = new StringBuilder();
        private Label _label;
        private float _nextRefresh;

        public VehicleHud(UIDocument document, VehicleRoster vehicles, IGameClock clock)
        {
            _document = document;
            _vehicles = vehicles;
            _clock = clock;
        }

        public void Start() => _label = _document.rootVisualElement.Q<Label>(TEXT);

        public void Tick()
        {
            if (_label == null || _clock.Time < _nextRefresh) return;
            _nextRefresh = _clock.Time + RefreshSeconds;

            var vehicle = _vehicles.Active;
            var t = vehicle.Telemetry;
            _text.Clear();
            _text.Append(vehicle.DisplayName).Append('\n');
            _text.AppendFormat("speed {0,6:0.0} km/h   rpm {1:0.00}   throttle {2,5:0.00}\n", t.Speed * 3.6f, t.Rpm, t.Throttle);
            _text.AppendFormat("steer {0,5:0.0}°   grounded {1}/{2}\n", t.SteerAngle, t.GroundedWheels, vehicle.WheelCount);
            _text.AppendFormat("impact {0:0.0} m/s   landing {1:0.0} m/s\n", t.LastImpact, t.LastLanding);
            if (t.Nitro >= 0f) _text.AppendFormat("nitro {0:0%}{1}\n", t.Nitro, t.Boosting ? "  BOOST" : "");
            for (var i = 0; i < vehicle.WheelCount; i++)
            {
                var wheel = vehicle.Wheel(i);
                _text.AppendFormat("w{0} {1} comp {2:0.00}  slip {3,5:0.00} / {4,5:0.00}  load {5,6:0}\n", i, wheel.Grounded ? "●" : "○",
                    wheel.Compression, wheel.ForwardSlip, wheel.SideSlip, wheel.Load);
            }
            _text.Append("\nTab vehicle   Backspace reset");
            _label.text = _text.ToString();
        }
    }
}
