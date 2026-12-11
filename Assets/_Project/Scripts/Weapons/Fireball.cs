using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Homing fireball that explodes on the first enemy it touches.</summary>
    public class Fireball : WeaponBase
    {
        protected override void Attack(Target target) =>
            LaunchProjectile(target.Position - (Vector2)transform.position, target, null, OnExplode);

        private void OnExplode(Vector2 center)
        {
            if (Shape != null) Shape.DrawCircle(center, Data.AreaRadius);
        }
    }
}
