using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>Floating damage numbers over enemies; crits are yellow. Uses a pool of labels in the HUD.</summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(UIDocument))]
    public class DamageNumbers : MonoBehaviour
    {
        private class Popup
        {
            public Label Label;
            public Vector3 WorldPosition;
            public float Age;
        }

        [SerializeField, Min(1)] private int maxVisible = 60;
        [SerializeField, Min(0.1f)] private float lifetime = 0.6f;
        [Tooltip("Units the number rises during its lifetime.")]
        [SerializeField] private float rise = 0.8f;
        [SerializeField] private Vector2 randomOffset = new(0.3f, 0.2f);

        private readonly List<Popup> active = new();
        private readonly Stack<Popup> free = new();
        private VisualElement layer;
        private Camera cam;

        private void OnEnable()
        {
            layer = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("damage-layer");
            cam = Camera.main;
            GameEvents.EnemyDamaged += OnEnemyDamaged;
        }

        private void OnDisable() => GameEvents.EnemyDamaged -= OnEnemyDamaged;

        private void OnEnemyDamaged(Vector2 position, float amount, bool isCrit)
        {
            if (active.Count >= maxVisible) return;

            Popup popup = free.Count > 0 ? free.Pop() : CreatePopup();
            popup.WorldPosition = position + new Vector2(Random.Range(-randomOffset.x, randomOffset.x),
                Random.Range(-randomOffset.y, randomOffset.y));
            popup.Age = 0f;
            popup.Label.text = Mathf.Max(1, Mathf.RoundToInt(amount)).ToString();
            popup.Label.EnableInClassList("crit", isCrit);
            popup.Label.style.display = DisplayStyle.Flex;
            active.Add(popup);
        }

        private Popup CreatePopup()
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("damage-number");
            layer.Add(label);
            return new Popup { Label = label };
        }

        private void LateUpdate()
        {
            if (cam == null) return;

            for (int i = active.Count - 1; i >= 0; i--)
            {
                Popup popup = active[i];
                popup.Age += Time.deltaTime;
                float t = popup.Age / lifetime;
                if (t >= 1f)
                {
                    popup.Label.style.display = DisplayStyle.None;
                    active.RemoveAt(i);
                    free.Push(popup);
                    continue;
                }

                Vector3 world = popup.WorldPosition + Vector3.up * (rise * t);
                Vector2 panel = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, world, cam);
                popup.Label.style.left = panel.x;
                popup.Label.style.top = panel.y;
                popup.Label.style.opacity = 1f - t * t;
            }
        }
    }
}
