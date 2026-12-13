using UnityEngine;

namespace ReaperAndSouls.Arena
{
    /// <summary>Loops a few sprites in random order, e.g. a flickering candle flame.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField, Min(0.01f)] private float frameTime = 0.15f;

        private SpriteRenderer spriteRenderer;
        private float timer;
        private int index;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (frames == null || frames.Length == 0) return;

            // Random phase so neighbouring candles do not flicker in sync.
            index = Random.Range(0, frames.Length);
            timer = Random.value * frameTime;
            spriteRenderer.sprite = frames[index];
        }

        private void Update()
        {
            if (frames == null || frames.Length < 2) return;

            timer += Time.deltaTime;
            if (timer < frameTime) return;
            timer -= frameTime;

            // Any frame but the current one: reads as flicker rather than a fixed loop.
            index = (index + Random.Range(1, frames.Length)) % frames.Length;
            spriteRenderer.sprite = frames[index];
        }
    }
}
