using HaulHop.Crane;
using HaulHop.Vehicles;

namespace HaulHop.Network
{
    /// <summary>
    /// The host's side of a remote seat. Commands arrive unordered and some not at all: only newer ones count, presses are
    /// kept until the vehicle or crane takes them, and a silent player's vehicle parks.
    /// </summary>
    public sealed class CommandInbox
    {
        private readonly float _timeout;
        private SeatCommand _last;
        private float _receivedAt;
        private bool _hasCommand;
        private bool _jumpPending;
        private bool _togglePending;

        /// <summary><paramref name="timeout"/>: silence (s) after which the seat counts as left alone.</summary>
        public CommandInbox(float timeout) => _timeout = timeout;

        /// <summary>The sequence of the newest command taken in.</summary>
        public ushort Sequence => _last.Sequence;

        /// <summary>The newest command says its sender has the pause open. Silence is not a pause (that is a lost link).</summary>
        public bool Paused => _hasCommand && ControlPacking.IsPaused(_last);

        /// <summary>Forgets everything: the next command starts the count again.</summary>
        public void Clear()
        {
            _hasCommand = false;
            _jumpPending = false;
            _togglePending = false;
            _last = default;
        }

        /// <summary>False when the command is older than one already taken.</summary>
        public bool Receive(in SeatCommand command, float now)
        {
            // After a silence the sender may have started over, so anything is accepted and no old press counts.
            var fresh = !_hasCommand || Silent(now);
            if (!fresh && !Newer(command.Sequence, _last.Sequence)) return false;
            if (fresh)
            {
                _jumpPending = false;
                _togglePending = false;
            }
            else
            {
                if (PressCounter.Since(_last.JumpCount, command.JumpCount) > 0) _jumpPending = true;
                // Two presses of a switch leave it where it was.
                if (PressCounter.Since(_last.MagnetCount, command.MagnetCount) % 2 == 1) _togglePending = !_togglePending;
            }
            _last = command;
            _receivedAt = now;
            _hasCommand = true;
            return true;
        }

        public VehicleControls TakeVehicle(float now)
        {
            if (!_hasCommand || Silent(now)) return VehicleControls.Parked;
            var jump = _jumpPending;
            _jumpPending = false;
            return ControlPacking.Vehicle(_last, jump);
        }

        public CraneControls TakeCrane(float now)
        {
            if (!_hasCommand || Silent(now)) return CraneControls.Idle;
            var toggle = _togglePending;
            _togglePending = false;
            return ControlPacking.Crane(_last, toggle);
        }

        private bool Silent(float now) => now - _receivedAt > _timeout;

        /// <summary>Later in a sequence that wraps around.</summary>
        private static bool Newer(ushort sequence, ushort than) => unchecked((short)(sequence - than)) > 0;
    }
}
