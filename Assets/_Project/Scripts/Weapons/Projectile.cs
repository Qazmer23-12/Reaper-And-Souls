using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>
    /// Shared pooled projectile: straight or homing flight, pierce, boomerang return, explosion.
    /// Hits are found with overlap queries, so no Rigidbody2D or collider is needed.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Hit radius in units; match it to the sprite size.")]
        [SerializeField, Min(0.05f)] private float hitRadius = 0.3f;
        [Tooltip("Visual spin in degrees per second. 0 = face the flight direction.")]
        [SerializeField] private float spinSpeed;

        private readonly HashSet<IDamageable> alreadyHit = new();
        private readonly List<Target> targets = new();

        private ProjectileLaunch launch;
        private Vector2 direction;
        private float travelled;
        private int pierceLeft;
        private bool returning;
        private bool flying;

        private void OnEnable() => GameEvents.WaveEnded += OnWaveEnded;

        private void OnDisable() => GameEvents.WaveEnded -= OnWaveEnded;

        private void OnWaveEnded(int wave) => Despawn();

        public void Launch(ProjectileLaunch settings)
        {
            launch = settings;
            direction = settings.Direction.normalized;
            travelled = 0f;
            pierceLeft = settings.Pierce;
            returning = false;
            alreadyHit.Clear();
            flying = true;
        }

        private void Update()
        {
            if (!flying) return;

            UpdateDirection();
            float step = launch.Speed * Time.deltaTime;
            transform.position += (Vector3)(direction * step);
            travelled += step;
            UpdateRotation();

            CheckHits();
            if (!flying) return;

            if (returning)
            {
                if (launch.ReturnTo == null ||
                    Vector2.Distance(transform.position, launch.ReturnTo.position) <= Mathf.Max(step, hitRadius))
                    Despawn();
            }
            else if (travelled >= launch.MaxDistance)
            {
                if (launch.ReturnTo != null)
                {
                    returning = true;
                    alreadyHit.Clear(); // a boomerang can hit the same enemy again on the way back
                }
                else
                {
                    Despawn();
                }
            }
        }

        private void UpdateDirection()
        {
            Vector2 position = transform.position;
            if (returning && launch.ReturnTo != null)
                direction = ((Vector2)launch.ReturnTo.position - position).normalized;
            else if (!returning && launch.HomingTarget.IsValid)
                direction = (launch.HomingTarget.Position - position).normalized;
        }

        private void UpdateRotation()
        {
            if (spinSpeed != 0f)
                transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
            else
                transform.right = direction;
        }

        private void CheckHits()
        {
            Targeting.FindInCircle(transform.position, hitRadius, launch.TargetMask, targets);
            if (targets.Count == 0) return;

            if (launch.AreaRadius > 0f)
            {
                Explode();
                return;
            }

            foreach (Target target in targets)
            {
                if (!alreadyHit.Add(target.Damageable)) continue;
                launch.OnHit?.Invoke(target.Damageable);
                if (launch.Pierce >= 0 && --pierceLeft < 0)
                {
                    Despawn();
                    return;
                }
            }
        }

        private void Explode()
        {
            Vector2 center = transform.position;
            Targeting.FindInCircle(center, launch.AreaRadius, launch.TargetMask, targets);
            foreach (Target target in targets) launch.OnHit?.Invoke(target.Damageable);
            launch.OnExplode?.Invoke(center);
            Despawn();
        }

        private void Despawn()
        {
            flying = false;
            ObjectPools.Release(this);
        }
    }
}
