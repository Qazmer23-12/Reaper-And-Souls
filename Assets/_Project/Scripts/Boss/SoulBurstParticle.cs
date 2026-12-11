using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>A freed soul flying out of the defeated boss and fading away.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SoulBurstParticle : MonoBehaviour
    {
        private SpriteRenderer sprite;
        private Color color;
        private Vector2 velocity;
        private float lifetime;
        private float age;

        private void Awake() => sprite = GetComponent<SpriteRenderer>();

        public void Launch(Color tint, Vector2 startVelocity, float duration)
        {
            color = tint;
            velocity = startVelocity;
            lifetime = duration;
            age = 0f;
            sprite.color = tint;
        }

        private void Update()
        {
            age += Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);

            Color faded = color;
            faded.a *= 1f - age / lifetime;
            sprite.color = faded;

            if (age >= lifetime) ObjectPools.Release(this);
        }
    }
}
