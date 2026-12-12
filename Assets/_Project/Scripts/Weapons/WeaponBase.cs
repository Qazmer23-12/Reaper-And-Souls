using System;
using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ReaperAndSouls.Weapons
{
    /// <summary>
    /// Shared weapon logic: cooldown, nearest-target search from the slot, smooth aiming
    /// (at the nearest target, otherwise along the player's movement) and damage with crits.
    /// Each weapon only overrides Attack().
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [Tooltip("Optional placeholder visual for the attack.")]
        [SerializeField] private AttackShape attackShape;

        private float cooldownTimer;
        private Transform mount;
        private Rigidbody2D ownerBody;
        private float aimAngle;
        private Action<IDamageable> hitHandler;

        public WeaponData Data { get; private set; }
        public int Level { get; private set; }

        protected PlayerStats Stats { get; private set; }
        protected AttackShape Shape => attackShape;
        /// <summary>The weapon mount at the Reaper's hands, the center of the slot ring (used by auras).</summary>
        protected Vector2 OwnerPosition => mount.position;
        /// <summary>The weapon's own slot: origin of target search, swings, strikes and projectiles.</summary>
        protected Vector2 AttackOrigin => transform.position;
        protected float Range => Data.Range * Stats.GetMultiplier(StatType.Range);
        protected float Cooldown => Data.GetCooldown(Level) / Stats.GetMultiplier(StatType.AttackSpeed);
        /// <summary>False for weapons that attack without a target (auras).</summary>
        protected virtual bool NeedsTarget => true;
        /// <summary>False for weapons that should not turn (e.g. a hanging lamp).</summary>
        protected virtual bool Aims => true;

        public void Initialize(WeaponData data, int level, PlayerStats stats, Transform weaponMount)
        {
            mount = weaponMount;
            ownerBody = stats.GetComponent<Rigidbody2D>();
            Data = data;
            Level = Mathf.Clamp(level, 1, WeaponData.MaxLevel);
            Stats = stats;
            hitHandler = DealDamage;
        }

        private void Update()
        {
            if (Data == null) return;

            cooldownTimer -= Time.deltaTime;

            Target target = default;
            bool hasTarget = (NeedsTarget || Aims) &&
                             Targeting.TryFindNearest(AttackOrigin, Range, Layers.EnemyMask, out target);
            if (Aims) TurnTowards(hasTarget ? target.Position - AttackOrigin : ownerBody.linearVelocity);

            if (cooldownTimer > 0f || NeedsTarget && !hasTarget) return;

            if (Aims && hasTarget) SetAim(target.Position - AttackOrigin); // face the target exactly when striking
            Attack(target);
            GameEvents.RaiseWeaponAttacked(Data.AttackSound);
            cooldownTimer = Cooldown;
        }

        // Turns smoothly towards a direction; a zero direction keeps the current aim.
        private void TurnTowards(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            float target = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            ApplyAim(Mathf.MoveTowardsAngle(aimAngle, target, Stats.Data.WeaponTurnSpeed * Time.deltaTime));
        }

        private void SetAim(Vector2 direction) => ApplyAim(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        // Rotates the weapon; mirrored vertically when pointing left so the art never hangs upside down.
        private void ApplyAim(float angle)
        {
            aimAngle = angle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            Vector3 scale = transform.localScale;
            scale.y = Mathf.Abs(scale.y) * (Mathf.Cos(angle * Mathf.Deg2Rad) < 0f ? -1f : 1f);
            transform.localScale = scale;
        }

        /// <summary>Performs one attack. target is default for weapons with NeedsTarget = false.</summary>
        protected abstract void Attack(Target target);

        protected Vector2 DirectionFromOrigin(Target target) => (target.Position - AttackOrigin).normalized;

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
