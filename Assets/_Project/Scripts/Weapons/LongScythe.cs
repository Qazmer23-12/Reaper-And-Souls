using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Wide melee swing from the weapon's slot: hits every enemy inside the arc.</summary>
    public class LongScythe : WeaponBase
    {
        private readonly List<Target> targets = new();

        protected override void Attack(Target target)
        {
            Vector2 origin = AttackOrigin;
            Vector2 direction = DirectionFromOrigin(target);
            float halfArc = Data.ArcAngle * 0.5f;

            Targeting.FindInCircle(origin, Range, Layers.EnemyMask, targets);
            foreach (Target enemy in targets)
            {
                if (Vector2.Angle(direction, enemy.Position - origin) <= halfArc)
                    DealDamage(enemy.Damageable);
            }

            if (Shape != null) Shape.DrawArc(origin, Range, direction, Data.ArcAngle);
        }
    }
}
