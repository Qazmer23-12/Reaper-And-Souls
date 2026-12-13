using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Shared attack timing: attacks every Cooldown seconds when TryAttack succeeds; not while stunned.</summary>
    [RequireComponent(typeof(Soul), typeof(StatusEffects))]
    public abstract class SoulAttack : MonoBehaviour
    {
        private StatusEffects status;
        private float cooldownTimer;

        protected Soul Soul { get; private set; }
        /// <summary>Seconds between attacks; EnemyData.AttackCooldown unless an attack has its own value.</summary>
        protected virtual float Cooldown => Soul.Data.AttackCooldown;

        protected virtual void Awake()
        {
            Soul = GetComponent<Soul>();
            status = GetComponent<StatusEffects>();
        }

        private void OnEnable() => cooldownTimer = 0f;

        private void Update()
        {
            if (Soul.Data == null || Soul.IsDying) return;

            cooldownTimer -= Time.deltaTime * Soul.AttackSpeedMultiplier;
            if (cooldownTimer > 0f || status.IsStunned) return;

            if (TryAttack()) cooldownTimer = Cooldown;
        }

        /// <summary>Attacks if possible; returns true if an attack happened.</summary>
        protected abstract bool TryAttack();
    }
}
