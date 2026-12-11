using System;
using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>
    /// Shared health component for the player, souls and the boss.
    /// The owner sets the max value from its data asset via Initialize().
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        /// <summary>Current and max health.</summary>
        public event Action<float, float> Changed;
        /// <summary>Final damage taken and whether it was a crit.</summary>
        public event Action<float, bool> Damaged;
        public event Action Died;

        public float Current { get; private set; }
        public float Max { get; private set; }
        public bool IsAlive => !IsDead;
        public bool IsDead { get; private set; }
        public bool IsInvulnerable { get; set; }
        /// <summary>Incoming damage is multiplied by this value (armor, buffs).</summary>
        public float DamageTakenMultiplier { get; set; } = 1f;

        /// <summary>Sets max health and fully restores. Also used when a pooled object is reused.</summary>
        public void Initialize(float max)
        {
            Max = max;
            Current = max;
            IsDead = false;
            IsInvulnerable = false;
            Changed?.Invoke(Current, Max);
        }

        /// <summary>Changes max health; an increase also adds the difference to current health.</summary>
        public void SetMax(float max)
        {
            float increase = Mathf.Max(0f, max - Max);
            Max = max;
            Current = Mathf.Min(Current + increase, Max);
            Changed?.Invoke(Current, Max);
        }

        public void TakeDamage(float amount, bool isCrit)
        {
            if (IsDead || IsInvulnerable || amount <= 0f) return;

            float finalDamage = amount * DamageTakenMultiplier;
            Current = Mathf.Max(0f, Current - finalDamage);
            Damaged?.Invoke(finalDamage, isCrit);
            Changed?.Invoke(Current, Max);

            if (Current <= 0f)
            {
                IsDead = true;
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f || Current >= Max) return;

            Current = Mathf.Min(Max, Current + amount);
            Changed?.Invoke(Current, Max);
        }

        /// <summary>Heals a fraction of max health (0.3 = 30%).</summary>
        public void HealFraction(float fraction) => Heal(Max * fraction);

#if UNITY_EDITOR
        // Editor-only helpers, available from the component's context menu in Play Mode.
        [ContextMenu("Debug/Take 5 Damage")]
        private void DebugTakeDamage() => TakeDamage(5f, false);

        [ContextMenu("Debug/Heal 30%")]
        private void DebugHeal() => HealFraction(0.3f);
#endif
    }
}
