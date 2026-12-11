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

        public float BaseMoveSpeed => moveSpeed;
        public float ArmorScale => armorScale;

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
