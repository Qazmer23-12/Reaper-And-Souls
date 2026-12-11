using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>A damageable enemy found by Targeting, together with its transform.</summary>
    public readonly struct Target
    {
        public readonly IDamageable Damageable;
        public readonly Transform Transform;

        public Target(IDamageable damageable, Transform transform)
        {
            Damageable = damageable;
            Transform = transform;
        }

        public bool IsValid => Damageable != null && Transform != null && Damageable.IsAlive;
        public Vector2 Position => Transform.position;
    }
}
