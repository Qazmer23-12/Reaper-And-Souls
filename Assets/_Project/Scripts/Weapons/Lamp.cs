using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Constant aura around the player: damages and slows enemies every tick. Its light matches the aura range.</summary>
    public class Lamp : WeaponBase
    {
        [Tooltip("Optional Light 2D that follows the player; its outer radius equals the aura range.")]
        [SerializeField] private Light2D auraLight;
        [Tooltip("Inner (full brightness) radius as a share of the outer radius.")]
        [SerializeField, Range(0f, 1f)] private float innerRadiusShare = 0.4f;

        private readonly List<Target> targets = new();

        protected override bool NeedsTarget => false;

        protected override void Attack(Target target)
        {
            Targeting.FindInCircle(OwnerPosition, Range, Layers.EnemyMask, targets);
            foreach (Target enemy in targets)
            {
                DealDamage(enemy.Damageable);
                ApplySlow(enemy, Data.SlowPercent, Data.SlowDuration);
            }
        }

        private void LateUpdate()
        {
            if (Data == null) return;
            if (Shape != null) Shape.DrawCircle(OwnerPosition, Range);
            if (auraLight == null) return;

            auraLight.transform.position = OwnerPosition;
            auraLight.pointLightOuterRadius = Range;
            auraLight.pointLightInnerRadius = Range * innerRadiusShare;
        }
    }
}
