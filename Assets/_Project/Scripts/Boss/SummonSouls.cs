using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Calls a group of souls around the boss.</summary>
    [RequireComponent(typeof(BossController))]
    public class SummonSouls : SoulAttack
    {
        private BossData boss;

        protected override float Cooldown => boss.SummonCooldown;

        protected override void Awake()
        {
            base.Awake();
            boss = GetComponent<BossController>().Data;
        }

        protected override bool TryAttack()
        {
            if (boss.SummonSoul == null) return false;

            int count = Random.Range(boss.SummonMin, boss.SummonMax + 1);
            Vector2 center = transform.position;
            float distance = Soul.Radius + 0.5f;
            for (int i = 0; i < count; i++)
            {
                float angle = 360f * i / count * Mathf.Deg2Rad;
                Vector2 position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                Soul.Spawn(boss.SummonSoul, position, Soul.HealthMultiplier, Soul.DamageMultiplier);
            }
            return true;
        }
    }
}
