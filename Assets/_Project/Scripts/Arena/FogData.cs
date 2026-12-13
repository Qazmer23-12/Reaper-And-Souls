using System;
using UnityEngine;

namespace ReaperAndSouls.Arena
{
    /// <summary>Tunables for the arena fog: texture, mask around the arena and the drifting layers.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Fog Data", fileName = "FogData")]
    public class FogData : ScriptableObject
    {
        [Serializable]
        public class Layer
        {
            [Tooltip("Drift speed in units per second.")]
            [SerializeField] private Vector2 drift = new(0.1f, 0.03f);
            [Tooltip("Start offset in units, so layers do not line up.")]
            [SerializeField] private Vector2 offset;
            [Tooltip("Texture scale: 1 = one texture pixel per screen pixel of the arena.")]
            [SerializeField, Min(0.1f)] private float scale = 1f;
            [SerializeField, Range(0f, 1f)] private float opacity = 1f;

            public Vector2 Drift => drift;
            public Vector2 Offset => offset;
            public float Scale => scale;
            public float Opacity => opacity;
        }

        [SerializeField] private Texture2D texture;
        [SerializeField] private Shader shader;
        [SerializeField, Min(1)] private int pixelsPerUnit = 16;
        [Tooltip("Draws above floor and decor, below the Reaper, souls and weapons.")]
        [SerializeField] private int sortingOrder = -1;
        [Tooltip("How far (units) the fog quads reach past the arena border.")]
        [SerializeField, Min(0f)] private float coverMargin = 4f;
        [Tooltip("How far (units) the fog band reaches onto the plates from the border.")]
        [SerializeField, Min(0f)] private float bandWidth = 2f;
        [SerializeField, Range(0f, 1f)] private float bandOpacity = 0.5f;
        [SerializeField, Range(0f, 1f)] private float abyssOpacity = 1f;
        [Tooltip("Distance (units) past the border over which the fog thickens to the abyss opacity.")]
        [SerializeField, Min(0f)] private float abyssFade = 1.5f;
        [SerializeField] private Layer[] layers = Array.Empty<Layer>();

        public Texture2D Texture => texture;
        public Shader Shader => shader;
        public int PixelsPerUnit => pixelsPerUnit;
        public int SortingOrder => sortingOrder;
        public float CoverMargin => coverMargin;
        public float BandWidth => bandWidth;
        public float BandOpacity => bandOpacity;
        public float AbyssOpacity => abyssOpacity;
        public float AbyssFade => abyssFade;
        public Layer[] Layers => layers;
    }
}
