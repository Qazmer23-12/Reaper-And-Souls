using ReaperAndSouls.Core;
using ReaperAndSouls.Currency;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>
    /// Base soul: applies EnemyData (color, health, wave multipliers), drops currency wisps
    /// and returns to the pool when caught. Behaviour comes from extra components on prefab variants.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(SpriteRenderer), typeof(StatusEffects))]
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public class Soul : MonoBehaviour
    {
        [SerializeField] private CurrencyWisp wispPrefab;
        [Tooltip("Radius around the soul in which wisps are scattered, in units.")]
        [SerializeField, Min(0f)] private float dropSpread = 0.5f;

        private Health health;
        private SpriteRenderer sprite;
        private CircleCollider2D circle;

        public EnemyData Data { get; private set; }
        public float HealthMultiplier { get; private set; } = 1f;
        public float DamageMultiplier { get; private set; } = 1f;
        public float Damage => Data.Damage * DamageMultiplier;
        public SpriteRenderer Sprite => sprite;
        /// <summary>Collider radius in world units.</summary>
        public float Radius => circle.radius * transform.lossyScale.x;

        /// <summary>Spawns a soul of this type from the pool.</summary>
        public static Soul Spawn(EnemyData data, Vector2 position, float healthMultiplier = 1f, float damageMultiplier = 1f)
        {
            Soul soul = ObjectPools.Spawn(data.Prefab, position, Quaternion.identity);
            soul.Initialize(data, healthMultiplier, damageMultiplier);
            return soul;
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            sprite = GetComponent<SpriteRenderer>();
            circle = GetComponent<CircleCollider2D>();
        }

        private void OnEnable()
        {
            health.Died += OnDied;
            health.Damaged += OnDamaged;
            GameEvents.WaveEnded += OnWaveEnded;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
            health.Damaged -= OnDamaged;
            GameEvents.WaveEnded -= OnWaveEnded;
        }

        public void Initialize(EnemyData data, float healthMultiplier, float damageMultiplier)
        {
            Data = data;
            HealthMultiplier = healthMultiplier;
            DamageMultiplier = damageMultiplier;
            health.Initialize(data.MaxHealth * healthMultiplier);
            sprite.color = data.Color;
        }

        /// <summary>Switches to another data asset without touching health (used by boss phases).</summary>
        public void ChangeData(EnemyData data)
        {
            Data = data;
            sprite.color = data.Color;
        }

        /// <summary>Removes the soul without drops (e.g. at the end of a wave).</summary>
        public void Despawn() => ObjectPools.Release(this);

        private void OnWaveEnded(int wave) => Despawn();

        private void OnDamaged(float amount, bool isCrit) => GameEvents.RaiseEnemyDamaged(transform.position, amount, isCrit);

        private void OnDied()
        {
            Vector2 position = transform.position;
            for (int i = 0; wispPrefab != null && i < Data.CurrencyDrop; i++)
                ObjectPools.Spawn(wispPrefab, position + Random.insideUnitCircle * dropSpread, Quaternion.identity);

            GameEvents.RaiseSoulCaught(position);
            Despawn();
        }

        // Called when the component is added: top-down Rigidbody2D defaults.
        private void Reset()
        {
            var body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
        }
    }
}
