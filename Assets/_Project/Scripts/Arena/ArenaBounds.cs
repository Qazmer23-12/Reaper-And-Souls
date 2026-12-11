using UnityEngine;

namespace ReaperAndSouls.Arena
{
    /// <summary>Rectangular arena: builds a closed edge collider and exposes the play area.</summary>
    [RequireComponent(typeof(EdgeCollider2D))]
    public class ArenaBounds : MonoBehaviour
    {
        [Tooltip("Arena size in units (1 unit = one 16x16 tile).")]
        [SerializeField] private Vector2 size = new(40f, 24f);

        public Rect Area => new((Vector2)transform.position - size * 0.5f, size);

        private void Awake() => BuildCollider();

        private void BuildCollider()
        {
            Vector2 half = size * 0.5f;
            GetComponent<EdgeCollider2D>().points = new[]
            {
                new Vector2(-half.x, -half.y),
                new Vector2(-half.x, half.y),
                new Vector2(half.x, half.y),
                new Vector2(half.x, -half.y),
                new Vector2(-half.x, -half.y)
            };
        }

        /// <summary>Random point on the arena border, moved inside by inset units.</summary>
        public Vector2 RandomPointOnEdge(float inset)
        {
            Rect area = Area;
            float xMin = area.xMin + inset, xMax = area.xMax - inset;
            float yMin = area.yMin + inset, yMax = area.yMax - inset;
            float width = xMax - xMin, height = yMax - yMin;

            // Pick a point along the perimeter so every border unit is equally likely.
            float t = Random.value * 2f * (width + height);
            if (t < width) return new Vector2(xMin + t, yMin);
            t -= width;
            if (t < width) return new Vector2(xMin + t, yMax);
            t -= width;
            if (t < height) return new Vector2(xMin, yMin + t);
            return new Vector2(xMax, yMin + t - height);
        }

        /// <summary>
        /// Clamps a view center so a view of the given half size stays inside the arena.
        /// If the view is larger than the arena on an axis, centers it on that axis.
        /// </summary>
        public Vector2 ClampView(Vector2 center, Vector2 halfView)
        {
            Rect area = Area;
            return new Vector2(
                ClampAxis(center.x, area.xMin, area.xMax, halfView.x),
                ClampAxis(center.y, area.yMin, area.yMax, halfView.y));
        }

        private static float ClampAxis(float value, float min, float max, float halfView)
        {
            if (max - min <= halfView * 2f) return (min + max) * 0.5f;
            return Mathf.Clamp(value, min + halfView, max - halfView);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
