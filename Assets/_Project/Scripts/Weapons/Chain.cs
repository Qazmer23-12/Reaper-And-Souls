using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Straight line strike from the player; hits and briefly stuns everything on the line.</summary>
    public class Chain : WeaponBase
    {
        private readonly List<Target> targets = new();

        protected override void Attack(Target target)
        {
            Vector2 origin = OwnerPosition;
            Vector2 direction = DirectionFromOwner(target);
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
        }
    }
}
