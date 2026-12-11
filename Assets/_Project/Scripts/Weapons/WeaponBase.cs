using System;
using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ReaperAndSouls.Weapons
{
    /// <summary>
    /// Shared weapon logic: cooldown, nearest-target search and damage with crits.
    /// Each weapon only overrides Attack().
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [Tooltip("Optional placeholder visual for the attack.")]
        [SerializeField] private AttackShape attackShape;

        private float cooldownTimer;
        private Action<IDamageable> hitHandler;

        public WeaponData Data { get; private set; }
        public int Level { get; private set; }

        protected PlayerStats Stats { get; private set; }
        protected AttackShape Shape => attackShape;
        protected Vector2 OwnerPosition => Stats.transform.position;
        protected float Range => Data.Range * Stats.GetMultiplier(StatType.Range);
        protected float Cooldown => Data.GetCooldown(Level) / Stats.GetMultiplier(StatType.AttackSpeed);
        /// <summary>False for weapons that attack without a target (auras).</summary>
        protected virtual bool NeedsTarget => true;

        public void Initialize(WeaponData data, int level, PlayerStats stats)
        {
            Data = data;
            Level = Mathf.Clamp(level, 1, WeaponData.MaxLevel);
            Stats = stats;
            hitHandler = DealDamage;
        }

        private void Update()
        {
            if (Data == null) return;

            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer > 0f) return;

            Target target = default;
            if (NeedsTarget)
            {
                if (!Targeting.TryFindNearest(OwnerPosition, Range, Layers.EnemyMask, out target)) return;
                transform.right = target.Position - (Vector2)transform.position;
            }

            Attack(target);
            cooldownTimer = Cooldown;
        }

        /// <summary>Performs one attack. target is default for weapons with NeedsTarget = false.</summary>
        protected abstract void Attack(Target target);

        protected Vector2 DirectionFromOwner(Target target) => (target.Position - OwnerPosition).normalized;

        /// <summary>Rolls damage for one hit, with player damage bonus and crit chance.</summary>
        protected void DealDamage(IDamageable damageable)
        {
            float damage = Data.GetDamage(Level) * Stats.GetMultiplier(StatType.Damage);
            bool isCrit = Random.value * 100f < Stats.Get(StatType.CritChance);
            if (isCrit) damage *= Stats.Data.CritMultiplier;
            damageable.TakeDamage(damage, isCrit);
        }

        protected static void ApplyStun(Target target, float duration)
        {
            if (duration > 0f && target.Transform.TryGetComponent(out StatusEffects status))
                status.ApplyStun(duration);
        }

        protected static void ApplySlow(Target target, float percent, float duration)
        {
            if (percent > 0f && target.Transform.TryGetComponent(out StatusEffects status))
                status.ApplySlow(percent, duration);
        }

        /// <summary>Spawns the data's projectile from this weapon with the data's settings.</summary>
        protected void LaunchProjectile(Vector2 direction, Target homingTarget, Transform returnTo,
            Action<Vector2> onExplode = null)
        {
            Projectile projectile = ObjectPools.Spawn(Data.Projectile, transform.position, Quaternion.identity);
            projectile.Launch(new ProjectileLaunch
            {
                Direction = direction,
                Speed = Data.ProjectileSpeed,
                MaxDistance = Range * Data.ProjectileDistanceFactor,
                Pierce = Data.Pierce,
                AreaRadius = Data.AreaRadius,
                TargetMask = Layers.EnemyMask,
                HomingTarget = homingTarget,
                ReturnTo = returnTo,
                OnHit = hitHandler,
                OnExplode = onExplode
            });
        }
    }
}
