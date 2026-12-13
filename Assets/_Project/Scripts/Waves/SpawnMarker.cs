using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>Blinks at a spawn point, then spawns the soul. Cancelled if the wave ends first.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpawnMarker : MonoBehaviour
    {
        [Tooltip("Blinks per second.")]
        [SerializeField, Min(0.1f)] private float blinkRate = 6f;

        private SpriteRenderer sprite;
        private EnemyData soul;
        private float healthMultiplier;
        private float damageMultiplier;
        private float timer;

        /// <summary>Markers that will spawn a soul soon; counted towards the alive-souls limit.</summary>
        public static int ActiveCount { get; private set; }

        private void Awake() => sprite = GetComponent<SpriteRenderer>();

        private void OnEnable()
        {
            ActiveCount++;
            GameEvents.WaveEnded += OnWaveEnded;
        }

        private void OnDisable()
        {
            ActiveCount--;
            GameEvents.WaveEnded -= OnWaveEnded;
            soul = null;
        }

        public void Begin(EnemyData soulData, float healthMult, float damageMult, float delay)
        {
            soul = soulData;
            healthMultiplier = healthMult;
            damageMultiplier = damageMult;
            timer = delay;
        }

        private void Update()
        {
            if (soul == null) return;

            timer -= Time.deltaTime;
            sprite.enabled = Mathf.Repeat(timer * blinkRate, 1f) > 0.5f;
            if (timer > 0f) return;

            Soul.Spawn(soul, transform.position, healthMultiplier, damageMultiplier);
            ObjectPools.Release(this);
        }

        private void OnWaveEnded(int wave) => ObjectPools.Release(this);
    }
}
