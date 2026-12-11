using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>Physics layer masks used in code. Layers are created in Project Settings > Tags and Layers.</summary>
    public static class Layers
    {
        private static int? enemyMask;
        private static int? playerMask;

        /// <summary>Souls and the boss.</summary>
        public static int EnemyMask => enemyMask ??= LayerMask.GetMask("Enemy");

        public static int PlayerMask => playerMask ??= LayerMask.GetMask("Player");
    }
}
