using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>
    /// All numbers and the look of one soul type. Sections a soul does not use are ignored.
    /// Health and damage are multiplied by the wave's multipliers on spawn.
    /// </summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Enemy Data", fileName = "EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Header("General")]
        [SerializeField] private string displayName = "Soul";
        [Tooltip("Prefab variant of the base Soul prefab with this type's components.")]
        [SerializeField] private Soul prefab;
        [Tooltip("Tint of the white sprite. Alpha < 1 makes the soul semi-transparent.")]
        [SerializeField] private Color color = Color.white;
        [Tooltip("Intensity of the soul's Light 2D (its color is the soul color).")]
        [SerializeField, Min(0f)] private float glowIntensity = 1f;
        [Tooltip("Outer radius of the soul's Light 2D, in units.")]
        [SerializeField, Min(0f)] private float glowRadius = 2f;

        [Header("Stats")]
        [SerializeField, Min(1f)] private float maxHealth = 10f;
        [SerializeField, Min(0f)] private float moveSpeed = 2f;
        [Tooltip("Contact or projectile damage.")]
        [SerializeField, Min(0f)] private float damage = 3f;
        [Tooltip("Seconds between contact hits or shots.")]
        [SerializeField, Min(0.05f)] private float attackCooldown = 1f;
        [Tooltip("Currency wisps dropped on death.")]
        [SerializeField, Min(0)] private int currencyDrop = 1;

        [Header("Distance movement (Flee, Keep Distance)")]
        [Tooltip("Flee: runs away when the player is closer. Keep Distance: preferred distance.")]
        [SerializeField, Min(0f)] private float keepDistance = 5f;
        [Tooltip("Keep Distance: no movement while within keepDistance +- this value.")]
        [SerializeField, Min(0f)] private float distanceTolerance = 1f;
        [Tooltip("Flee: seconds between random direction changes while wandering.")]
        [SerializeField, Min(0.1f)] private float wanderInterval = 1.5f;

        [Header("Ranged attack")]
        [SerializeField, Min(0f)] private float attackRange = 7f;
        [SerializeField] private Projectile projectile;
        [SerializeField, Min(0f)] private float projectileSpeed = 6f;
        [Tooltip("How far a shot flies, in units.")]
        [SerializeField, Min(0f)] private float projectileRange = 9f;
        [SerializeField, Min(1)] private int projectilesPerShot = 1;
        [Tooltip("Fan angle in degrees when shooting several projectiles.")]
        [SerializeField, Range(0f, 360f)] private float spreadAngle;

        [Header("Split on death")]
        [SerializeField] private EnemyData splitInto;
        [SerializeField, Min(0)] private int splitCount = 3;

        [Header("Phase invulnerability")]
        [Tooltip("Seconds between invulnerable phases.")]
        [SerializeField, Min(0.1f)] private float phaseInterval = 4f;
        [SerializeField, Min(0f)] private float phaseDuration = 1.5f;

        public string DisplayName => displayName;
        public Soul Prefab => prefab;
        public Color Color => color;
        public float GlowIntensity => glowIntensity;
        public float GlowRadius => glowRadius;
        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float Damage => damage;
        public float AttackCooldown => attackCooldown;
        public int CurrencyDrop => currencyDrop;
        public float KeepDistance => keepDistance;
        public float DistanceTolerance => distanceTolerance;
        public float WanderInterval => wanderInterval;
        public float AttackRange => attackRange;
        public Projectile Projectile => projectile;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileRange => projectileRange;
        public int ProjectilesPerShot => projectilesPerShot;
        public float SpreadAngle => spreadAngle;
        public EnemyData SplitInto => splitInto;
        public int SplitCount => splitCount;
        public float PhaseInterval => phaseInterval;
        public float PhaseDuration => phaseDuration;
    }
}
