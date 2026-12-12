using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Straight line strike from the weapon's slot; hits and briefly stuns everything on the line.</summary>
    public class Chain : WeaponBase
    {
        [Tooltip("Optional tiled chain-link sprite shown along the strike line.")]
        [SerializeField] private SpriteLine chainLine;

        private readonly List<Target> targets = new();

        protected override void Attack(Target target)
        {
            Vector2 origin = AttackOrigin;
            Vector2 direction = DirectionFromOrigin(target);
            float length = Range;
            Vector2 end = origin + direction * length;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            Targeting.FindInBox((origin + end) * 0.5f, new Vector2(length, Data.LineWidth), angle,
                Layers.EnemyMask, targets);
            foreach (Target enemy in targets)
            {
                DealDamage(enemy.Damageable);
                ApplyStun(enemy, Data.StunDuration);
            }

            if (Shape != null) Shape.DrawLine(origin, end);
            if (chainLine != null) chainLine.Show(origin, end);
        }
    }
}
