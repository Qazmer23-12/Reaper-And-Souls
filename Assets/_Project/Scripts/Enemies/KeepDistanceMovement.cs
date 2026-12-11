using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Stays around keepDistance from the player: approaches when far, backs off when close.</summary>
    public class KeepDistanceMovement : SoulMovement
    {
        protected override Vector2 GetDirection(Vector2 toPlayer)
        {
            float distance = toPlayer.magnitude;
            if (distance > Soul.Data.KeepDistance + Soul.Data.DistanceTolerance) return toPlayer.normalized;
            if (distance < Soul.Data.KeepDistance - Soul.Data.DistanceTolerance) return -toPlayer.normalized;
            return Vector2.zero;
        }
    }
}
