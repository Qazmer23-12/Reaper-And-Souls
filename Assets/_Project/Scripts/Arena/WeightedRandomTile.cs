using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ReaperAndSouls.Arena
{
    /// <summary>
    /// Tile that picks one of its sprites by weight. The pick depends only on the cell position,
    /// so the same cell always shows the same sprite.
    /// </summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Weighted Random Tile", fileName = "WeightedRandomTile")]
    public class WeightedRandomTile : TileBase
    {
        [Serializable]
        public struct Entry
        {
            [SerializeField] private Sprite sprite;
            [SerializeField, Min(0)] private int weight;

            public Sprite Sprite => sprite;
            public int Weight => weight;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            tileData.sprite = Pick(position);
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.flags = TileFlags.LockAll;
            tileData.colliderType = Tile.ColliderType.None;
        }

        private Sprite Pick(Vector3Int position)
        {
            int total = 0;
            foreach (Entry entry in entries) total += entry.Weight;
            if (total <= 0) return null;

            int roll = (int)(Hash(position) % (uint)total);
            foreach (Entry entry in entries)
            {
                roll -= entry.Weight;
                if (roll < 0) return entry.Sprite;
            }
            return null;
        }

        // Integer hash of the cell (murmur3 finalizer) for a stable, even spread.
        private static uint Hash(Vector3Int p)
        {
            uint h = (uint)p.x * 73856093u ^ (uint)p.y * 19349663u ^ (uint)p.z * 83492791u;
            h ^= h >> 16;
            h *= 0x85ebca6bu;
            h ^= h >> 13;
            h *= 0xc2b2ae35u;
            h ^= h >> 16;
            return h;
        }
    }
}
