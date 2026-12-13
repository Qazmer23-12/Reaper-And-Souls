using System.Collections.Generic;
using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.DevTools
{
    /// <summary>
    /// Test helper: at start gives the player extra stats and fills the free weapon slots,
    /// so the boss can be tested without playing all waves. Works only in the editor and development builds.
    /// </summary>
    [DefaultExecutionOrder(100)] // after PlayerWeapons.Start has added the starting weapons
    public class DebugPlayerBoost : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerWeapons weapons;
        [SerializeField] private List<StatModifier> modifiers = new()
        {
            new StatModifier(StatType.MaxHealth, 170),
            new StatModifier(StatType.Damage, 300),
            new StatModifier(StatType.AttackSpeed, 60),
            new StatModifier(StatType.Armor, 15),
            new StatModifier(StatType.MoveSpeed, 20),
            new StatModifier(StatType.Regeneration, 2)
        };
        [Tooltip("Added in order while there are free weapon slots.")]
        [SerializeField] private List<WeaponData> extraWeapons = new();
        [SerializeField, Range(1, WeaponData.MaxLevel)] private int weaponLevel = WeaponData.MaxLevel;

        private void Start()
        {
            if (!Debug.isDebugBuild) return;

            foreach (StatModifier modifier in modifiers) stats.AddModifier(modifier);
            foreach (WeaponData weapon in extraWeapons) weapons.TryAdd(weapon, weaponLevel);
            stats.GetComponent<Health>().HealFraction(1f);
        }
    }
}
