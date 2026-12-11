using System;
using UnityEngine;

namespace ReaperAndSouls.Player
{
    /// <summary>A single stat change, e.g. +10 AttackSpeed (percent) or +5 MaxHealth.</summary>
    [Serializable]
    public struct StatModifier
    {
        [SerializeField] private StatType stat;
        [SerializeField] private float value;

        public StatType Stat => stat;
        public float Value => value;

        /// <summary>Readable text such as "+10% Attack Speed" or "-2 Armor".</summary>
        public string Describe() => $"{(value >= 0f ? "+" : "")}{value:0.##}{(stat.IsPercent() ? "%" : "")} {stat.DisplayName()}";

        public StatModifier(StatType stat, float value)
        {
            this.stat = stat;
            this.value = value;
        }
    }
}
