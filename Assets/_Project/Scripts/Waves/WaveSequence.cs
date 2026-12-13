using System.Collections.Generic;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>The ordered waves of a run plus settings shared by all waves.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Wave Sequence", fileName = "WaveSequence")]
    public class WaveSequence : ScriptableObject
    {
        [SerializeField] private List<WaveData> waves = new();
        [Tooltip("Seconds a spawn marker blinks before the soul appears.")]
        [SerializeField, Min(0f)] private float spawnWarningTime = 1f;
        [Tooltip("How far inside the arena border souls spawn, in units.")]
        [SerializeField, Min(0f)] private float spawnEdgeInset = 1f;
        [Tooltip("Seconds between the end of a wave and the shop, so wisps can reach the player.")]
        [SerializeField, Min(0f)] private float shopDelay = 1.5f;
        [Tooltip("How far inside the arena border the boss spawns, in units.")]
        [SerializeField, Min(0f)] private float bossSpawnInset = 3f;
        [Tooltip("Spawning waits while this many souls (and pending spawn markers) are on the arena.")]
        [SerializeField, Min(1)] private int maxAliveSouls = 55;

        public IReadOnlyList<WaveData> Waves => waves;
        public float SpawnWarningTime => spawnWarningTime;
        public float SpawnEdgeInset => spawnEdgeInset;
        public float ShopDelay => shopDelay;
        public float BossSpawnInset => bossSpawnInset;
        public int MaxAliveSouls => maxAliveSouls;
    }
}
