using System.Collections.Generic;
using ReaperAndSouls.Arena;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.DevTools
{
    /// <summary>Test helper until WaveManager exists: spawns random souls from the list on the arena border.</summary>
    public class TestSoulSpawner : MonoBehaviour
    {
        [SerializeField] private ArenaBounds arena;
        [SerializeField] private List<EnemyData> souls = new();
        [SerializeField, Min(0.1f)] private float interval = 1f;
        [SerializeField, Min(0f)] private float edgeInset = 1f;

        private float timer;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || souls.Count == 0 || arena == null) return;

            timer = interval;
            EnemyData data = souls[Random.Range(0, souls.Count)];
            if (data != null && data.Prefab != null) Soul.Spawn(data, arena.RandomPointOnEdge(edgeInset));
        }
    }
}
