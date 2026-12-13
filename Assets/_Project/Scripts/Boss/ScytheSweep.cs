using System;
using System.Collections;
using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Huge scythe swing: shows the hit zone, then damages the player if still inside it.</summary>
    [RequireComponent(typeof(BossController))]
    public class ScytheSweep : SoulAttack
    {
        [SerializeField] private AttackShape zone;

        private BossData boss;

        /// <summary>Raised when the warning appears: direction of the swing and seconds until the hit.</summary>
        public event Action<Vector2, float> SweepStarted;

        protected override float Cooldown => boss.SweepCooldown;

        protected override void Awake()
        {
            base.Awake();
            boss = GetComponent<BossController>().Data;
        }

        private void OnDisable() => StopAllCoroutines();

        protected override bool TryAttack()
        {
            if (!PlayerLocator.Exists) return false;
            Vector2 toPlayer = PlayerLocator.Position - Soul.Center;
            if (toPlayer.magnitude > boss.SweepRange) return false;

            StartCoroutine(Sweep(Soul.Center, toPlayer.normalized));
            return true;
        }

        private IEnumerator Sweep(Vector2 origin, Vector2 direction)
        {
            zone.DrawArc(origin, boss.SweepRange, direction, boss.SweepArc, boss.SweepWarningTime);
            SweepStarted?.Invoke(direction, boss.SweepWarningTime);
            yield return new WaitForSeconds(boss.SweepWarningTime);

            if (!PlayerLocator.TryGetDamageable(out IDamageable player)) yield break;
            Vector2 toPlayer = PlayerLocator.Position - origin;
            if (toPlayer.magnitude <= boss.SweepRange && Vector2.Angle(direction, toPlayer) <= boss.SweepArc * 0.5f)
                player.TakeDamage(Soul.Damage * boss.SweepDamageMultiplier, false);
        }
    }
}
