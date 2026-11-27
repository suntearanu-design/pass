using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        public MainMenuUI MainMenu { get; set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private GameObject[] tabContents;
        [SerializeField] private Button backButton;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeValueText;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(Close);
            }

            if (tabButtons != null && tabContents != null)
            {
                int count = Mathf.Min(tabButtons.Length, tabContents.Length);
                for (int i = 0; i < count; i++)
                {
                    int index = i;
                    if (tabButtons[i] != null)
                    {
                        tabButtons[i].onClick.AddListener(() => ShowTab(index));
                    }
                }
            }

            if (volumeSlider != null)
            {
                float currentVol = AudioManager.EnsureInstance().MasterVolume;
                volumeSlider.SetValueWithoutNotify(currentVol);
                UpdateVolumeLabel(currentVol);
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
        }

        public void Open()
        {
            SetVisible(true);
            ShowTab(0);

            if (volumeSlider != null)
            {
                float currentVol = AudioManager.EnsureInstance().MasterVolume;
                volumeSlider.SetValueWithoutNotify(currentVol);
                UpdateVolumeLabel(currentVol);
            }

            if (EventSystem.current != null && backButton != null)
            {
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
            }
        }

        public void Close()
        {
            SetVisible(false);
            if (MainMenu != null)
            {
                MainMenu.ReturnFromSubMenu();
            }
        }

        private void OnVolumeChanged(float value)
        {
            AudioManager.EnsureInstance().SetMasterVolume(value);
            UpdateVolumeLabel(value);
        }

        private void UpdateVolumeLabel(float value)
        {
            if (volumeValueText != null)
            {
                volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
            }
        }

        private void ShowTab(int index)
        {
            if (tabContents == null)
            {
                return;
            }

            for (int i = 0; i < tabContents.Length; i++)
            {
                if (tabContents[i] != null)
                {
                    tabContents[i].SetActive(i == index);
                }
            }
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup == null)
            {
                return;
            }

            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;
        }
    }
}