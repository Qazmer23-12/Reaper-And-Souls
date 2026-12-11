using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Runs away when the player is closer than keepDistance, otherwise wanders randomly.</summary>
    public class FleeMovement : SoulMovement
    {
        private Vector2 wanderDirection;
        private float wanderTimer;

        private void OnEnable() => wanderTimer = 0f;

        protected override Vector2 GetDirection(Vector2 toPlayer)
        {
            if (toPlayer.sqrMagnitude < Soul.Data.KeepDistance * Soul.Data.KeepDistance)
                return -toPlayer.normalized;

            wanderTimer -= Time.fixedDeltaTime;
            if (wanderTimer <= 0f)
            {
                wanderDirection = Random.insideUnitCircle.normalized;
                wanderTimer = Soul.Data.WanderInterval;
            }
            return wanderDirection;
        }
    }
}
