using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>Where the boom's tip is, in the truck's space, for a turret and boom pose.</summary>
    public readonly struct CraneReach
    {
        /// <summary>The turret's turning point, in the truck's space.</summary>
        public readonly Vector3 TurretFoot;

        /// <summary>The boom's hinge, in the turret's space.</summary>
        public readonly Vector3 BoomPin;

        /// <summary>The tip, in the level boom's space.</summary>
        public readonly Vector3 BoomHead;

        public CraneReach(Vector3 turretFoot, Vector3 boomPin, Vector3 boomHead)
        {
            TurretFoot = turretFoot;
            BoomPin = boomPin;
            BoomHead = boomHead;
        }

        public static Quaternion TurretRotation(float yaw) => Quaternion.Euler(0f, yaw, 0f);

        public static Quaternion BoomRotation(float pitch) => Quaternion.Euler(-pitch, 0f, 0f);

        public Vector3 Tip(float yaw, float pitch) => TurretFoot + TurretRotation(yaw) * (BoomPin + BoomRotation(pitch) * BoomHead);
    }
}
