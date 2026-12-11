using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Damages the player while touching it.</summary>
    public class ContactDamage : SoulAttack
    {
        protected override bool TryAttack()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, Soul.Radius, Layers.PlayerMask);
            if (hit == null || !hit.TryGetComponent(out IDamageable player) || !player.IsAlive) return false;

            player.TakeDamage(Soul.Damage, false);
            return true;
        }
    }
}
