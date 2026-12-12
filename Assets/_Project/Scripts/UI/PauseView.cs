using ReaperAndSouls.Audio;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>Pause menu on the Pause action (Escape, P, gamepad Start). Not available in the shop or after the run ends.</summary>
    [DefaultExecutionOrder(100)]
    public class PauseView : UIView
    {
        [SerializeField] private InputActionReference pauseAction;

        private Button resumeButton;
        private bool inShop;
        private bool runOver;
        private bool paused;

        private void OnEnable()
        {
            resumeButton = BindButton("resume-button", Resume);
            BindButton("menu-button", () => SceneLoader.Load(SceneLoader.MainMenu));
            BindVolumeSlider("music-slider", VolumeChannel.Music);
            BindVolumeSlider("sfx-slider", VolumeChannel.Sfx);
            Hide();

            pauseAction.action.Enable();
            pauseAction.action.performed += OnPausePressed;
            GameEvents.IntermissionStarted += OnIntermissionStarted;
            GameEvents.IntermissionEnded += OnIntermissionEnded;
            GameEvents.PlayerDied += OnRunOver;
            GameEvents.RunWon += OnRunOver;
        }

        private void OnDisable()
        {
            pauseAction.action.performed -= OnPausePressed;
            GameEvents.IntermissionStarted -= OnIntermissionStarted;
            GameEvents.IntermissionEnded -= OnIntermissionEnded;
            GameEvents.PlayerDied -= OnRunOver;
            GameEvents.RunWon -= OnRunOver;
            if (paused) Time.timeScale = 1f;
        }

        private void OnPausePressed(InputAction.CallbackContext context)
        {
            if (paused) Resume();
            else if (!inShop && !runOver) Pause();
        }

        private void Pause()
        {
            paused = true;
            Time.timeScale = 0f;
            Show(resumeButton);
        }

        private void Resume()
        {
            paused = false;
            Time.timeScale = 1f;
            Hide();
        }

        private void OnIntermissionStarted(int wave) => inShop = true;

        private void OnIntermissionEnded() => inShop = false;

        private void OnRunOver() => runOver = true;
    }
}
