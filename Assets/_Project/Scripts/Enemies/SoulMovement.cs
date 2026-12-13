using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Enemies
{
    /// <summary>Shared soul movement: speed from EnemyData, slowed or stopped by StatusEffects.</summary>
    [RequireComponent(typeof(Soul), typeof(Rigidbody2D), typeof(StatusEffects))]
    public abstract class SoulMovement : MonoBehaviour
    {
        private Rigidbody2D body;
        private StatusEffects status;

        protected Soul Soul { get; private set; }

        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            status = GetComponent<StatusEffects>();
            Soul = GetComponent<Soul>();
        }

        private void FixedUpdate()
        {
            if (Soul.Data == null || Soul.IsDying || !PlayerLocator.Exists)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 direction = GetDirection(PlayerLocator.Position - Soul.Center);
            body.linearVelocity = direction * (Soul.Data.MoveSpeed * Soul.MoveSpeedMultiplier * status.SpeedMultiplier);
        }

        private void OnDisable() => body.linearVelocity = Vector2.zero;

        /// <summary>Movement direction (length 0..1) given the vector from the soul to the player.</summary>
        protected abstract Vector2 GetDirection(Vector2 toPlayer);
    }
}
