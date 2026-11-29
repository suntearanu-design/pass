using UnityEngine;
using MasakMasak.Gameplay;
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

        private const string LevelCompletedPrefix = "LevelCompleted_";

        /// <summary>Level tertinggi yang telah diselesaikan (1-based). Level 1 selalu terbuka.</summary>
        public static int MaxUnlockedLevel
        {
            get
            {
                int maxUnlocked = 1;
                for (int i = 1; i <= MenuCatalog.MaxLevel; i++)
                {
                    if (IsLevelCompleted(i))
                    {
                        maxUnlocked = i + 1;
                    }
                }
                return Mathf.Clamp(maxUnlocked, 1, MenuCatalog.MaxLevel);
            }
        }

        /// <summary>Apakah level (1-based) boleh dibuka?</summary>
        public static bool IsLevelUnlocked(int level)
        {
            if (level <= 1) return true;
            if (level > MenuCatalog.MaxLevel) return false;
            return IsLevelCompleted(level - 1);
        }

        private static bool IsLevelCompleted(int level)
        {
            return PlayerPrefs.GetInt(LevelCompletedPrefix + level, 0) == 1;
        }

        /// <summary>Tandai level (1-based) sebagai sudah diselesaikan, membuka level berikutnya.</summary>
        public static void UnlockLevel(int level)
        {
            if (level < 1 || level > MenuCatalog.MaxLevel) return;
            PlayerPrefs.SetInt(LevelCompletedPrefix + level, 1);
            PlayerPrefs.Save();
        }

        public static void LoadMainMenu()
        {
            SceneTransition.LoadScene(MainMenuScene);
        }

        public static void LoadLevelSelect()
        {
            SceneTransition.LoadScene(LevelSelectScene);
        }

        public static void LoadGameplay()
        {
            SceneTransition.LoadScene(GameplayScene);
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