using System;
using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>Global game events for loosely coupled systems (UI, audio, managers).</summary>
    public static class GameEvents
    {
        /// <summary>Player's current and max health.</summary>
        public static event Action<float, float> PlayerHealthChanged;
        public static event Action PlayerDied;

        public static void RaisePlayerHealthChanged(float current, float max) => PlayerHealthChanged?.Invoke(current, max);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();

        // Clears stale subscribers when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEvents()
        {
            PlayerHealthChanged = null;
            PlayerDied = null;
        }
    }
}
