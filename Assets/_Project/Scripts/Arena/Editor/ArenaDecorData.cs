using System;
using UnityEngine;

namespace ReaperAndSouls.Arena.EditorTools
{
    /// <summary>Where a decor group may be placed, by distance (in cells) from the arena border.</summary>
    public enum DecorZone
    {
        /// <summary>1..edgeBand cells from the border.</summary>
        Edge,
        /// <summary>Just inside the edge band, up to nearEdgeBand cells from the border.</summary>
        NearEdge,
        /// <summary>Anywhere on the floor, the center included.</summary>
        Anywhere
    }

    /// <summary>
    /// Settings for "Build Arena Decor": what to place, how many and where. Editor-only data;
    /// the built scene objects keep the results.
    /// </summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Arena Decor Data", fileName = "ArenaDecorData")]
    public class ArenaDecorData : ScriptableObject
    {
        [Serializable]
        public class Group
        {
            [SerializeField] private string name;
            [Tooltip("One sprite is picked per object; if Animated, all sprites are the frames of one animation.")]
            [SerializeField] private Sprite[] sprites;
            [SerializeField] private bool animated;
            [SerializeField, Min(0)] private int count;
            [SerializeField] private DecorZone zone;
            [Tooltip("Cells the object covers (width, height), counted from its bottom-left cell.")]
            [SerializeField] private Vector2Int footprint = Vector2Int.one;
            [Tooltip("Tall objects stand on the bottom of their cell (pivot bottom center); flat ones lie on the floor.")]
            [SerializeField] private bool tall;
            [SerializeField] private bool allowFlip;
            [SerializeField] private bool hasLight;
            [SerializeField] private Color lightColor = Color.white;
            [SerializeField, Min(0f)] private float lightIntensity = 0.5f;
            [SerializeField, Min(0f)] private float lightRadius = 1f;
            [Tooltip("Light position relative to the object's pivot, in units.")]
            [SerializeField] private Vector2 lightOffset;

            public string Name => name;
            public Sprite[] Sprites => sprites;
            public bool Animated => animated;
            public int Count => count;
            public DecorZone Zone => zone;
            public Vector2Int Footprint => footprint;
            public bool Tall => tall;
            public bool AllowFlip => allowFlip;
            public bool HasLight => hasLight;
            public Color LightColor => lightColor;
            public float LightIntensity => lightIntensity;
            public float LightRadius => lightRadius;
            public Vector2 LightOffset => lightOffset;
        }

        [SerializeField] private int seed = 1;
        [Tooltip("Edge zone depth in cells (cells 1..edgeBand from the border).")]
        [SerializeField, Min(1)] private int edgeBand = 2;
        [Tooltip("NearEdge zone reaches this many cells from the border; deeper cells only get Anywhere decor.")]
        [SerializeField, Min(1)] private int nearEdgeBand = 5;
        [Tooltip("Free cells kept between two decor objects.")]
        [SerializeField, Min(0)] private int spacing = 1;
        [Tooltip("Random shift of flat decor inside its cell, in pixels.")]
        [SerializeField, Min(0)] private int jitterPixels = 3;
        [SerializeField, Min(1)] private int pixelsPerUnit = 16;
        [SerializeField] private int flatSortingOrder = -9;
        [SerializeField] private int tallSortingOrder = -8;
        [SerializeField, Min(0.01f)] private float frameTime = 0.15f;
        [SerializeField] private Group[] groups = Array.Empty<Group>();

        public int Seed => seed;
        public int EdgeBand => edgeBand;
        public int NearEdgeBand => nearEdgeBand;
        public int Spacing => spacing;
        public int JitterPixels => jitterPixels;
        public int PixelsPerUnit => pixelsPerUnit;
        public int FlatSortingOrder => flatSortingOrder;
        public int TallSortingOrder => tallSortingOrder;
        public float FrameTime => frameTime;
        public Group[] Groups => groups;
    }
}
