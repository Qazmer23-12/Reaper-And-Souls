using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Spawns copies of the boss around it; the copies are dimmer than the real one.</summary>
    [RequireComponent(typeof(BossController))]
    public class DecoyCopies : SoulAttack
    {
        private BossData boss;

        protected override float Cooldown => boss.DecoyCooldown;

        protected override void Awake()
        {
            base.Awake();
            boss = GetComponent<BossController>().Data;
        }

        protected override bool TryAttack()
        {
            if (boss.DecoySoul == null) return false;

            Vector2 center = transform.position;
            float startAngle = Random.value * 360f;
            for (int i = 0; i < boss.DecoyCount; i++)
            {
                float angle = (startAngle + 360f * i / boss.DecoyCount) * Mathf.Deg2Rad;
                Vector2 position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * boss.DecoySpread;
                Soul.Spawn(boss.DecoySoul, position, Soul.HealthMultiplier, Soul.DamageMultiplier);
            }
            return true;
        }
    }
}
