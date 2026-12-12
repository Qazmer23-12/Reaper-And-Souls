using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>
    /// All numbers of one weapon. Sections that a weapon does not use are ignored
    /// (e.g. the lamp has no projectile, the long scythe has no stun).
    /// </summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Weapon Data", fileName = "WeaponData")]
    public class WeaponData : ScriptableObject
    {
        public const int MaxLevel = 4;

        [Header("General")]
        [SerializeField] private string displayName = "Weapon";
        [SerializeField] private Sprite icon;
        [SerializeField] private WeaponBase prefab;
        [Tooltip("Shop price of level I on wave 1; higher levels cost basePrice x level.")]
        [SerializeField, Min(0)] private int basePrice = 15;

        [Tooltip("Played on every attack. For auras (lamp) usually left empty: they attack every tick.")]
        [SerializeField] private SoundEffect attackSound = new();

        [Header("Stats (level I)")]
        [SerializeField, Min(0f)] private float damage = 10f;
        [Tooltip("Seconds between attacks. For auras: seconds between damage ticks.")]
        [SerializeField, Min(0.05f)] private float cooldown = 1f;
        [Tooltip("Attack range in units.")]
        [SerializeField, Min(0f)] private float range = 3f;

        [Header("Levels")]
        [Tooltip("Damage bonus per level above I: 0.5 = +50% per level.")]
        [SerializeField, Min(0f)] private float damageGrowthPerLevel = 0.5f;
        [Tooltip("Cooldown reduction per level above I: 0.1 = -10% per level (compounding).")]
        [SerializeField, Range(0f, 0.9f)] private float cooldownReductionPerLevel = 0.1f;

        [Header("Projectile")]
        [SerializeField] private Projectile projectile;
        [SerializeField, Min(0f)] private float projectileSpeed = 10f;
        [Tooltip("How far a projectile flies, as a multiple of the weapon range.")]
        [SerializeField, Min(0.1f)] private float projectileDistanceFactor = 1f;
        [Tooltip("Extra enemies a projectile passes through. -1 = unlimited.")]
        [SerializeField, Min(-1)] private int pierce;

        [Header("Area")]
        [Tooltip("Melee swing arc in degrees.")]
        [SerializeField, Range(0f, 360f)] private float arcAngle = 120f;
        [Tooltip("Explosion radius in units. 0 = no explosion.")]
        [SerializeField, Min(0f)] private float areaRadius;
        [Tooltip("Width of line attacks in units.")]
        [SerializeField, Min(0f)] private float lineWidth = 0.6f;

        [Header("Status effects")]
        [SerializeField, Min(0f)] private float stunDuration;
        [SerializeField, Range(0f, 100f)] private float slowPercent;
        [SerializeField, Min(0f)] private float slowDuration;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public WeaponBase Prefab => prefab;
        public int BasePrice => basePrice;
        public SoundEffect AttackSound => attackSound;
        public float Range => range;
        public Projectile Projectile => projectile;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileDistanceFactor => projectileDistanceFactor;
        public int Pierce => pierce;
        public float ArcAngle => arcAngle;
        public float AreaRadius => areaRadius;
        public float LineWidth => lineWidth;
        public float StunDuration => stunDuration;
        public float SlowPercent => slowPercent;
        public float SlowDuration => slowDuration;

        public float GetDamage(int level) => damage * (1f + damageGrowthPerLevel * (level - 1));

        /// <summary>Roman numeral of a level: 1 -> "I".</summary>
        public static string LevelName(int level) => level switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", _ => level.ToString() };

        public float GetCooldown(int level) => cooldown * Mathf.Pow(1f - cooldownReductionPerLevel, level - 1);
    }
}
