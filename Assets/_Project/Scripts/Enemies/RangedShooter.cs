using System;
using ReaperAndSouls.Core;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Shoots projectiles at the player when in range; several projectiles form a fan.</summary>
    public class RangedShooter : SoulAttack
    {
        private Action<IDamageable> hitHandler;

        protected override void Awake()
        {
            base.Awake();
            hitHandler = OnProjectileHit;
        }

        protected override bool TryAttack()
        {
            if (!PlayerLocator.Exists) return false;

            Vector2 toPlayer = PlayerLocator.Position - (Vector2)transform.position;
            if (toPlayer.magnitude > Soul.Data.AttackRange) return false;

            int count = Soul.Data.ProjectilesPerShot;
            float spread = count > 1 ? Soul.Data.SpreadAngle : 0f;
            for (int i = 0; i < count; i++)
            {
                float offset = count > 1 ? -spread * 0.5f + spread * i / (count - 1) : 0f;
                Fire(Quaternion.Euler(0f, 0f, offset) * toPlayer);
            }
            return true;
        }

        private void Fire(Vector2 direction)
        {
            Projectile projectile = ObjectPools.Spawn(Soul.Data.Projectile, transform.position, Quaternion.identity);
            projectile.Launch(new ProjectileLaunch
            {
                Direction = direction,
                Speed = Soul.Data.ProjectileSpeed,
                MaxDistance = Soul.Data.ProjectileRange,
                TargetMask = Layers.PlayerMask,
                OnHit = hitHandler
            });
        }

        private void OnProjectileHit(IDamageable player) => player.TakeDamage(Soul.Damage, false);
    }
}
