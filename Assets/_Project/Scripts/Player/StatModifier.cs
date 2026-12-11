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

        public StatModifier(StatType stat, float value)
        {
            this.stat = stat;
            this.value = value;
        }
    }
}
