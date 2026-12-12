using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Briefly shows a tiled sprite stretched between two points (e.g. a chain of links).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteLine : MonoBehaviour
    {
        [Tooltip("Seconds the line stays visible.")]
        [SerializeField, Min(0f)] private float visibleTime = 0.15f;

        private SpriteRenderer sprite;
        private float hideTimer;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            sprite.drawMode = SpriteDrawMode.Tiled; // needs Mesh Type = Full Rect on the sprite import
            sprite.enabled = false;
        }

        public void Show(Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.Euler(0f, 0f, angle));
            sprite.size = new Vector2(delta.magnitude, sprite.size.y);
            sprite.enabled = true;
            hideTimer = visibleTime;
        }

        private void Update()
        {
            if (hideTimer <= 0f) return;
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f) sprite.enabled = false;
        }
    }
}
