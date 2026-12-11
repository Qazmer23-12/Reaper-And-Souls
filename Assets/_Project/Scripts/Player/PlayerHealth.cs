using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Player
{
    /// <summary>
    /// Connects the player's Health with PlayerStats (max health, armor, regeneration)
    /// and reports health changes and death through GameEvents.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(PlayerStats))]
    public class PlayerHealth : MonoBehaviour
    {
        private Health health;
        private PlayerStats stats;

        private void Awake()
        {
            health = GetComponent<Health>();
            stats = GetComponent<PlayerStats>();
            health.Initialize(GetMaxHealth());
            ApplyArmor();
        }

        private void OnEnable()
        {
            health.Changed += OnHealthChanged;
            health.Died += OnDied;
            stats.Changed += OnStatsChanged;
            GameEvents.WaveEnded += OnWaveEnded;
        }

        private void OnDisable()
        {
            health.Changed -= OnHealthChanged;
            health.Died -= OnDied;
            stats.Changed -= OnStatsChanged;
            GameEvents.WaveEnded -= OnWaveEnded;
        }

        private void Start() => OnHealthChanged(health.Current, health.Max);

        private void Update()
        {
            float regeneration = stats.Get(StatType.Regeneration);
            if (regeneration > 0f) health.Heal(regeneration * Time.deltaTime);
        }

        private float GetMaxHealth() => Mathf.Max(1f, Mathf.Round(stats.Get(StatType.MaxHealth)));

        private void OnStatsChanged()
        {
            health.SetMax(GetMaxHealth());
            ApplyArmor();
        }

        // Positive armor reduces damage with diminishing returns, negative armor increases it.
        private void ApplyArmor()
        {
            float armor = stats.Get(StatType.Armor);
            float scale = stats.Data.ArmorScale;
            health.DamageTakenMultiplier = armor >= 0f ? scale / (scale + armor) : (scale - armor) / scale;
        }

        private void OnHealthChanged(float current, float max) => GameEvents.RaisePlayerHealthChanged(current, max);

        private void OnDied() => GameEvents.RaisePlayerDied();

        private void OnWaveEnded(int wave) => health.HealFraction(stats.Data.WaveEndHealFraction);
    }
}
