using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private CanvasGroup menuPanelGroup;
        [SerializeField] private float fadeDuration = 0.3f;

        [SerializeField] private SaveMenu saveMenu;
        [SerializeField] private SettingsMenu settingsMenu;

        private Button[] buttons;

        private void Awake()
        {
            EnsureLoadButton();
            buttons = new[] { playButton, saveButton, loadButton, settingsButton, quitButton };

            if (playButton != null) playButton.onClick.AddListener(OnPlayClick);
            if (saveButton != null) saveButton.onClick.AddListener(OnSaveClick);
            if (loadButton != null) loadButton.onClick.AddListener(OnLoadClick);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClick);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClick);

            SetupKeyboardNavigation();

            if (saveMenu != null) saveMenu.MainMenu = this;
            if (settingsMenu != null) settingsMenu.MainMenu = this;
        }

        private void EnsureLoadButton()
        {
            if (loadButton != null || saveButton == null) return;

            Transform group = saveButton.transform.parent;
            if (group == null) return;

            VerticalLayoutGroup vlg = group.GetComponent<VerticalLayoutGroup>();
            if (vlg != null)
            {
                vlg.spacing = 10f;
            }

            GameObject loadGo = Instantiate(saveButton.gameObject, group, false);
            loadGo.name = "LoadButton";
            loadGo.transform.SetSiblingIndex(saveButton.transform.GetSiblingIndex() + 1);

            loadButton = loadGo.GetComponent<Button>();
            loadButton.onClick.RemoveAllListeners();

            TextMeshProUGUI label = loadGo.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null) label.text = "LOAD";

            // Perkecil tinggi tiap tombol sedikit agar 5 tombol muat rapi di MainPanel
            for (int i = 0; i < group.childCount; i++)
            {
                LayoutElement le = group.GetChild(i).GetComponent<LayoutElement>();
                if (le != null && le.preferredHeight > 74f)
                {
                    le.preferredHeight = 72f;
                }
            }
        }

        private IEnumerator Start()
        {
            if (menuPanelGroup != null)
            {
                menuPanelGroup.alpha = 0f;

                float elapsed = 0f;
                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / Mathf.Max(fadeDuration, 0.001f));
                    menuPanelGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
                    yield return null;
                }

                menuPanelGroup.alpha = 1f;
            }

            SelectDefault();
        }

        private void SetupKeyboardNavigation()
        {
            if (buttons == null)
            {
                return;
            }

            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null)
                {
                    continue;
                }

                Navigation nav = buttons[i].navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnUp = buttons[(i - 1 + buttons.Length) % buttons.Length];
                nav.selectOnDown = buttons[(i + 1) % buttons.Length];
                buttons[i].navigation = nav;
            }
        }

        public void ReturnFromSubMenu()
        {
            SelectDefault();
        }

        private void SelectDefault()
        {
            if (buttons == null || buttons.Length == 0 || buttons[0] == null)
            {
                return;
            }

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
            }
            else
            {
                buttons[0].Select();
            }
        }

        private void OnPlayClick()
        {
            GameScenes.LoadLevelSelect();
        }

        private void OnSaveClick()
        {
            if (saveMenu != null)
            {
                saveMenu.Open(false);
            }
            else
            {
                Debug.LogError("[MainMenu] Save menu is not wired.");
            }
        }

        private void OnLoadClick()
        {
            if (saveMenu != null)
            {
                saveMenu.Open(true);
            }
            else
            {
                Debug.LogError("[MainMenu] Save menu is not wired for Load.");
            }
        }

        private void OnSettingsClick()
        {
            if (settingsMenu != null)
            {
                settingsMenu.Open();
            }
            else
            {
                Debug.LogError("[MainMenu] Settings menu is not wired.");
            }
        }

        private void OnQuitClick()
        {
            GameScenes.QuitGame();
        }
    }
}