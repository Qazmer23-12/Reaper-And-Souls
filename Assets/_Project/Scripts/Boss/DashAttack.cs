using System;
using System.Collections;
using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Shows a red line towards the player, then dashes along it. Contact damage does the hurting.</summary>
    [RequireComponent(typeof(BossController), typeof(Rigidbody2D))]
    public class DashAttack : SoulAttack
    {
        [SerializeField] private AttackShape warningLine;

        private BossData boss;
        private Rigidbody2D body;
        private SoulMovement movement;
        private bool dashing;

        /// <summary>Raised when the boss starts moving along the dash line.</summary>
        public event Action<Vector2> DashStarted;
        /// <summary>Raised when the dash ends or is interrupted.</summary>
        public event Action DashFinished;

        protected override float Cooldown => boss.DashCooldown;

        protected override void Awake()
        {
            base.Awake();
            boss = GetComponent<BossController>().Data;
            body = GetComponent<Rigidbody2D>();
            movement = GetComponent<SoulMovement>();
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            if (dashing) FinishDash();
        }

        protected override bool TryAttack()
        {
            if (dashing || !PlayerLocator.Exists) return false;
            StartCoroutine(Dash());
            return true;
        }

        private IEnumerator Dash()
        {
            dashing = true;
            movement.enabled = false; // stand still during the warning, then move only by the dash
            body.linearVelocity = Vector2.zero;

            Vector2 start = Soul.Center;
            Vector2 direction = (PlayerLocator.Position - start).normalized;
            warningLine.DrawLine(start, start + direction * boss.DashDistance, boss.DashWarningTime);
            yield return new WaitForSeconds(boss.DashWarningTime);

            DashStarted?.Invoke(direction);
            float duration = boss.DashDistance / boss.DashSpeed;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.fixedDeltaTime)
            {
                body.linearVelocity = direction * boss.DashSpeed;
                yield return new WaitForFixedUpdate();
            }
            FinishDash();
        }

        private void FinishDash()
        {
            body.linearVelocity = Vector2.zero;
            movement.enabled = true;
            dashing = false;
            DashFinished?.Invoke();
        }
    }
}
