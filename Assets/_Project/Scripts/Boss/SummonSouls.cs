using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Calls a group of souls around the boss, each of a random type from BossData.SummonSouls.</summary>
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
            if (boss.SummonSouls.Count == 0) return false;

            int count = Random.Range(boss.SummonMin, boss.SummonMax + 1);
            Vector2 center = Soul.Center;
            float distance = Soul.Radius + 0.5f;
            for (int i = 0; i < count; i++)
            {
                float angle = 360f * i / count * Mathf.Deg2Rad;
                Vector2 position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                EnemyData type = boss.SummonSouls[Random.Range(0, boss.SummonSouls.Count)];
                if (type != null) Soul.Spawn(type, position, boss.SummonHealthMultiplier, Soul.DamageMultiplier);
            }
            return true;
        }
    }
}
