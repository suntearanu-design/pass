using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace MasakMasak.Core
{
    public static class GameScenes
    {
        public const string MainMenuScene = "MainMenu";
        public const string LevelSelectScene = "Level";
        public const string GameplayScene = "Gameplay";

        public static int SelectedLevel { get; set; } = 1;

        public static void LoadMainMenu()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(MainMenuScene);
        }

        public static void LoadLevelSelect()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(LevelSelectScene);
        }

        public static void LoadGameplay()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(GameplayScene);
        }

        public static void QuitGame()
        {
            Debug.Log("[GameScenes] Quit requested");

#if UNITY_EDITOR
            // Di Editor Application.Quit() tidak melakukan apa-apa, jadi hentikan Play Mode
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
            // Jika dipanggil di Editor tanpa UNITY_EDITOR define, log saja
            Debug.Log("[GameScenes] Application.Quit() dipanggil (hanya berfungsi di build)");
#endif
        }

        // Opsional: pause game (Time.timeScale = 0)
        public static void PauseGame()
        {
            Time.timeScale = 0f;
            Debug.Log("[GameScenes] Game paused (Time.timeScale = 0)");
        }

        public static void ResumeGame()
        {
            Time.timeScale = 1f;
            Debug.Log("[GameScenes] Game resumed (Time.timeScale = 1)");
        }
    }
}