using System.Collections.Generic;
using System.Linq;
using ReaperAndSouls.Player;
using UnityEngine;

namespace ReaperAndSouls.Shop
{
    /// <summary>A shop item that permanently changes player stats.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Shop Item Data", fileName = "ShopItem")]
    public class ShopItemData : ScriptableObject
    {
        [SerializeField] private string displayName = "Item";
        [SerializeField] private Sprite icon;
        [Tooltip("Price on wave 1; grows with the wave number (see ShopData).")]
        [SerializeField, Min(0)] private int basePrice = 10;
        [SerializeField] private List<StatModifier> modifiers = new();

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public int BasePrice => basePrice;
        public IReadOnlyList<StatModifier> Modifiers => modifiers;

        /// <summary>Text such as "+10% Attack Speed, -5% Speed".</summary>
        public string Describe() => string.Join(", ", modifiers.Select(m => m.Describe()));
    }
}
