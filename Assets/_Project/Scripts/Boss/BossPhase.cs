using System;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>One boss phase: the soul data used in it and the health fraction at which it starts.</summary>
    [Serializable]
    public struct BossPhase
    {
        [Tooltip("Speed, color, damage, ranged and invulnerability settings for this phase.")]
        [SerializeField] private EnemyData soulData;
        [Tooltip("The phase starts when health drops to this fraction (1 = from the start).")]
        [SerializeField, Range(0f, 1f)] private float startsAtHealth;

        public EnemyData SoulData => soulData;
        public float StartsAtHealth => startsAtHealth;
    }
}
