using System;
using System.Collections;
using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>
    /// Huge scythe swing: shows the hit zone, then damages the player if still inside it.
    /// One attack makes BossData.SweepStrikes swings; the later ones re-aim at the player.
    /// </summary>
    [RequireComponent(typeof(BossController))]
    public class ScytheSweep : SoulAttack
    {
        [SerializeField] private AttackShape zone;

        private BossData boss;
        private bool sweeping;

        /// <summary>Raised when the warning appears: direction of the swing and seconds until the hit.</summary>
        public event Action<Vector2, float> SweepStarted;

        protected override float Cooldown => boss.SweepCooldown;

        protected override void Awake()
        {
            base.Awake();
            boss = GetComponent<BossController>().Data;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            sweeping = false;
        }

        protected override bool TryAttack()
        {
            if (sweeping || !PlayerLocator.Exists) return false;
            if ((PlayerLocator.Position - Soul.Center).magnitude > boss.SweepRange) return false;

            StartCoroutine(Sweep());
            return true;
        }

        private IEnumerator Sweep()
        {
            sweeping = true;
            for (int strike = 0; strike < boss.SweepStrikes && PlayerLocator.Exists && !Soul.IsDying; strike++)
            {
                if (strike > 0) yield return new WaitForSeconds(boss.SweepFollowUpDelay);
                float warning = strike == 0 ? boss.SweepWarningTime : boss.SweepFollowUpWarningTime;
                Vector2 origin = Soul.Center;
                Vector2 direction = (PlayerLocator.Position - origin).normalized;

                zone.DrawArc(origin, boss.SweepRange, direction, boss.SweepArc, warning);
                SweepStarted?.Invoke(direction, warning);
                yield return new WaitForSeconds(warning);

                if (!PlayerLocator.TryGetDamageable(out IDamageable player)) break;
                Vector2 toPlayer = PlayerLocator.Position - origin;
                if (toPlayer.magnitude <= boss.SweepRange && Vector2.Angle(direction, toPlayer) <= boss.SweepArc * 0.5f)
                    player.TakeDamage(Soul.Damage * boss.SweepDamageMultiplier, false);
            }
            sweeping = false;
        }
    }
}
