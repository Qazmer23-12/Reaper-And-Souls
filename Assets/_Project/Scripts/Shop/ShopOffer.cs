using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Shop
{
    /// <summary>One slot in the shop: either an item or a weapon of some level.</summary>
    public class ShopOffer
    {
        public ShopItemData Item { get; }
        public WeaponData Weapon { get; }
        public int Level { get; }
        public bool IsLocked { get; set; }
        public bool IsSold { get; private set; }

        public ShopOffer(ShopItemData item) => Item = item;

        public ShopOffer(WeaponData weapon, int level)
        {
            Weapon = weapon;
            Level = level;
        }

        public bool IsWeapon => Weapon != null;
        public int BasePrice => IsWeapon ? Weapon.BasePrice * Level : Item.BasePrice;
        /// <summary>Card icon; null if the item has none.</summary>
        public Sprite Icon => IsWeapon ? Weapon.Icon : Item.Icon;
        public string Name => IsWeapon ? $"{Weapon.DisplayName} {WeaponData.LevelName(Level)}" : Item.DisplayName;
        public string Description => IsWeapon
            ? $"Weapon: {Weapon.GetDamage(Level):0.#} dmg, {Weapon.GetCooldown(Level):0.##}s, range {Weapon.Range:0.#}"
            : Item.Describe();

        public void MarkSold() => IsSold = true;
    }
}
