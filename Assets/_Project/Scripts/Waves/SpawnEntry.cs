using System;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Waves
{
    /// <summary>A soul type and its relative spawn weight inside a wave.</summary>
    [Serializable]
    public struct SpawnEntry
    {
        [SerializeField] private EnemyData soul;
        [SerializeField, Min(0f)] private float weight;

        public EnemyData Soul => soul;
        public float Weight => weight;
    }
}
