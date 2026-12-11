using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>In-game HUD: health, wisps, wave number, wave timer and the boss health bar.</summary>
    [DefaultExecutionOrder(100)]
    public class HudView : UIView
    {
        private VisualElement healthFill;
        private Label healthLabel;
        private Label wispsLabel;
        private Label waveLabel;
        private Label timerLabel;
        private VisualElement bossPanel;
        private VisualElement bossFill;
        private Label bossLabel;
        private float waveEndTime;
        private bool timerRunning;

        private void OnEnable()
        {
            healthFill = Find<VisualElement>("health-fill");
            healthLabel = Find<Label>("health-label");
            wispsLabel = Find<Label>("wisps-label");
            waveLabel = Find<Label>("wave-label");
            timerLabel = Find<Label>("timer-label");
            bossPanel = Find<VisualElement>("boss-panel");
            bossFill = Find<VisualElement>("boss-fill");
            bossLabel = Find<Label>("boss-label");

            bossPanel.style.display = DisplayStyle.None;
            wispsLabel.text = "0";

            GameEvents.PlayerHealthChanged += OnHealthChanged;
            GameEvents.CurrencyChanged += OnCurrencyChanged;
            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.WaveEnded += OnWaveEnded;
            GameEvents.BossHealthChanged += OnBossHealthChanged;
            GameEvents.BossDefeated += OnBossDefeated;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= OnHealthChanged;
            GameEvents.CurrencyChanged -= OnCurrencyChanged;
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.WaveEnded -= OnWaveEnded;
            GameEvents.BossHealthChanged -= OnBossHealthChanged;
            GameEvents.BossDefeated -= OnBossDefeated;
        }

        private void Update()
        {
            if (timerRunning) timerLabel.text = Mathf.CeilToInt(Mathf.Max(0f, waveEndTime - Time.time)).ToString();
        }

        private void OnHealthChanged(float current, float max)
        {
            SetBar(healthFill, current, max);
            healthLabel.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        private void OnCurrencyChanged(int total) => wispsLabel.text = total.ToString();

        private void OnWaveStarted(int wave, float duration)
        {
            waveLabel.text = $"WAVE {wave}";
            timerRunning = duration > 0f; // boss wave has no timer
            waveEndTime = Time.time + duration;
            timerLabel.text = timerRunning ? Mathf.CeilToInt(duration).ToString() : "BOSS";
        }

        private void OnWaveEnded(int wave)
        {
            timerRunning = false;
            timerLabel.text = "0";
        }

        private void OnBossHealthChanged(float current, float max)
        {
            bossPanel.style.display = DisplayStyle.Flex;
            SetBar(bossFill, current, max);
            bossLabel.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        private void OnBossDefeated(Vector2 position) => bossPanel.style.display = DisplayStyle.None;
    }
}
