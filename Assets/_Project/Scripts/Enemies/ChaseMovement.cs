using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Flies straight at the player.</summary>
    public class ChaseMovement : SoulMovement
    {
        protected override Vector2 GetDirection(Vector2 toPlayer) => toPlayer.normalized;
    }
}
