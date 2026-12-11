using System.Collections.Generic;
using ReaperAndSouls.Core;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Constant aura around the player: damages and slows enemies every tick.</summary>
    public class Lamp : WeaponBase
    {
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
            if (Data != null && Shape != null) Shape.DrawCircle(OwnerPosition, Range);
        }
    }
}
