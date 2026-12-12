using UnityEngine;

namespace ReaperAndSouls.Player
{
    /// <summary>Base player stats and formula constants.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Player Data", fileName = "PlayerData")]
    public class PlayerData : ScriptableObject
    {
        [Header("Base stats")]
        [SerializeField, Min(1f)] private float maxHealth = 30f;
        [Tooltip("Units per second before percent bonuses.")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField] private float armor;
        [Tooltip("Currency pickup radius in units.")]
        [SerializeField, Min(0f)] private float pickupRadius = 2f;
        [Tooltip("Health restored per second.")]
        [SerializeField, Min(0f)] private float regeneration;
        [Tooltip("Crit chance in percent.")]
        [SerializeField, Range(0f, 100f)] private float critChance = 5f;

        [Header("Formulas")]
        [Tooltip("Armor value at which incoming damage is halved.")]
        [SerializeField, Min(1f)] private float armorScale = 15f;
        [Tooltip("Damage multiplier of a critical hit.")]
        [SerializeField, Min(1f)] private float critMultiplier = 2f;
        [Tooltip("Fraction of max health restored at the end of each wave (0.3 = 30%).")]
        [SerializeField, Range(0f, 1f)] private float waveEndHealFraction = 0.3f;

        [Header("Weapons")]
        [SerializeField, Range(1, 6)] private int maxWeaponSlots = 6;
        [Tooltip("Height of the center of the weapon ring (middle of the Reaper's body) above the feet pivot, in units.")]
        [SerializeField, Min(0f)] private float weaponMountHeight = 0.7f;
        [Tooltip("Radius of the weapon slot ring around the mount, in units.")]
        [SerializeField, Min(0f)] private float weaponOrbitRadius = 1.4f;
        [Tooltip("Vertical squash of the slot ring: 1 = circle, lower values keep the top slot below the face.")]
        [SerializeField, Range(0f, 1f)] private float weaponOrbitVerticalScale = 1f;
        [Tooltip("Height of the idle up-down float of each weapon, in units.")]
        [SerializeField, Min(0f)] private float weaponBobAmplitude = 0.05f;
        [Tooltip("Speed of the float, in radians per second (3 = one cycle in about 2 seconds).")]
        [SerializeField, Min(0f)] private float weaponBobSpeed = 3f;
        [Tooltip("How fast weapons turn towards a target or the movement direction, in degrees per second.")]
        [SerializeField, Min(0f)] private float weaponTurnSpeed = 720f;

        public float BaseMoveSpeed => moveSpeed;
        public float ArmorScale => armorScale;
        public float CritMultiplier => critMultiplier;
        public float WaveEndHealFraction => waveEndHealFraction;
        public int MaxWeaponSlots => maxWeaponSlots;
        public float WeaponMountHeight => weaponMountHeight;
        public float WeaponOrbitRadius => weaponOrbitRadius;
        public float WeaponOrbitVerticalScale => weaponOrbitVerticalScale;
        public float WeaponBobAmplitude => weaponBobAmplitude;
        public float WeaponBobSpeed => weaponBobSpeed;
        public float WeaponTurnSpeed => weaponTurnSpeed;

        /// <summary>Base value of a stat; percent stats start at 0.</summary>
        public float GetBase(StatType stat) => stat switch
        {
            StatType.MaxHealth => maxHealth,
            StatType.Armor => armor,
            StatType.PickupRadius => pickupRadius,
            StatType.Regeneration => regeneration,
            StatType.CritChance => critChance,
            _ => 0f
        };
    }
}
