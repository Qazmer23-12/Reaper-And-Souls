using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ReaperAndSouls.Arena.EditorTools
{
    /// <summary>
    /// Editor setup: scatters arena decor from ArenaDecorData as plain sprite objects under Arena/Decor.
    /// Decor has no colliders. Placement is seeded, so the same data always gives the same layout;
    /// change the seed or the counts on the data asset and run again to rebuild.
    /// </summary>
    public static class ArenaDecorBuilder
    {
        private const string DataPath = "Assets/_Project/Data/Arena/ArenaDecorData.asset";
        private const string DecorName = "Decor";
        private const string FloorTilesPath = "Floor/Tiles";

        [MenuItem("Tools/Reaper & Souls/Build Arena Decor")]
        private static void Build()
        {
            var arena = Object.FindAnyObjectByType<ArenaBounds>();
            if (arena == null)
            {
                ArenaFloorBuilder.ShowError("Open the Game scene: no ArenaBounds found.");
                return;
            }
            var data = AssetDatabase.LoadAssetAtPath<ArenaDecorData>(DataPath);
            if (data == null)
            {
                ArenaFloorBuilder.ShowError($"Decor data not found: {DataPath}.");
                return;
            }

            // Same (lit) material as the floor, so decor reacts to the arena lights.
            Transform floorTiles = arena.transform.Find(FloorTilesPath);
            Material material = floorTiles != null ? floorTiles.GetComponent<Renderer>().sharedMaterial : null;

            Transform old = arena.transform.Find(DecorName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var root = new GameObject(DecorName);
            Undo.RegisterCreatedObjectUndo(root, "Build Arena Decor");
            root.transform.SetParent(arena.transform, false);

            var random = new System.Random(data.Seed);
            var placer = new Placer(data, ArenaFloorBuilder.ArenaCells(arena.Area.size), random);
            var shortfalls = new List<string>();

            foreach (ArenaDecorData.Group group in data.Groups)
            {
                if (group.Sprites == null || group.Sprites.Length == 0 || group.Count == 0) continue;

                var parent = new GameObject(group.Name).transform;
                parent.SetParent(root.transform, false);

                int placed = 0;
                while (placed < group.Count && placer.TryPlace(group, out Vector2Int cell))
                {
                    CreateObject(data, group, cell, parent, material, random);
                    placed++;
                }
                if (placed < group.Count) shortfalls.Add($"{group.Name}: {placed} of {group.Count}");
            }

            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
            Selection.activeGameObject = root;

            if (shortfalls.Count > 0)
                ArenaFloorBuilder.ShowError("Not enough free cells for:\n" + string.Join("\n", shortfalls));
        }

        private static void CreateObject(ArenaDecorData data, ArenaDecorData.Group group, Vector2Int cell,
            Transform parent, Material material, System.Random random)
        {
            Sprite sprite = group.Animated ? group.Sprites[0] : group.Sprites[random.Next(group.Sprites.Length)];
            var go = new GameObject(sprite.name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Position(data, group, cell, random);

            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.sortingOrder = group.Tall ? data.TallSortingOrder : data.FlatSortingOrder;
            if (material != null) spriteRenderer.sharedMaterial = material;
            if (group.AllowFlip) spriteRenderer.flipX = random.Next(2) == 0;

            if (group.Animated) AddFlipbook(go, group.Sprites, data.FrameTime);
            if (group.HasLight) AddLight(go.transform, group);
        }

        // Tall decor stands on the bottom edge of its footprint; flat decor lies in its middle, shifted a little.
        private static Vector3 Position(ArenaDecorData data, ArenaDecorData.Group group, Vector2Int cell, System.Random random)
        {
            float x = cell.x + group.Footprint.x * 0.5f;
            float y = group.Tall ? cell.y : cell.y + group.Footprint.y * 0.5f;
            if (!group.Tall && data.JitterPixels > 0)
            {
                float pixel = 1f / data.PixelsPerUnit;
                x += random.Next(-data.JitterPixels, data.JitterPixels + 1) * pixel;
                y += random.Next(-data.JitterPixels, data.JitterPixels + 1) * pixel;
            }
            return new Vector3(x, y, 0f);
        }

        private static void AddFlipbook(GameObject go, Sprite[] frames, float frameTime)
        {
            var flipbook = go.AddComponent<SpriteFlipbook>();
            var serialized = new SerializedObject(flipbook);
            SerializedProperty framesProperty = serialized.FindProperty("frames");
            framesProperty.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++)
                framesProperty.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            serialized.FindProperty("frameTime").floatValue = frameTime;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddLight(Transform owner, ArenaDecorData.Group group)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(owner, false);
            go.transform.localPosition = group.LightOffset;

            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = group.LightColor;
            light.intensity = group.LightIntensity;
            light.pointLightInnerRadius = 0f;
            light.pointLightOuterRadius = group.LightRadius;
        }

        /// <summary>Picks free cells inside the arena by zone, keeping objects apart.</summary>
        private sealed class Placer
        {
            private readonly ArenaDecorData data;
            private readonly BoundsInt area;
            private readonly System.Random random;
            private readonly HashSet<Vector2Int> occupied = new();
            private readonly List<Vector2Int> candidates = new();

            public Placer(ArenaDecorData data, BoundsInt area, System.Random random)
            {
                this.data = data;
                this.area = area;
                this.random = random;
            }

            public bool TryPlace(ArenaDecorData.Group group, out Vector2Int cell)
            {
                Vector2Int size = Vector2Int.Max(group.Footprint, Vector2Int.one);
                candidates.Clear();
                for (int x = area.xMin; x <= area.xMax - size.x; x++)
                for (int y = area.yMin; y <= area.yMax - size.y; y++)
                {
                    var origin = new Vector2Int(x, y);
                    if (InZone(group.Zone, MinDepth(origin, size)) && IsFree(origin, size))
                        candidates.Add(origin);
                }

                if (candidates.Count == 0)
                {
                    cell = default;
                    return false;
                }

                cell = candidates[random.Next(candidates.Count)];
                for (int x = 0; x < size.x; x++)
                for (int y = 0; y < size.y; y++)
                    occupied.Add(new Vector2Int(cell.x + x, cell.y + y));
                return true;
            }

            private bool InZone(DecorZone zone, int depth) => zone switch
            {
                DecorZone.Edge => depth >= 1 && depth <= data.EdgeBand,
                DecorZone.NearEdge => depth > data.EdgeBand && depth <= data.NearEdgeBand,
                _ => true
            };

            // Distance in cells from the arena border (0 = outermost row) of the footprint's closest cell.
            private int MinDepth(Vector2Int origin, Vector2Int size)
            {
                int left = origin.x - area.xMin;
                int right = area.xMax - 1 - (origin.x + size.x - 1);
                int bottom = origin.y - area.yMin;
                int top = area.yMax - 1 - (origin.y + size.y - 1);
                return Mathf.Min(Mathf.Min(left, right), Mathf.Min(bottom, top));
            }

            private bool IsFree(Vector2Int origin, Vector2Int size)
            {
                int gap = data.Spacing;
                for (int x = -gap; x < size.x + gap; x++)
                for (int y = -gap; y < size.y + gap; y++)
                    if (occupied.Contains(new Vector2Int(origin.x + x, origin.y + y))) return false;
                return true;
            }
        }
    }
}
