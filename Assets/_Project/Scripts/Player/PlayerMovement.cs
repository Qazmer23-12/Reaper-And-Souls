using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ReaperAndSouls.Player
{
    /// <summary>Top-down movement from the Move action. Stops when the player dies.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerStats), typeof(Health))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;

        private Rigidbody2D body;
        private PlayerStats stats;
        private Health health;
        private Vector2 input;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
            input = Vector2.zero;
            body.linearVelocity = Vector2.zero;
        }

        private void Update() => input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);

        private void FixedUpdate() => body.linearVelocity = input * stats.MoveSpeed;

        private void OnDied() => enabled = false;

        // Called when the component is added: sensible Rigidbody2D defaults for top-down movement.
        private void Reset()
        {
            var rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }
}
