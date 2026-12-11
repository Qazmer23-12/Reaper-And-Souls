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
        /// <summary>A soul was caught (killed) at this position.</summary>
        public static event Action<Vector2> SoulCaught;
        /// <summary>A currency wisp reached the player; the argument is its value.</summary>
        public static event Action<int> CurrencyCollected;
        /// <summary>New wallet total.</summary>
        public static event Action<int> CurrencyChanged;

        public static void RaisePlayerHealthChanged(float current, float max) => PlayerHealthChanged?.Invoke(current, max);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaiseSoulCaught(Vector2 position) => SoulCaught?.Invoke(position);
        public static void RaiseCurrencyCollected(int value) => CurrencyCollected?.Invoke(value);
        public static void RaiseCurrencyChanged(int total) => CurrencyChanged?.Invoke(total);

        // Clears stale subscribers when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEvents()
        {
            PlayerHealthChanged = null;
            PlayerDied = null;
            SoulCaught = null;
            CurrencyCollected = null;
            CurrencyChanged = null;
        }
    }
}
