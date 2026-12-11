using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Shared attack timing: attacks every attackCooldown seconds when TryAttack succeeds; not while stunned.</summary>
    [RequireComponent(typeof(Soul), typeof(StatusEffects))]
    public abstract class SoulAttack : MonoBehaviour
    {
        private StatusEffects status;
        private float cooldownTimer;

        protected Soul Soul { get; private set; }

        protected virtual void Awake()
        {
            Soul = GetComponent<Soul>();
            status = GetComponent<StatusEffects>();
        }

        private void OnEnable() => cooldownTimer = 0f;

        private void Update()
        {
            if (Soul.Data == null) return;

            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer > 0f || status.IsStunned) return;

            if (TryAttack()) cooldownTimer = Soul.Data.AttackCooldown;
        }

        /// <summary>Attacks if possible; returns true if an attack happened.</summary>
        protected abstract bool TryAttack();
    }
}
