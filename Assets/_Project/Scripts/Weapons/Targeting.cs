using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Physics queries that find living damageables on the given layers (see Layers).</summary>
    public static class Targeting
    {
        private static readonly List<Collider2D> colliders = new();
        private static readonly List<Target> nearestBuffer = new();

        private static ContactFilter2D Filter(int layerMask) => new()
        {
            useLayerMask = true,
            layerMask = layerMask,
            useTriggers = true
        };

        /// <summary>Fills results with living damageables inside the circle.</summary>
        public static void FindInCircle(Vector2 center, float radius, int layerMask, List<Target> results)
        {
            Physics2D.OverlapCircle(center, radius, Filter(layerMask), colliders);
            Collect(results);
        }

        /// <summary>Fills results with living damageables inside a rotated box.</summary>
        public static void FindInBox(Vector2 center, Vector2 size, float angle, int layerMask, List<Target> results)
        {
            Physics2D.OverlapBox(center, size, angle, Filter(layerMask), colliders);
            Collect(results);
        }

        public static bool TryFindNearest(Vector2 center, float radius, int layerMask, out Target nearest)
        {
            FindInCircle(center, radius, layerMask, nearestBuffer);
            nearest = default;
            float bestDistance = float.MaxValue;
            foreach (Target target in nearestBuffer)
            {
                float distance = (target.Position - center).sqrMagnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                nearest = target;
            }
            return nearest.IsValid;
        }

        private static void Collect(List<Target> results)
        {
            results.Clear();
            foreach (Collider2D collider in colliders)
            {
                if (!collider.TryGetComponent(out IDamageable damageable) || !damageable.IsAlive) continue;
                results.Add(new Target(damageable, collider.transform));
            }
        }
    }
}
