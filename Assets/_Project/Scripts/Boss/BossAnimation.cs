using System.Collections;
using ReaperAndSouls.Enemies;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>
    /// Plays the boss animations from its attacks: Swing timed so the strike frame meets the sweep hit,
    /// Dash while dashing, Idle otherwise. Faces the sprite towards the attack.
    /// The art faces left when swinging and right when dashing.
    /// </summary>
    [RequireComponent(typeof(BossController), typeof(Soul))]
    public class BossAnimation : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string idleState = "Idle";
        [SerializeField] private string swingState = "Swing";
        [SerializeField] private string dashState = "Dash";

        private BossData boss;
        private Soul soul;
        private ScytheSweep sweep;
        private DashAttack dash;

        private void Awake()
        {
            boss = GetComponent<BossController>().Data;
            soul = GetComponent<Soul>();
            sweep = GetComponent<ScytheSweep>();
            dash = GetComponent<DashAttack>();
        }

        private void OnEnable()
        {
            if (sweep != null) sweep.SweepStarted += OnSweepStarted;
            if (dash != null)
            {
                dash.DashStarted += OnDashStarted;
                dash.DashFinished += OnDashFinished;
            }
        }

        private void OnDisable()
        {
            if (sweep != null) sweep.SweepStarted -= OnSweepStarted;
            if (dash != null)
            {
                dash.DashStarted -= OnDashStarted;
                dash.DashFinished -= OnDashFinished;
            }
            StopAllCoroutines();
            soul.Sprite.flipX = false;
        }

        private void OnSweepStarted(Vector2 direction, float timeToHit) => StartCoroutine(Swing(direction, timeToHit));

        private IEnumerator Swing(Vector2 direction, float timeToHit)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, timeToHit - boss.SweepAnimationLead));
            if (soul.IsDying) yield break;

            soul.Sprite.flipX = direction.x > 0f; // the drawn swing goes to the left
            animator.Play(swingState, 0, 0f);
            yield return null; // the new state becomes current on the next frame
            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f) yield return null;
            BackToIdle();
        }

        private void OnDashStarted(Vector2 direction)
        {
            StopAllCoroutines();
            soul.Sprite.flipX = direction.x < 0f; // the drawn dash goes to the right
            animator.Play(dashState, 0, 0f);
        }

        private void OnDashFinished() => BackToIdle();

        private void BackToIdle()
        {
            if (soul.IsDying) return;
            soul.Sprite.flipX = false;
            animator.Play(idleState, 0, 0f);
        }
    }
}
