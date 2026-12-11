using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>Stun and slow timers. Movement components read SpeedMultiplier.</summary>
    public class StatusEffects : MonoBehaviour
    {
        private float stunTimer;
        private float slowTimer;
        private float slowPercent;

        public bool IsStunned => stunTimer > 0f;
        public bool IsSlowed => slowTimer > 0f;
        /// <summary>0 while stunned, reduced while slowed, otherwise 1.</summary>
        public float SpeedMultiplier => IsStunned ? 0f : 1f - (IsSlowed ? slowPercent / 100f : 0f);

        public void ApplyStun(float duration) => stunTimer = Mathf.Max(stunTimer, duration);

        /// <summary>The strongest active slow wins; the timer is extended to the longest duration.</summary>
        public void ApplySlow(float percent, float duration)
        {
            slowPercent = IsSlowed ? Mathf.Max(slowPercent, percent) : percent;
            slowTimer = Mathf.Max(slowTimer, duration);
        }

        private void Update()
        {
            if (stunTimer > 0f) stunTimer -= Time.deltaTime;
            if (slowTimer > 0f) slowTimer -= Time.deltaTime;
        }

        // Pooled objects start clean.
        private void OnDisable()
        {
            stunTimer = 0f;
            slowTimer = 0f;
            slowPercent = 0f;
        }
    }
}
