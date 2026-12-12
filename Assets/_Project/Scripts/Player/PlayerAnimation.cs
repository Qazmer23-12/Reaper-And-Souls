using UnityEngine;

namespace ReaperAndSouls.Player
{
    /// <summary>Plays Idle or Run from the player's velocity and mirrors the sprite to the movement direction.</summary>
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(Rigidbody2D))]
    public class PlayerAnimation : MonoBehaviour
    {
        [Tooltip("Animator state names = Aseprite tag names.")]
        [SerializeField] private string idleState = "Idle";
        [SerializeField] private string runState = "Run";
        [Tooltip("Speed in units per second above which the run animation plays.")]
        [SerializeField, Min(0f)] private float runThreshold = 0.1f;
        [Tooltip("Enable if the sprite is drawn facing left.")]
        [SerializeField] private bool spriteFacesLeft;

        private Animator animator;
        private SpriteRenderer sprite;
        private Rigidbody2D body;
        private int idleHash;
        private int runHash;
        private int currentHash;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            sprite = GetComponent<SpriteRenderer>();
            body = GetComponent<Rigidbody2D>();
            idleHash = Animator.StringToHash(idleState);
            runHash = Animator.StringToHash(runState);
        }

        private void Update()
        {
            Vector2 velocity = body.linearVelocity;
            int target = velocity.sqrMagnitude > runThreshold * runThreshold ? runHash : idleHash;
            if (target != currentHash)
            {
                animator.Play(target);
                currentHash = target;
            }

            // Keep the last facing when moving straight up or down or standing still.
            if (Mathf.Abs(velocity.x) > runThreshold) sprite.flipX = (velocity.x < 0f) != spriteFacesLeft;
        }
    }
}
