using System.Collections.Generic;
using ReaperAndSouls.Core;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>
    /// Phase machine of the Possessed Reaper. Switches the soul data and the enabled attack components
    /// when health crosses the phase thresholds, enters rage at low health (faster attacks and movement);
    /// on death frees the souls and reports BossDefeated.
    /// </summary>
    [RequireComponent(typeof(Soul), typeof(Health))]
    public class BossController : MonoBehaviour
    {
        [SerializeField] private BossData data;
        [Tooltip("Index-matched with BossData phases: components enabled only in that phase.")]
        [SerializeField] private List<PhaseBehaviours> phaseBehaviours = new();
        [SerializeField] private SoulBurstParticle burstParticle;

        private Soul soul;
        private Health health;
        private int phaseIndex = -1;
        private bool raging;

        public BossData Data => data;

        private void Awake()
        {
            soul = GetComponent<Soul>();
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            phaseIndex = -1;
            raging = false;
            foreach (PhaseBehaviours phase in phaseBehaviours) phase.SetEnabled(false);
            health.Changed += OnHealthChanged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Changed -= OnHealthChanged;
            health.Died -= OnDied;
        }

        // Also fires from Soul.Initialize, which starts phase 1.
        private void OnHealthChanged(float current, float max)
        {
            GameEvents.RaiseBossHealthChanged(current, max);
            int target = data.GetPhaseIndex(current / max);
            if (target > phaseIndex) EnterPhase(target);
            if (!raging && current > 0f && current / max <= data.RageBelowHealth) EnterRage();
        }

        private void EnterRage()
        {
            raging = true;
            soul.AttackSpeedMultiplier = data.RageAttackSpeedMultiplier;
            soul.MoveSpeedMultiplier = data.RageMoveSpeedMultiplier;
        }

        private void EnterPhase(int index)
        {
            if (phaseIndex >= 0 && phaseIndex < phaseBehaviours.Count) phaseBehaviours[phaseIndex].SetEnabled(false);
            phaseIndex = index;
            if (index < phaseBehaviours.Count) phaseBehaviours[index].SetEnabled(true);

            soul.ChangeData(data.Phases[index].SoulData);
            GameEvents.RaiseBossPhaseChanged(index + 1);
        }

        private void OnDied()
        {
            Vector2 center = soul.Center;
            ReleaseSouls(center);
            GameEvents.RaiseBossDefeated(center);
        }

        // Victory effect: the captured souls burst out in all their colors.
        private void ReleaseSouls(Vector2 center)
        {
            if (burstParticle == null || data.BurstSouls.Count == 0) return;

            for (int i = 0; i < data.BurstCount; i++)
            {
                Color color = data.BurstSouls[Random.Range(0, data.BurstSouls.Count)].Color;
                Vector2 velocity = Random.insideUnitCircle.normalized * Random.Range(data.BurstSpeedMin, data.BurstSpeedMax);
                ObjectPools.Spawn(burstParticle, center, Quaternion.identity).Launch(color, velocity, data.BurstLifetime);
            }
        }
    }
}
