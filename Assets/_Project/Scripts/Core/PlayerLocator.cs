using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>Lets souls find the player without a direct scene reference. The player registers itself.</summary>
    public static class PlayerLocator
    {
        public static Transform Transform { get; private set; }
        public static bool Exists => Transform != null;
        public static Vector2 Position => Transform.position;

        public static void Register(Transform player) => Transform = player;

        /// <summary>The player's IDamageable, if the player exists.</summary>
        public static bool TryGetDamageable(out IDamageable damageable)
        {
            damageable = null;
            return Exists && Transform.TryGetComponent(out damageable);
        }

        public static void Unregister(Transform player)
        {
            if (Transform == player) Transform = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState() => Transform = null;
    }
}
