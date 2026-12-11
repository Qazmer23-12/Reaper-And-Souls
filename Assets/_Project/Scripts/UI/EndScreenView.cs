using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>Defeat and victory screen with run results, Retry and Main Menu.</summary>
    [DefaultExecutionOrder(100)]
    public class EndScreenView : UIView
    {
        [Tooltip("Seconds before the screen appears, so the death or victory effect can be seen.")]
        [SerializeField, Min(0f)] private float showDelay = 1.5f;

        private Label title;
        private Label results;
        private Button retryButton;
        private int wave;
        private int soulsCaught;

        private void OnEnable()
        {
            title = Find<Label>("end-title");
            results = Find<Label>("end-results");
            retryButton = BindButton("retry-button", () => SceneLoader.Load(SceneLoader.Game));
            BindButton("menu-button", () => SceneLoader.Load(SceneLoader.MainMenu));
            Hide();

            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.SoulCaught += OnSoulCaught;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.RunWon += OnRunWon;
        }

        private void OnDisable()
        {
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.SoulCaught -= OnSoulCaught;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.RunWon -= OnRunWon;
        }

        private void OnWaveStarted(int number, float duration) => wave = number;

        private void OnSoulCaught(Vector2 position) => soulsCaught++;

        private void OnPlayerDied() => ShowLater("YOU WERE CAUGHT", $"Reached wave {wave}\nSouls caught: {soulsCaught}", false);

        private void OnRunWon() =>
            ShowLater("VICTORY", $"The Possessed Reaper is defeated.\nAll its souls are free.\nSouls caught: {soulsCaught}", true);

        private void ShowLater(string heading, string text, bool victory)
        {
            title.text = heading;
            title.EnableInClassList("victory", victory);
            results.text = text;
            Invoke(nameof(Appear), showDelay);
        }

        private void Appear() => Show(retryButton);
    }
}
