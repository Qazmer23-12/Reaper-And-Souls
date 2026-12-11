using ReaperAndSouls.Arena;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>
    /// Runs the waves of a WaveSequence: wave timer, spawning through markers on the arena border,
    /// wave end and the break before the shop. Starts the next wave when the intermission ends.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private WaveSequence sequence;
        [SerializeField] private ArenaBounds arena;
        [SerializeField] private SpawnMarker markerPrefab;

        private int waveIndex = -1;
        private float waveTimer;
        private float spawnTimer;
        private bool waveRunning;

        public int WaveNumber => waveIndex + 1;
        public int WaveCount => sequence.Waves.Count;
        public float TimeLeft => waveRunning ? waveTimer : 0f;
        private WaveData CurrentWave => sequence.Waves[waveIndex];
        private bool IsLastWave => waveIndex >= sequence.Waves.Count - 1;

        private void OnEnable()
        {
            GameEvents.IntermissionEnded += StartNextWave;
            GameEvents.PlayerDied += OnPlayerDied;
        }

        private void OnDisable()
        {
            GameEvents.IntermissionEnded -= StartNextWave;
            GameEvents.PlayerDied -= OnPlayerDied;
        }

        private void Start() => StartNextWave();

        private void Update()
        {
            if (!waveRunning) return;

            waveTimer -= Time.deltaTime;
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnGroup();
                spawnTimer = CurrentWave.SpawnInterval;
            }

            if (waveTimer <= 0f) EndWave();
        }

        private void StartNextWave()
        {
            if (IsLastWave) return;

            waveIndex++;
            waveTimer = CurrentWave.Duration;
            spawnTimer = 0f;
            waveRunning = true;
            GameEvents.RaiseWaveStarted(WaveNumber, CurrentWave.Duration);
        }

        private void SpawnGroup()
        {
            WaveData wave = CurrentWave;
            for (int i = 0; i < wave.SoulsPerSpawn; i++)
            {
                var soul = wave.PickSoul();
                if (soul == null) continue;

                Vector2 position = arena.RandomPointOnEdge(sequence.SpawnEdgeInset);
                SpawnMarker marker = ObjectPools.Spawn(markerPrefab, position, Quaternion.identity);
                marker.Begin(soul, wave.HealthMultiplier, wave.DamageMultiplier, sequence.SpawnWarningTime);
            }
        }

        private void EndWave()
        {
            waveRunning = false;
            GameEvents.RaiseWaveEnded(WaveNumber);

            // The final wave leads to victory (stage 6 replaces it with the boss fight).
            if (IsLastWave) GameEvents.RaiseRunWon();
            else Invoke(nameof(StartIntermission), sequence.ShopDelay);
        }

        private void StartIntermission() => GameEvents.RaiseIntermissionStarted(WaveNumber);

        private void OnPlayerDied()
        {
            waveRunning = false;
            CancelInvoke();
        }
    }
}
