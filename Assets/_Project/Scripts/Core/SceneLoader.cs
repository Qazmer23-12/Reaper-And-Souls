using UnityEngine;
using UnityEngine.SceneManagement;

namespace ReaperAndSouls.Core
{
    /// <summary>Scene switching. Scene names must match the scenes in the Build Profile.</summary>
    public static class SceneLoader
    {
        public const string MainMenu = "MainMenu";
        public const string Game = "Game";

        public static void Load(string sceneName)
        {
            Time.timeScale = 1f; // a pause or the shop may have frozen time
            SceneManager.LoadScene(sceneName);
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
