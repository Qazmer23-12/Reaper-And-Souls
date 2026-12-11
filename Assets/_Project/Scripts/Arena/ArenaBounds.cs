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
