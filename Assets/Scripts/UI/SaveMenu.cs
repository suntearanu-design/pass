using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Core;

namespace MasakMasak.UI
{
    public class SaveMenu : MonoBehaviour
    {
        public MainMenuUI MainMenu { get; set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button[] slotButtons;
        [SerializeField] private Button backButton;

        private TextMeshProUGUI titleText;
        private TextMeshProUGUI hintText;
        private Button saveTabButton;
        private Button loadTabButton;
        private Image saveTabImage;
        private Image loadTabImage;
        private bool isLoadMode = false;

        private static readonly Color ActiveTabColor = new Color(0.88f, 0.45f, 0.10f, 1f);
        private static readonly Color InactiveTabColor = new Color(0.75f, 0.65f, 0.52f, 1f);

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(Close);
            }

            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    int index = i;
                    slotButtons[i].onClick.AddListener(() => OnSlotClick(index));
                }
            }

            SetupDynamicUI();
        }

        public void Open()
        {
            Open(false);
        }

        public void Open(bool loadMode)
        {
            isLoadMode = loadMode;
            SetupDynamicUI();
            RefreshUI();
            SetVisible(true);

            if (EventSystem.current != null)
            {
                GameObject target = backButton != null ? backButton.gameObject : null;
                if (slotButtons != null && slotButtons.Length > 0 && slotButtons[0] != null)
                {
                    target = slotButtons[0].gameObject;
                }
                if (target != null)
                {
                    EventSystem.current.SetSelectedGameObject(target);
                }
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

        private void SetupDynamicUI()
        {
            Transform panel = transform.Find("SavePanel");
            if (panel == null) return;

            if (titleText == null)
            {
                Transform t = panel.Find("Title");
                if (t != null) titleText = t.GetComponent<TextMeshProUGUI>();
            }

            if (hintText == null)
            {
                Transform h = panel.Find("Hint");
                if (h != null) hintText = h.GetComponent<TextMeshProUGUI>();
            }

            // Buat tab switch SAVE / LOAD di bagian atas panel jika belum ada
            if (saveTabButton == null)
            {
                saveTabButton = CreateModeTab(panel, "SaveTabButton", "MODE SAVE", new Vector2(-120f, -95f), () => SwitchMode(false));
                saveTabImage = saveTabButton.GetComponent<Image>();
            }

            if (loadTabButton == null)
            {
                loadTabButton = CreateModeTab(panel, "LoadTabButton", "MODE LOAD", new Vector2(120f, -95f), () => SwitchMode(true));
                loadTabImage = loadTabButton.GetComponent<Image>();
            }

            // Pastikan ukuran slot cukup lega untuk info 3 baris
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    if (slotButtons[i] == null) continue;
                    RectTransform rt = (RectTransform)slotButtons[i].transform;
                    if (rt.sizeDelta.y < 105f)
                    {
                        rt.sizeDelta = new Vector2(rt.sizeDelta.x, 110f);
                    }
                }
            }
        }

        private Button CreateModeTab(Transform panel, string name, string label, Vector2 anchoredPos, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(210f, 44f);
            rt.anchoredPosition = anchoredPos;

            Image img = go.GetComponent<Image>();
            img.color = ActiveTabColor;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.30f, 0.14f, 0.03f, 0.9f);
            outline.effectDistance = new Vector2(2f, -2f);

            Button btn = go.GetComponent<Button>();
            btn.onClick.AddListener(onClick);

            GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(go.transform, false);
            RectTransform txtRt = (RectTransform)txtGo.transform;
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 20f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            if (titleText != null && titleText.font != null) tmp.font = titleText.font;

            return btn;
        }

        private void SwitchMode(bool loadMode)
        {
            isLoadMode = loadMode;
            RefreshUI();
        }

        private void RefreshUI(string customMessage = null)
        {
            if (titleText != null)
            {
                titleText.text = isLoadMode ? "LOAD GAME" : "SAVE GAME";
            }

            if (hintText != null)
            {
                hintText.text = !string.IsNullOrEmpty(customMessage)
                    ? customMessage
                    : (isLoadMode
                        ? "Pilih slot untuk memuat permainan yang tersimpan."
                        : "Pilih slot untuk menyimpan progress permainan.");
            }

            if (saveTabImage != null) saveTabImage.color = isLoadMode ? InactiveTabColor : ActiveTabColor;
            if (loadTabImage != null) loadTabImage.color = isLoadMode ? ActiveTabColor : InactiveTabColor;

            if (slotButtons == null) return;

            for (int i = 0; i < slotButtons.Length; i++)
            {
                if (slotButtons[i] == null) continue;
                SaveSystem.SlotData data = SaveSystem.GetSlot(i);
                TextMeshProUGUI label = slotButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
                if (label != null)
                {
                    label.fontSize = 18f;
                    label.enableWordWrapping = true;
                    if (data.HasData)
                    {
                        string timePart = string.IsNullOrEmpty(data.SavedAt) ? "" : $"\n{data.SavedAt}";
                        label.text = $"SLOT {i + 1}\nLv.{data.Level} • {data.Coins} Koin\n{data.CustomersServed} Pesanan{timePart}";
                    }
                    else
                    {
                        label.text = $"SLOT {i + 1}\n(Kosong)";
                    }
                }

                // Di mode Load, slot kosong tidak bisa di-klik (atau tetap bisa klik untuk pesan)
                slotButtons[i].interactable = true;
            }
        }

        private void OnSlotClick(int index)
        {
            if (isLoadMode)
            {
                if (SaveSystem.LoadFromSlot(index))
                {
                    Debug.Log($"[Load] Memuat Slot {index + 1} (Level {GameScenes.SelectedLevel})");
                    GameScenes.LoadGameplay();
                }
                else
                {
                    RefreshUI($"Slot {index + 1} masih kosong! Pilih slot yang sudah tersimpan.");
                }
            }
            else
            {
                int currentLevel = GameScenes.SelectedLevel > 0 ? GameScenes.SelectedLevel : GameScenes.MaxUnlockedLevel;
                SaveSystem.SaveToSlot(index, currentLevel, 0);
                Debug.Log($"[Save] Menyimpan ke Slot {index + 1} (Level {currentLevel})");
                RefreshUI($"Progress berhasil disimpan ke Slot {index + 1}!");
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
