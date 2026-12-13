using ReaperAndSouls.Arena;
using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>
    /// Runs the waves of a WaveSequence: wave timer, spawning through markers on the arena border,
    /// wave end and the break before the shop. Starts the next wave when the intermission ends.
    /// A boss wave has no timer or regular spawns and ends when the boss is defeated.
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
        private int FreeSoulSlots => sequence.MaxAliveSouls - Soul.ActiveCount - SpawnMarker.ActiveCount;

        private void OnEnable()
        {
            GameEvents.IntermissionEnded += StartNextWave;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossDefeated += OnBossDefeated;
        }

        private void OnDisable()
        {
            GameEvents.IntermissionEnded -= StartNextWave;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossDefeated -= OnBossDefeated;
        }

        private void Start() => StartNextWave();

        private void Update()
        {
            if (!waveRunning || CurrentWave.IsBossWave) return;

            waveTimer -= Time.deltaTime;
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f && FreeSoulSlots > 0) // at the limit the spawn waits for free room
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

            if (CurrentWave.IsBossWave)
            {
                SpawnBoss();
                GameEvents.RaiseWaveStarted(WaveNumber, 0f);
            }
            else
            {
                GameEvents.RaiseWaveStarted(WaveNumber, CurrentWave.Duration);
            }
        }

        private void SpawnGroup()
        {
            WaveData wave = CurrentWave;
            int count = Mathf.Min(wave.SoulsPerSpawn, FreeSoulSlots);
            for (int i = 0; i < count; i++)
            {
                EnemyData soul = wave.PickSoul();
                if (soul == null) continue;

                SpawnWithMarker(soul, arena.RandomPointOnEdge(sequence.SpawnEdgeInset));
            }
        }

        // The boss appears at the middle of the arena side farthest from the player.
        private void SpawnBoss()
        {
            Rect area = arena.Area;
            float inset = sequence.BossSpawnInset;
            Vector2[] candidates =
            {
                new(area.center.x, area.yMax - inset), new(area.center.x, area.yMin + inset),
                new(area.xMin + inset, area.center.y), new(area.xMax - inset, area.center.y)
            };

            Vector2 player = PlayerLocator.Exists ? PlayerLocator.Position : area.center;
            Vector2 best = candidates[0];
            foreach (Vector2 point in candidates)
                if ((point - player).sqrMagnitude > (best - player).sqrMagnitude) best = point;

            SpawnWithMarker(CurrentWave.Boss, best);
        }

        private void SpawnWithMarker(EnemyData soul, Vector2 position)
        {
            SpawnMarker marker = ObjectPools.Spawn(markerPrefab, position, Quaternion.identity);
            marker.Begin(soul, CurrentWave.HealthMultiplier, CurrentWave.DamageMultiplier, sequence.SpawnWarningTime);
        }

        private void EndWave()
        {
            waveRunning = false;
            GameEvents.RaiseWaveEnded(WaveNumber);

            // The final wave (the boss wave) leads to victory.
            if (IsLastWave) GameEvents.RaiseRunWon();
            else Invoke(nameof(StartIntermission), sequence.ShopDelay);
        }

        private void StartIntermission() => GameEvents.RaiseIntermissionStarted(WaveNumber);

        private void OnBossDefeated(Vector2 position)
        {
            if (waveRunning && CurrentWave.IsBossWave) EndWave();
        }

        private void OnPlayerDied()
        {
            waveRunning = false;
            CancelInvoke();
        }
    }
}
