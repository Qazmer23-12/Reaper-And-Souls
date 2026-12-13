using System;
using System.Collections.Generic;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Shop
{
    /// <summary>What the shop sells and all of its price formulas.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Shop Data", fileName = "ShopData")]
    public class ShopData : ScriptableObject
    {
        [Header("Offers")]
        [SerializeField, Min(1)] private int offerCount = 4;
        [SerializeField] private List<ShopItemData> items = new();
        [SerializeField] private List<WeaponData> weapons = new();
        [Tooltip("Chance that an offer is a weapon instead of an item.")]
        [SerializeField, Range(0f, 1f)] private float weaponOfferChance = 0.35f;
        [Tooltip("From fromWave on, a weapon offer rolls chance to come at this level; the highest successful level wins.")]
        [SerializeField] private List<WeaponLevelChance> weaponLevelChances = new()
        {
            new WeaponLevelChance { fromWave = 6, level = 2, chance = 0.3f },
            new WeaponLevelChance { fromWave = 12, level = 3, chance = 0.2f }
        };

        [Header("Prices")]
        [Tooltip("Price growth per wave: 0.1 = +10% of the base price per wave.")]
        [SerializeField, Min(0f)] private float priceGrowthPerWave = 0.1f;
        [Tooltip("Share of the current price returned when selling a weapon.")]
        [SerializeField, Range(0f, 1f)] private float sellFraction = 0.5f;

        [Header("Reroll")]
        [SerializeField, Min(0)] private int rerollBaseCost = 2;
        [SerializeField, Min(0f)] private float rerollCostPerWave = 0.5f;
        [Tooltip("Extra cost for each reroll in the same shop visit.")]
        [SerializeField, Min(0)] private int rerollCostIncrease = 1;

        [Header("Healing potion")]
        [SerializeField, Min(0)] private int potionBasePrice = 5;
        [SerializeField, Min(0f)] private float potionPricePerWave = 1f;
        [SerializeField, Range(0f, 1f)] private float potionHealFraction = 0.5f;

        public int OfferCount => offerCount;
        public float PotionHealFraction => potionHealFraction;

        public int GetPrice(int basePrice, int wave) =>
            Mathf.RoundToInt(basePrice * (1f + priceGrowthPerWave * (wave - 1)));

        public int GetSellPrice(int basePrice, int wave) => Mathf.RoundToInt(GetPrice(basePrice, wave) * sellFraction);

        public int GetRerollCost(int wave, int rerollsThisVisit) =>
            Mathf.RoundToInt(rerollBaseCost + rerollCostPerWave * (wave - 1)) + rerollCostIncrease * rerollsThisVisit;

        public int GetPotionPrice(int wave) => Mathf.RoundToInt(potionBasePrice + potionPricePerWave * (wave - 1));

        /// <summary>A new random offer for the given wave: a weapon (level by weaponLevelChances) or an item.</summary>
        public ShopOffer CreateRandomOffer(int wave)
        {
            bool weapon = weapons.Count > 0 && (items.Count == 0 || UnityEngine.Random.value < weaponOfferChance);
            return weapon
                ? new ShopOffer(weapons[UnityEngine.Random.Range(0, weapons.Count)], RollWeaponLevel(wave))
                : new ShopOffer(items[UnityEngine.Random.Range(0, items.Count)]);
        }

        // The highest level whose wave is reached and whose chance succeeds; level I otherwise.
        private int RollWeaponLevel(int wave)
        {
            int level = 1;
            foreach (WeaponLevelChance entry in weaponLevelChances)
            {
                if (wave < entry.fromWave || entry.level <= level || UnityEngine.Random.value >= entry.chance) continue;
                level = Mathf.Min(entry.level, WeaponData.MaxLevel);
            }
            return level;
        }

        [Serializable]
        private struct WeaponLevelChance
        {
            [Min(1)] public int fromWave;
            [Range(1, WeaponData.MaxLevel)] public int level;
            [Range(0f, 1f)] public float chance;
        }
    }
}
