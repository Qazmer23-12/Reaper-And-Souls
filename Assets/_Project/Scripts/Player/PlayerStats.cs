using System;
using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Player
{
    /// <summary>Player stats: base values from PlayerData plus modifiers from the shop.</summary>
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private PlayerData data;

        private readonly Dictionary<StatType, float> modifiers = new();

        public event Action Changed;

        public PlayerData Data => data;
        public float MoveSpeed => data.BaseMoveSpeed * GetMultiplier(StatType.MoveSpeed);

        private void OnEnable() => PlayerLocator.Register(transform);

        private void OnDisable() => PlayerLocator.Unregister(transform);

        public float Get(StatType stat)
        {
            modifiers.TryGetValue(stat, out float bonus);
            return data.GetBase(stat) + bonus;
        }

        /// <summary>Multiplier for a percent stat: +20 becomes 1.2. Never below zero.</summary>
        public float GetMultiplier(StatType stat) => Mathf.Max(0f, 1f + Get(stat) / 100f);

        public void AddModifier(StatModifier modifier)
        {
            modifiers.TryGetValue(modifier.Stat, out float current);
            modifiers[modifier.Stat] = current + modifier.Value;
            Changed?.Invoke();
        }
    }
}
