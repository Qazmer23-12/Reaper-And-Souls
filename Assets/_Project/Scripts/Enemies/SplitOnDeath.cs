using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>On death spawns splitCount souls of the splitInto type around itself, with the same wave multipliers.</summary>
    [RequireComponent(typeof(Soul), typeof(Health))]
    public class SplitOnDeath : MonoBehaviour
    {
        private Soul soul;
        private Health health;

        private void Awake()
        {
            soul = GetComponent<Soul>();
            health = GetComponent<Health>();
        }

        private void OnEnable() => health.Died += OnDied;

        private void OnDisable() => health.Died -= OnDied;

        private void OnDied()
        {
            EnemyData child = soul.Data.SplitInto;
            int count = soul.Data.SplitCount;
            if (child == null || count <= 0) return;

            Vector2 center = transform.position;
            for (int i = 0; i < count; i++)
            {
                float angle = 360f * i / count * Mathf.Deg2Rad;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * soul.Radius;
                Soul.Spawn(child, center + offset, soul.HealthMultiplier, soul.DamageMultiplier);
            }
        }
    }
}
