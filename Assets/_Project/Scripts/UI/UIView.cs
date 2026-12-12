using System;
using ReaperAndSouls.Audio;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>
    /// Base for screens built from a UIDocument: element lookup, button binding, show and hide.
    /// Subclasses use [DefaultExecutionOrder(100)] so the UIDocument has built its tree before their OnEnable.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public abstract class UIView : MonoBehaviour
    {
        private UIDocument document;

        protected VisualElement Root => document.rootVisualElement;
        public bool IsVisible => Root.style.display != DisplayStyle.None;

        protected virtual void Awake() => document = GetComponent<UIDocument>();

        protected T Find<T>(string name) where T : VisualElement => Root.Q<T>(name);

        protected Button BindButton(string name, Action onClick)
        {
            Button button = Find<Button>(name);
            button.clicked += WithClickSound(onClick);
            return button;
        }

        /// <summary>Wraps a button action so every press also raises the UI click event (click sound).</summary>
        protected static Action WithClickSound(Action onClick) => () =>
        {
            GameEvents.RaiseUIClicked();
            onClick();
        };

        /// <summary>Connects a slider (0..1) to a saved volume channel.</summary>
        protected Slider BindVolumeSlider(string name, VolumeChannel channel)
        {
            Slider slider = Find<Slider>(name);
            slider.lowValue = 0f;
            slider.highValue = 1f;
            slider.SetValueWithoutNotify(VolumeSettings.Get(channel));
            slider.RegisterValueChangedCallback(change => VolumeSettings.Set(channel, change.newValue));
            return slider;
        }

        protected void SetVisible(bool visible) => Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        /// <summary>Shows the view and focuses the given element for keyboard and gamepad navigation.</summary>
        protected void Show(Focusable focus = null)
        {
            SetVisible(true);
            focus?.Focus();
        }

        protected void Hide() => SetVisible(false);

        protected static void SetBar(VisualElement fill, float current, float max) =>
            fill.style.width = Length.Percent(max > 0f ? Mathf.Clamp01(current / max) * 100f : 0f);
    }
}
