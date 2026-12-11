using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Boomerang: flies towards the target, then returns to the weapon, piercing enemies.</summary>
    public class ThrowingScythe : WeaponBase
    {
        protected override void Attack(Target target) =>
            LaunchProjectile(target.Position - (Vector2)transform.position, default, transform);
    }
}
