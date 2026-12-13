using System.Text;
using AF.Core;
using Mirror;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// The trial's debug display: the role and seat, the delays, and how much a held load shakes against the magnet as drawn.
    /// Numbers only, so not localized.
    /// </summary>
    internal sealed class NetLabHud : IStartable, ILateTickable
    {
        private const string TEXT = "vehicleHudText";
        private const float RefreshSeconds = 0.1f;

        /// <summary>Frames the worst shake is taken over.</summary>
        private const int ShakeWindow = 300;

        private readonly UIDocument _document;
        private readonly ICoopPause _pause;
        private readonly NetSession _session;
        private readonly NetLabDrive _drive;
        private readonly NetClientDrive _client;
        private readonly NetRig _rig;
        private readonly NetRoom _room;
        private readonly LatencySimulation _latency;
        private readonly IGameClock _clock;
        private readonly IHudLines _lines;
        private readonly HangSteadiness _steadiness = new HangSteadiness(ShakeWindow);
        private readonly StringBuilder _text = new StringBuilder();
        private Label _label;
        private VisualElement _panel;
        private float _nextRefresh;
        private bool _holding;

        public NetLabHud(UIDocument document, NetSession session, NetLabDrive drive, NetClientDrive client, NetRig rig,
            NetRoom room, LatencySimulation latency, IGameClock clock, ICoopPause pause, IHudLines lines)
        {
            _lines = lines;
            _pause = pause;
            _document = document;
            _session = session;
            _drive = drive;
            _client = client;
            _rig = rig;
            _room = room;
            _latency = latency;
            _clock = clock;
        }

        public void Start()
        {
            _label = _document.rootVisualElement.Q<Label>(TEXT);
            _panel = _label?.parent;
        }

        /// <summary>After the network has moved the transforms for this frame.</summary>
        public void LateTick()
        {
            Measure();
            // A display of its own, not part of the game's screen: it gives way to the pause menu like the control hints do.
            if (_panel != null)
                _panel.style.display = _pause.IsOpen ? DisplayStyle.None : StyleKeyword.Null;
            if (_label == null || _clock.Time < _nextRefresh) return;
            _nextRefresh = _clock.Time + RefreshSeconds;
            Write();
        }

        private void Measure()
        {
            var crane = _rig.Crane.Crane;
            var load = crane.Load;
            _holding = load != null;
            if (!_holding)
            {
                _steadiness.Clear();
                return;
            }
            var magnet = crane.Magnet.transform;
            _steadiness.Add(Quaternion.Inverse(magnet.rotation) * (load.Body.transform.position - magnet.position));
        }

        private void Write()
        {
            _text.Clear();
            _text.Append(_session.Hosting ? "HOST" : "CLIENT").Append("   seat ").Append(_drive.Seat).Append('\n');
            _text.AppendFormat("simulated delay {0:0} ms each way\n", _latency.latency);
            if (!_session.Hosting)
            {
                if (!_client.Connected) _text.Append("connecting...\n");
                var buffer = NetworkClient.bufferTime * 1000.0;
                _text.AppendFormat("rtt {0:0} ms   buffer {1:0} ms\n", NetworkTime.rtt * 1000.0, buffer);
                if (_client.Probe.HasSample)
                    _text.AppendFormat("input to screen {0:0} ms\n", _client.Probe.Seconds * 1000.0 + buffer);
            }
            if (_session.Hosting && _room.Seating.Client == Seat.None) _text.Append("waiting for a friend...\n");
            _lines.Append(_text);
            if (_holding) _text.AppendFormat("load shake {0:0.0} mm (worst frame step)\n", _steadiness.Worst * 1000f);
            _text.Append("\nBackspace reset");
            _text.Append("   Esc pause");
            _label.text = _text.ToString();
        }
    }
}
