using System;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Everything a Projectile needs for one flight.</summary>
    public struct ProjectileLaunch
    {
        public Vector2 Direction;
        public float Speed;
        public float MaxDistance;
        /// <summary>Extra enemies to pass through; -1 = unlimited.</summary>
        public int Pierce;
        /// <summary>Explosion radius on first hit; 0 = no explosion.</summary>
        public float AreaRadius;
        /// <summary>Layers the projectile can hit (Layers.EnemyMask or Layers.PlayerMask).</summary>
        public int TargetMask;
        /// <summary>If valid, the projectile steers towards this enemy.</summary>
        public Target HomingTarget;
        /// <summary>If set, the projectile flies back here after MaxDistance (boomerang).</summary>
        public Transform ReturnTo;
        public Action<IDamageable> OnHit;
        public Action<Vector2> OnExplode;
    }
}
