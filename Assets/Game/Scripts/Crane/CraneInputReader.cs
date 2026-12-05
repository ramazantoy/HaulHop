using UnityEngine.InputSystem;

namespace HaulHop.Crane
{
    /// <summary>Reads the crane controls from the Gameplay map.</summary>
    public sealed class CraneInputReader : ICraneInput
    {
        private const string YAW = "Gameplay/CraneYaw";
        private const string BOOM = "Gameplay/CraneBoom";
        private const string WINCH = "Gameplay/CraneWinch";
        private const string MAGNET = "Gameplay/Magnet";

        private readonly InputAction _yaw;
        private readonly InputAction _boom;
        private readonly InputAction _winch;
        private readonly InputAction _magnet;

        public CraneInputReader(InputActionAsset actions)
        {
            _yaw = actions.FindAction(YAW, throwIfNotFound: true);
            _boom = actions.FindAction(BOOM, throwIfNotFound: true);
            _winch = actions.FindAction(WINCH, throwIfNotFound: true);
            _magnet = actions.FindAction(MAGNET, throwIfNotFound: true);
        }

        public CraneControls Read() => new CraneControls(
            _yaw.ReadValue<float>(),
            _boom.ReadValue<float>(),
            _winch.ReadValue<float>(),
            _magnet.WasPressedThisFrame());
    }
}
