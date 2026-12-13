using System.Collections.Generic;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Phases and the numbers of the boss-only attacks of the Possessed Reaper.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Boss Data", fileName = "BossData")]
    public class BossData : ScriptableObject
    {
        [Tooltip("Ordered from the first phase; startsAtHealth must decrease.")]
        [SerializeField] private List<BossPhase> phases = new();

        [Header("Scythe sweep")]
        [SerializeField, Min(0.1f)] private float sweepCooldown = 3.5f;
        [SerializeField, Min(0f)] private float sweepRange = 4f;
        [SerializeField, Range(0f, 360f)] private float sweepArc = 140f;
        [Tooltip("Seconds the hit zone is shown before the swing lands.")]
        [SerializeField, Min(0f)] private float sweepWarningTime = 0.8f;
        [Tooltip("Sweep damage = soul damage x this value.")]
        [SerializeField, Min(0f)] private float sweepDamageMultiplier = 2f;
        [Tooltip("Seconds from the start of the Swing animation to its strike frame, so the strike lands with the hit.")]
        [SerializeField, Min(0f)] private float sweepAnimationLead = 0.22f;
        [Tooltip("Swings in one attack; each one after the first re-aims at the player.")]
        [SerializeField, Min(1)] private int sweepStrikes = 2;
        [Tooltip("Pause between a hit and the warning of the next swing.")]
        [SerializeField, Min(0f)] private float sweepFollowUpDelay = 0.35f;
        [Tooltip("Warning time of the swings after the first.")]
        [SerializeField, Min(0f)] private float sweepFollowUpWarningTime = 0.55f;

        [Header("Summon")]
        [Tooltip("Each summoned soul is a random entry of this list.")]
        [SerializeField] private List<EnemyData> summonSouls = new();
        [SerializeField, Min(0)] private int summonMin = 4;
        [SerializeField, Min(0)] private int summonMax = 6;
        [SerializeField, Min(0.1f)] private float summonCooldown = 8f;
        [Tooltip("Health multiplier of summoned souls (the boss's own multiplier is not applied); damage uses the boss's.")]
        [SerializeField, Min(0.1f)] private float summonHealthMultiplier = 1f;

        [Header("Dash")]
        [SerializeField, Min(0.1f)] private float dashCooldown = 3f;
        [Tooltip("Seconds the red warning line is shown before the dash.")]
        [SerializeField, Min(0f)] private float dashWarningTime = 0.6f;
        [SerializeField, Min(0.1f)] private float dashSpeed = 14f;
        [SerializeField, Min(0f)] private float dashDistance = 8f;

        [Header("Decoy copies")]
        [SerializeField] private EnemyData decoySoul;
        [SerializeField, Min(0)] private int decoyCount = 3;
        [Tooltip("Distance of the copies from the boss, in units.")]
        [SerializeField, Min(0f)] private float decoySpread = 2.5f;
        [SerializeField, Min(0.1f)] private float decoyCooldown = 9f;

        [Header("Rage")]
        [Tooltip("Rage starts when health drops to this fraction.")]
        [SerializeField, Range(0f, 1f)] private float rageBelowHealth = 0.15f;
        [Tooltip("Percent bonus to attack speed (all attack cooldowns tick faster).")]
        [SerializeField, Min(0f)] private float rageAttackSpeedBonus = 30f;
        [Tooltip("Percent bonus to move speed.")]
        [SerializeField, Min(0f)] private float rageMoveSpeedBonus = 30f;

        [Header("Victory burst")]
        [SerializeField, Min(0)] private int burstCount = 40;
        [SerializeField, Min(0f)] private float burstSpeedMin = 3f;
        [SerializeField, Min(0f)] private float burstSpeedMax = 9f;
        [SerializeField, Min(0.1f)] private float burstLifetime = 1.5f;
        [Tooltip("The freed souls take these colors.")]
        [SerializeField] private List<EnemyData> burstSouls = new();

        public IReadOnlyList<BossPhase> Phases => phases;
        public float SweepCooldown => sweepCooldown;
        public float SweepRange => sweepRange;
        public float SweepArc => sweepArc;
        public float SweepWarningTime => sweepWarningTime;
        public float SweepDamageMultiplier => sweepDamageMultiplier;
        public float SweepAnimationLead => sweepAnimationLead;
        public int SweepStrikes => sweepStrikes;
        public float SweepFollowUpDelay => sweepFollowUpDelay;
        public float SweepFollowUpWarningTime => sweepFollowUpWarningTime;
        public IReadOnlyList<EnemyData> SummonSouls => summonSouls;
        public int SummonMin => summonMin;
        public int SummonMax => summonMax;
        public float SummonCooldown => summonCooldown;
        public float SummonHealthMultiplier => summonHealthMultiplier;
        public float DashCooldown => dashCooldown;
        public float DashWarningTime => dashWarningTime;
        public float DashSpeed => dashSpeed;
        public float DashDistance => dashDistance;
        public EnemyData DecoySoul => decoySoul;
        public int DecoyCount => decoyCount;
        public float DecoySpread => decoySpread;
        public float DecoyCooldown => decoyCooldown;
        public float RageBelowHealth => rageBelowHealth;
        public float RageAttackSpeedMultiplier => 1f + rageAttackSpeedBonus / 100f;
        public float RageMoveSpeedMultiplier => 1f + rageMoveSpeedBonus / 100f;
        public int BurstCount => burstCount;
        public float BurstSpeedMin => burstSpeedMin;
        public float BurstSpeedMax => burstSpeedMax;
        public float BurstLifetime => burstLifetime;
        public IReadOnlyList<EnemyData> BurstSouls => burstSouls;

        /// <summary>Index of the last phase whose threshold the health fraction has reached.</summary>
        public int GetPhaseIndex(float healthFraction)
        {
            int index = 0;
            for (int i = 0; i < phases.Count; i++)
                if (healthFraction <= phases[i].StartsAtHealth) index = i;
            return index;
        }
    }
}
