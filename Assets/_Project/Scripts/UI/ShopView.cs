using ReaperAndSouls.Core;
using ReaperAndSouls.Currency;
using ReaperAndSouls.Player;
using ReaperAndSouls.Shop;
using ReaperAndSouls.Weapons;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>Shop screen: offer cards with buy and lock, reroll, potion, owned weapons with sell, and stats.</summary>
    [DefaultExecutionOrder(100)]
    public class ShopView : UIView
    {
        [SerializeField] private ShopManager shop;
        [SerializeField] private CurrencyWallet wallet;
        [SerializeField] private PlayerWeapons weapons;
        [SerializeField] private PlayerStats stats;

        private Label title;
        private Label wispsLabel;
        private VisualElement offers;
        private VisualElement weaponList;
        private Label statsLabel;
        private Button rerollButton;
        private Button potionButton;
        private Button continueButton;

        private void OnEnable()
        {
            title = Find<Label>("shop-title");
            wispsLabel = Find<Label>("shop-wisps");
            offers = Find<VisualElement>("offers");
            weaponList = Find<VisualElement>("weapons");
            statsLabel = Find<Label>("stats");
            rerollButton = BindButton("reroll-button", () => shop.TryReroll());
            potionButton = BindButton("potion-button", () => shop.TryBuyPotion());
            continueButton = BindButton("continue-button", shop.Continue);
            Hide();

            shop.Changed += Refresh;
            GameEvents.CurrencyChanged += OnCurrencyChanged;
        }

        private void OnDisable()
        {
            shop.Changed -= Refresh;
            GameEvents.CurrencyChanged -= OnCurrencyChanged;
        }

        private void OnCurrencyChanged(int total)
        {
            if (shop.IsOpen) Refresh();
        }

        private void Refresh()
        {
            if (!shop.IsOpen)
            {
                Hide();
                return;
            }

            bool wasHidden = !IsVisible;
            title.text = $"SHOP - NEXT WAVE {shop.Wave}";
            wispsLabel.text = wallet.Amount.ToString();
            rerollButton.text = $"Reroll ({shop.RerollCost})";
            rerollButton.SetEnabled(wallet.Amount >= shop.RerollCost);
            potionButton.text = $"Healing Potion +50% ({shop.PotionPrice})";
            potionButton.SetEnabled(wallet.Amount >= shop.PotionPrice);

            offers.Clear();
            foreach (ShopOffer offer in shop.Offers) offers.Add(CreateCard(offer));

            weaponList.Clear();
            foreach (WeaponBase weapon in weapons.Weapons) weaponList.Add(CreateWeaponRow(weapon));

            statsLabel.text = DescribeStats();
            if (wasHidden) Show(continueButton);
        }

        private VisualElement CreateCard(ShopOffer offer)
        {
            var card = new VisualElement();
            card.AddToClassList("card");
            card.EnableInClassList("locked", offer.IsLocked);
            card.EnableInClassList("sold", offer.IsSold);

            var header = new VisualElement();
            header.AddToClassList("card-header");
            if (!offer.IsSold && offer.Icon != null) header.Add(CreateIcon(offer.Icon, false));
            header.Add(CreateLabel(offer.IsSold ? "SOLD" : offer.Name, "card-name"));
            card.Add(header);
            card.Add(CreateLabel(offer.IsWeapon ? "Weapon" : "Item", "card-type"));
            card.Add(CreateLabel(offer.IsSold ? "" : offer.Description, "card-desc"));
            var price = new VisualElement();
            price.AddToClassList("icon-row");
            if (!offer.IsSold)
            {
                price.Add(CreateIcon(null, true, "icon-wisp"));
                price.Add(CreateLabel(shop.GetPrice(offer).ToString(), "card-price"));
            }
            card.Add(price);

            var buttons = new VisualElement();
            buttons.AddToClassList("card-buttons");
            Button buy = CreateButton("Buy", () => shop.TryBuy(offer));
            buy.SetEnabled(shop.CanBuy(offer));
            Button lockButton = CreateButton(offer.IsLocked ? "Unlock" : "Lock", () => shop.ToggleLock(offer));
            lockButton.SetEnabled(!offer.IsSold);
            buttons.Add(buy);
            buttons.Add(lockButton);
            card.Add(buttons);
            return card;
        }

        private VisualElement CreateWeaponRow(WeaponBase weapon)
        {
            var row = new VisualElement();
            row.AddToClassList("weapon-row");
            if (weapon.Data.Icon != null) row.Add(CreateIcon(weapon.Data.Icon, true));
            row.Add(CreateLabel($"{weapon.Data.DisplayName} {WeaponData.LevelName(weapon.Level)}", "weapon-name"));
            row.Add(CreateButton($"Sell ({shop.GetSellPrice(weapon)})", () => shop.Sell(weapon)));
            return row;
        }

        private string DescribeStats()
        {
            var text = new System.Text.StringBuilder();
            foreach (StatType stat in System.Enum.GetValues(typeof(StatType)))
                text.Append($"{stat.DisplayName()}: {stats.Get(stat):0.##}{(stat.IsPercent() ? "%" : "")}    ");
            return text.ToString();
        }

        private static Label CreateLabel(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        /// <summary>Pixel icon: from a sprite, or from a USS class such as icon-wisp.</summary>
        private static VisualElement CreateIcon(Sprite sprite, bool small, string className = null)
        {
            var icon = new VisualElement();
            icon.AddToClassList("icon");
            icon.EnableInClassList("small", small);
            if (className != null) icon.AddToClassList(className);
            if (sprite != null) icon.style.backgroundImage = new StyleBackground(sprite);
            return icon;
        }

        private static Button CreateButton(string text, System.Action onClick)
        {
            var button = new Button(WithClickSound(onClick)) { text = text };
            button.AddToClassList("button");
            button.AddToClassList("small");
            return button;
        }
    }
}
