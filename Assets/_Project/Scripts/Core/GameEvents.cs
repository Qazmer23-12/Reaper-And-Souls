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
        /// <summary>Wave number (from 1) and its duration in seconds.</summary>
        public static event Action<int, float> WaveStarted;
        /// <summary>Wave number that just ended: souls vanish, wisps fly to the player, the player heals.</summary>
        public static event Action<int> WaveEnded;
        /// <summary>Break between waves begins (the shop opens); the argument is the completed wave number.</summary>
        public static event Action<int> IntermissionStarted;
        /// <summary>The player leaves the shop; the next wave should start.</summary>
        public static event Action IntermissionEnded;
        public static event Action RunWon;
        /// <summary>Boss current and max health.</summary>
        public static event Action<float, float> BossHealthChanged;
        /// <summary>New boss phase number (from 1).</summary>
        public static event Action<int> BossPhaseChanged;
        /// <summary>Boss died at this position.</summary>
        public static event Action<Vector2> BossDefeated;
        /// <summary>An enemy took damage: position, amount and whether it was a crit (damage numbers).</summary>
        public static event Action<Vector2, float, bool> EnemyDamaged;
        /// <summary>Wisps were spent in the shop on an offer or a potion.</summary>
        public static event Action Purchased;
        /// <summary>The shop offers were rerolled.</summary>
        public static event Action ShopRerolled;
        /// <summary>Any UI button was pressed.</summary>
        public static event Action UIClicked;
        /// <summary>A weapon attacked; the argument is its attack sound.</summary>
        public static event Action<SoundEffect> WeaponAttacked;

        public static void RaisePlayerHealthChanged(float current, float max) => PlayerHealthChanged?.Invoke(current, max);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaiseSoulCaught(Vector2 position) => SoulCaught?.Invoke(position);
        public static void RaiseCurrencyCollected(int value) => CurrencyCollected?.Invoke(value);
        public static void RaiseCurrencyChanged(int total) => CurrencyChanged?.Invoke(total);
        public static void RaiseWaveStarted(int wave, float duration) => WaveStarted?.Invoke(wave, duration);
        public static void RaiseWaveEnded(int wave) => WaveEnded?.Invoke(wave);
        public static void RaiseIntermissionStarted(int completedWave) => IntermissionStarted?.Invoke(completedWave);
        public static void RaiseIntermissionEnded() => IntermissionEnded?.Invoke();
        public static void RaiseRunWon() => RunWon?.Invoke();
        public static void RaiseBossHealthChanged(float current, float max) => BossHealthChanged?.Invoke(current, max);
        public static void RaiseBossPhaseChanged(int phase) => BossPhaseChanged?.Invoke(phase);
        public static void RaiseBossDefeated(Vector2 position) => BossDefeated?.Invoke(position);
        public static void RaiseEnemyDamaged(Vector2 position, float amount, bool isCrit) => EnemyDamaged?.Invoke(position, amount, isCrit);
        public static void RaisePurchased() => Purchased?.Invoke();
        public static void RaiseShopRerolled() => ShopRerolled?.Invoke();
        public static void RaiseUIClicked() => UIClicked?.Invoke();
        public static void RaiseWeaponAttacked(SoundEffect sound) => WeaponAttacked?.Invoke(sound);

        // Clears stale subscribers when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEvents()
        {
            PlayerHealthChanged = null;
            PlayerDied = null;
            SoulCaught = null;
            CurrencyCollected = null;
            CurrencyChanged = null;
            WaveStarted = null;
            WaveEnded = null;
            IntermissionStarted = null;
            IntermissionEnded = null;
            RunWon = null;
            BossHealthChanged = null;
            BossPhaseChanged = null;
            BossDefeated = null;
            EnemyDamaged = null;
            Purchased = null;
            ShopRerolled = null;
            UIClicked = null;
            WeaponAttacked = null;
        }
    }
}
