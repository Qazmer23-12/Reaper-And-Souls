using System.Collections.Generic;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>One wave: duration, spawn rhythm, soul mix and stat multipliers.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Wave Data", fileName = "Wave")]
    public class WaveData : ScriptableObject
    {
        [SerializeField, Min(1f)] private float duration = 20f;
        [Tooltip("Seconds between spawn groups.")]
        [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
        [SerializeField, Min(1)] private int soulsPerSpawn = 1;
        [SerializeField, Min(0.1f)] private float healthMultiplier = 1f;
        [SerializeField, Min(0.1f)] private float damageMultiplier = 1f;
        [SerializeField] private List<SpawnEntry> souls = new();
        [Tooltip("If set, this is a boss wave: no timer and no regular spawns; it ends when the boss dies.")]
        [SerializeField] private EnemyData boss;

        public float Duration => duration;
        public float SpawnInterval => spawnInterval;
        public int SoulsPerSpawn => soulsPerSpawn;
        public float HealthMultiplier => healthMultiplier;
        public float DamageMultiplier => damageMultiplier;
        public EnemyData Boss => boss;
        public bool IsBossWave => boss != null;

        /// <summary>Weighted random soul type, or null if the list is empty.</summary>
        public EnemyData PickSoul()
        {
            float total = 0f;
            foreach (SpawnEntry entry in souls) total += entry.Weight;

            float roll = Random.value * total;
            foreach (SpawnEntry entry in souls)
            {
                roll -= entry.Weight;
                if (roll <= 0f && entry.Weight > 0f) return entry.Soul;
            }
            return souls.Count > 0 ? souls[^1].Soul : null;
        }
    }
}
