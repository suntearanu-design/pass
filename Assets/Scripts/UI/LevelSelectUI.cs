using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.UI
{
    public class LevelSelectUI : MonoBehaviour
    {
        [SerializeField] private Button[] levelButtons;
        [SerializeField] private Button backButton;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private ScrollRect levelScrollRect;
        [SerializeField] private float fadeDuration = 0.25f;

        private void Awake()
        {
            if (levelButtons != null)
            {
                for (int i = 0; i < levelButtons.Length; i++)
                {
                    int levelIndex = i;
                    if (levelButtons[i] != null)
                    {
                        levelButtons[i].onClick.AddListener(() => OnLevelSelected(levelIndex));
                    }
                }
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClick);
            }

            SetupNavigation();
        }

        private IEnumerator Start()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;

                float elapsed = 0f;
                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / Mathf.Max(fadeDuration, 0.001f));
                    canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
                    yield return null;
                }

                canvasGroup.alpha = 1f;
            }

            if (levelScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                levelScrollRect.horizontalNormalizedPosition = 0f;
            }

            SelectDefault();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackClick();
            }
        }

        private void SetupNavigation()
        {
            if (levelButtons == null || levelButtons.Length == 0)
            {
                return;
            }

            for (int i = 0; i < levelButtons.Length; i++)
            {
                if (levelButtons[i] == null)
                {
                    continue;
                }

                Navigation nav = levelButtons[i].navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnUp = levelButtons[(i - 1 + levelButtons.Length) % levelButtons.Length];
                nav.selectOnDown = levelButtons[(i + 1) % levelButtons.Length];
                nav.selectOnLeft = levelButtons[(i - 1 + levelButtons.Length) % levelButtons.Length];
                nav.selectOnRight = levelButtons[(i + 1) % levelButtons.Length];
                levelButtons[i].navigation = nav;
            }

            if (backButton == null)
            {
                return;
            }

            Navigation backNav = backButton.navigation;
            backNav.mode = Navigation.Mode.Explicit;
            backNav.selectOnDown = levelButtons[0];
            backNav.selectOnRight = levelButtons[0];
            backButton.navigation = backNav;

            Navigation firstNav = levelButtons[0].navigation;
            firstNav.selectOnLeft = backButton;
            levelButtons[0].navigation = firstNav;
        }

        private void SelectDefault()
        {
            if (levelButtons == null || levelButtons.Length == 0 || levelButtons[0] == null)
            {
                return;
            }

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(levelButtons[0].gameObject);
            }
            else
            {
                levelButtons[0].Select();
            }
        }

        private void OnLevelSelected(int index)
        {
            int levelNumber = index + 1;
            if (!GameScenes.IsLevelUnlocked(levelNumber))
            {
                Debug.Log("[LevelSelect] Level " + levelNumber + " masih terkunci. Selesaikan level sebelumnya terlebih dahulu.");
                return;
            }
            GameScenes.SelectedLevel = levelNumber;
            Debug.Log("[LevelSelect] Level " + GameScenes.SelectedLevel + " selected");
            GameScenes.LoadGameplay();
        }

        private void OnBackClick()
        {
            GameScenes.LoadMainMenu();
        }
    }
}
