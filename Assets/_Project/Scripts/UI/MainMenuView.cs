using ReaperAndSouls.Audio;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReaperAndSouls.UI
{
    /// <summary>Main menu: Play, volume sliders and Quit (Quit is hidden in WebGL builds).</summary>
    [DefaultExecutionOrder(100)]
    public class MainMenuView : UIView
    {
        private void OnEnable()
        {
            Button play = BindButton("play-button", () => SceneLoader.Load(SceneLoader.Game));
            Button quit = BindButton("quit-button", SceneLoader.Quit);
            BindVolumeSlider("music-slider", VolumeChannel.Music);
            BindVolumeSlider("sfx-slider", VolumeChannel.Sfx);
            quit.style.display = Application.platform == RuntimePlatform.WebGLPlayer ? DisplayStyle.None : DisplayStyle.Flex;
            Show(play);
        }
    }
}
