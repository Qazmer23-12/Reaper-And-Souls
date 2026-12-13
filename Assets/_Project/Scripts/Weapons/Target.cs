using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>A damageable enemy found by Targeting, together with its collider.</summary>
    public readonly struct Target
    {
        public readonly IDamageable Damageable;
        public readonly Collider2D Collider;

        public Target(IDamageable damageable, Collider2D collider)
        {
            Damageable = damageable;
            Collider = collider;
        }

        public bool IsValid => Damageable != null && Collider != null && Damageable.IsAlive;
        public Transform Transform => Collider.transform;
        /// <summary>Center of the collider, so weapons aim at the body even when the pivot is at the feet.</summary>
        public Vector2 Position => Collider.transform.TransformPoint(Collider.offset);
    }
}
