using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.DevTools
{
    /// <summary>
    /// Test target for weapons until souls exist: flashes on hit, shows stun/slow by color
    /// and respawns after death. Put it on the Enemy layer.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(SpriteRenderer), typeof(Collider2D))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 50f;
        [SerializeField, Min(0f)] private float respawnDelay = 1.5f;
        [SerializeField, Min(0f)] private float flashTime = 0.08f;
        [SerializeField] private Color normalColor = new(0.4f, 1f, 0.4f);
        [SerializeField] private Color hitColor = Color.white;
        [SerializeField] private Color critColor = Color.yellow;
        [SerializeField] private Color stunColor = new(1f, 0.6f, 0f);
        [SerializeField] private Color slowColor = new(0.4f, 0.6f, 1f);

        private Health health;
        private SpriteRenderer sprite;
        private Collider2D body;
        private StatusEffects status;
        private float flashTimer;
        private Color flashColor;

        private void Awake()
        {
            health = GetComponent<Health>();
            sprite = GetComponent<SpriteRenderer>();
            body = GetComponent<Collider2D>();
            status = GetComponent<StatusEffects>();
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
            health.Died += OnDied;
            Respawn();
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        private void Update()
        {
            if (flashTimer > 0f) flashTimer -= Time.deltaTime;
            sprite.color = flashTimer > 0f ? flashColor
                : status != null && status.IsStunned ? stunColor
                : status != null && status.IsSlowed ? slowColor
                : normalColor;
        }

        private void OnDamaged(float amount, bool isCrit)
        {
            flashColor = isCrit ? critColor : hitColor;
            flashTimer = flashTime;
        }

        private void OnDied()
        {
            sprite.enabled = false;
            body.enabled = false;
            Invoke(nameof(Respawn), respawnDelay);
        }

        private void Respawn()
        {
            health.Initialize(maxHealth);
            sprite.enabled = true;
            body.enabled = true;
        }
    }
}
