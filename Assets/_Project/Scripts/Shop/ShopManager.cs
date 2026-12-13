using System;
using System.Collections.Generic;
using ReaperAndSouls.Core;
using ReaperAndSouls.Currency;
using ReaperAndSouls.Player;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.Shop
{
    /// <summary>
    /// Shop between waves: random offers, buying, locking, rerolling, selling weapons and the healing potion.
    /// Opens on IntermissionStarted, pauses the game while open and raises IntermissionEnded on Continue().
    /// </summary>
    public class ShopManager : MonoBehaviour
    {
        [SerializeField] private ShopData data;
        [SerializeField] private CurrencyWallet wallet;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private PlayerWeapons playerWeapons;
        [SerializeField] private Health playerHealth;

        private readonly List<ShopOffer> offers = new();
        private int rerollCount;

        /// <summary>Raised after anything in the shop changes (for the UI).</summary>
        public event Action Changed;

        public bool IsOpen { get; private set; }
        /// <summary>Number of the upcoming wave; prices depend on it.</summary>
        public int Wave { get; private set; }
        public IReadOnlyList<ShopOffer> Offers => offers;
        public int RerollCost => data.GetRerollCost(Wave, rerollCount);
        public int PotionPrice => data.GetPotionPrice(Wave);

        public int GetPrice(ShopOffer offer) => data.GetPrice(offer.BasePrice, Wave);

        public int GetSellPrice(WeaponBase weapon) => data.GetSellPrice(weapon.Data.BasePrice * weapon.Level, Wave);

        private void OnEnable() => GameEvents.IntermissionStarted += Open;

        private void OnDisable()
        {
            GameEvents.IntermissionStarted -= Open;
            if (IsOpen) Time.timeScale = 1f;
        }

        private void Open(int completedWave)
        {
            Wave = completedWave + 1;
            rerollCount = 0;
            RollOffers();
            IsOpen = true;
            Time.timeScale = 0f; // the arena is frozen while shopping
            Changed?.Invoke();
        }

        /// <summary>Closes the shop and lets the next wave start.</summary>
        public void Continue()
        {
            if (!IsOpen) return;
            IsOpen = false;
            Time.timeScale = 1f;
            Changed?.Invoke();
            GameEvents.RaiseIntermissionEnded();
        }

        public bool CanBuy(ShopOffer offer) =>
            IsOpen && !offer.IsSold && wallet.Amount >= GetPrice(offer) &&
            (!offer.IsWeapon || playerWeapons.CanAdd(offer.Weapon, offer.Level));

        public bool TryBuy(ShopOffer offer)
        {
            if (!CanBuy(offer) || !wallet.TrySpend(GetPrice(offer))) return false;

            if (offer.IsWeapon)
                playerWeapons.TryAddOrMerge(offer.Weapon, offer.Level);
            else
                foreach (StatModifier modifier in offer.Item.Modifiers) playerStats.AddModifier(modifier);

            offer.MarkSold();
            Changed?.Invoke();
            GameEvents.RaisePurchased();
            return true;
        }

        public void ToggleLock(ShopOffer offer)
        {
            if (offer.IsSold) return;
            offer.IsLocked = !offer.IsLocked;
            Changed?.Invoke();
        }

        public bool TryReroll()
        {
            if (!IsOpen || !wallet.TrySpend(RerollCost)) return false;
            rerollCount++;
            RollOffers();
            Changed?.Invoke();
            GameEvents.RaiseShopRerolled();
            return true;
        }

        public bool TryBuyPotion()
        {
            if (!IsOpen || playerHealth.Current >= playerHealth.Max || !wallet.TrySpend(PotionPrice)) return false;
            playerHealth.HealFraction(data.PotionHealFraction);
            Changed?.Invoke();
            GameEvents.RaisePurchased();
            return true;
        }

        public void Sell(WeaponBase weapon)
        {
            if (!IsOpen) return;
            wallet.Add(GetSellPrice(weapon));
            playerWeapons.Remove(weapon);
            Changed?.Invoke();
        }

        // Locked offers that were not bought stay; every other slot gets a new random offer.
        private void RollOffers()
        {
            for (int i = 0; i < data.OfferCount; i++)
            {
                if (i < offers.Count && offers[i].IsLocked && !offers[i].IsSold) continue;

                ShopOffer offer = data.CreateRandomOffer(Wave);
                if (i < offers.Count) offers[i] = offer;
                else offers.Add(offer);
            }
        }
    }
}
