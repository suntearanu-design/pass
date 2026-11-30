using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Menu pause di gameplay dengan tombol Resume, Restart, Save, dan Main Menu.
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        public static PauseMenuUI Instance { get; private set; }

        private GameObject modalRoot;
        private Button openButton;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI statusText;
        private GameObject mainButtonsContainer;
        private GameObject saveSlotsContainer;
        private TextMeshProUGUI[] slotLabels;

        public static PauseMenuUI EnsureOnGameplay(CanvasGroup gameplayGroup)
        {
            if (Instance != null) return Instance;
            if (gameplayGroup == null) return null;

            PauseMenuUI existing = gameplayGroup.GetComponentInChildren<PauseMenuUI>(true);
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }

            GameObject host = new GameObject("PauseMenuUI", typeof(RectTransform));
            host.transform.SetParent(gameplayGroup.transform, false);
            RectTransform rt = (RectTransform)host.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            PauseMenuUI ui = host.AddComponent<PauseMenuUI>();
            ui.BuildUI();
            Instance = ui;
            return ui;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;

            if (modalRoot != null && modalRoot.activeSelf)
            {
                Hide();
            }
            else if (RestaurantGameManager.Instance != null && RestaurantGameManager.Instance.IsGameActive)
            {
                Show();
            }
        }

        public void Show()
        {
            if (modalRoot == null) BuildUI();
            if (statusText != null) statusText.text = "";
            ShowMainOptions();

            modalRoot.SetActive(true);
            modalRoot.transform.SetAsLastSibling();

            if (RestaurantGameManager.Instance != null)
            {
                RestaurantGameManager.Instance.SetPaused(true);
            }
        }

        public void Hide()
        {
            if (modalRoot != null)
            {
                modalRoot.SetActive(false);
            }

            if (RestaurantGameManager.Instance != null)
            {
                RestaurantGameManager.Instance.SetPaused(false);
            }
        }

        private void BuildUI()
        {
            if (openButton == null)
            {
                openButton = CreateHudButton();
            }

            if (modalRoot != null) return;

            // Backdrop gelap
            modalRoot = new GameObject("PauseModal", typeof(RectTransform), typeof(Image), typeof(Button));
            modalRoot.transform.SetParent(transform, false);
            RectTransform modalRt = (RectTransform)modalRoot.transform;
            modalRt.anchorMin = Vector2.zero;
            modalRt.anchorMax = Vector2.one;
            modalRt.offsetMin = Vector2.zero;
            modalRt.offsetMax = Vector2.zero;

            modalRoot.GetComponent<Image>().color = new Color(0.08f, 0.05f, 0.03f, 0.65f);
            Button backdropBtn = modalRoot.GetComponent<Button>();
            backdropBtn.transition = Selectable.Transition.None;
            backdropBtn.onClick.AddListener(Hide);

            // Panel utama
            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(Button));
            panel.transform.SetParent(modalRoot.transform, false);
            RectTransform panelRt = (RectTransform)panel.transform;
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(460f, 470f);
            panelRt.anchoredPosition = Vector2.zero;

            panel.GetComponent<Image>().color = new Color(0.98f, 0.94f, 0.85f, 1f);
            panel.GetComponent<Button>().transition = Selectable.Transition.None;

            Outline panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0.72f, 0.38f, 0.12f, 1f);
            panelOutline.effectDistance = new Vector2(4f, -4f);

            // Header
            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(panel.transform, false);
            RectTransform headerRt = (RectTransform)header.transform;
            headerRt.anchorMin = new Vector2(0f, 1f);
            headerRt.anchorMax = new Vector2(1f, 1f);
            headerRt.pivot = new Vector2(0.5f, 1f);
            headerRt.anchoredPosition = Vector2.zero;
            headerRt.sizeDelta = new Vector2(0f, 76f);
            header.GetComponent<Image>().color = new Color(0.86f, 0.52f, 0.18f, 1f);

            titleText = CreateText(
                header.transform,
                "Title",
                "MENU GAME",
                30f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center);
            StretchFull(titleText.rectTransform);

            // Container tombol utama
            mainButtonsContainer = new GameObject("Buttons", typeof(RectTransform), typeof(VerticalLayoutGroup));
            mainButtonsContainer.transform.SetParent(panel.transform, false);
            RectTransform containerRt = (RectTransform)mainButtonsContainer.transform;
            containerRt.anchorMin = new Vector2(0f, 0f);
            containerRt.anchorMax = new Vector2(1f, 1f);
            containerRt.offsetMin = new Vector2(48f, 54f);
            containerRt.offsetMax = new Vector2(-48f, -98f);

            VerticalLayoutGroup vlg = mainButtonsContainer.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateMenuOptionButton(mainButtonsContainer.transform, "ResumeButton", "RESUME", new Color(0.24f, 0.68f, 0.30f, 1f), OnResumeClicked);
            CreateMenuOptionButton(mainButtonsContainer.transform, "RestartButton", "RESTART", new Color(0.90f, 0.50f, 0.14f, 1f), OnRestartClicked);
            CreateMenuOptionButton(mainButtonsContainer.transform, "SaveButton", "SAVE", new Color(0.20f, 0.54f, 0.68f, 1f), OnSaveClicked);
            CreateMenuOptionButton(mainButtonsContainer.transform, "MainMenuButton", "MAIN MENU", new Color(0.75f, 0.24f, 0.18f, 1f), OnMainMenuClicked);

            // Container pilih slot save
            saveSlotsContainer = new GameObject("SaveSlots", typeof(RectTransform), typeof(VerticalLayoutGroup));
            saveSlotsContainer.transform.SetParent(panel.transform, false);
            RectTransform slotsRt = (RectTransform)saveSlotsContainer.transform;
            slotsRt.anchorMin = new Vector2(0f, 0f);
            slotsRt.anchorMax = new Vector2(1f, 1f);
            slotsRt.offsetMin = new Vector2(42f, 54f);
            slotsRt.offsetMax = new Vector2(-42f, -94f);

            VerticalLayoutGroup slotsVlg = saveSlotsContainer.GetComponent<VerticalLayoutGroup>();
            slotsVlg.spacing = 12f;
            slotsVlg.childAlignment = TextAnchor.MiddleCenter;
            slotsVlg.childControlWidth = true;
            slotsVlg.childControlHeight = false;
            slotsVlg.childForceExpandWidth = true;
            slotsVlg.childForceExpandHeight = false;

            slotLabels = new TextMeshProUGUI[SaveSystem.SlotCount];
            for (int i = 0; i < SaveSystem.SlotCount; i++)
            {
                int slotIdx = i;
                slotLabels[i] = CreateMenuOptionButton(
                    saveSlotsContainer.transform,
                    $"SaveSlot{i + 1}",
                    $"SLOT {i + 1}",
                    new Color(0.20f, 0.54f, 0.68f, 1f),
                    () => SaveToChosenSlot(slotIdx),
                    fontSize: 18f,
                    height: 68f);
            }
            CreateMenuOptionButton(
                saveSlotsContainer.transform,
                "BackFromSaveButton",
                "KEMBALI",
                new Color(0.55f, 0.34f, 0.16f, 1f),
                ShowMainOptions,
                fontSize: 22f,
                height: 54f);
            saveSlotsContainer.SetActive(false);

            // Teks status save di bagian bawah panel
            statusText = CreateText(
                panel.transform,
                "SaveStatus",
                "",
                16f,
                FontStyles.Bold,
                new Color(0.16f, 0.52f, 0.22f, 1f),
                TextAlignmentOptions.Center);
            RectTransform statusRt = statusText.rectTransform;
            statusRt.anchorMin = new Vector2(0f, 0f);
            statusRt.anchorMax = new Vector2(1f, 0f);
            statusRt.pivot = new Vector2(0.5f, 0f);
            statusRt.anchoredPosition = new Vector2(0f, 14f);
            statusRt.sizeDelta = new Vector2(-32f, 32f);

            modalRoot.SetActive(false);
        }

        private Button CreateHudButton()
        {
            GameObject btnGo = new GameObject("GameplayMenuButton", typeof(RectTransform), typeof(Image), typeof(Button));

            Transform topHud = transform.parent != null ? transform.parent.Find("TopHUD") : null;
            if (topHud != null)
            {
                btnGo.transform.SetParent(topHud, false);
                LayoutElement le = btnGo.AddComponent<LayoutElement>();
                le.preferredWidth = 140f;
                le.preferredHeight = 52f;
                le.flexibleWidth = 0f;
            }
            else
            {
                btnGo.transform.SetParent(transform, false);
                RectTransform rt = (RectTransform)btnGo.transform;
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-188f, -12f);
                rt.sizeDelta = new Vector2(140f, 50f);
            }

            Image bg = btnGo.GetComponent<Image>();
            Sprite btnSprite = LoadAssetSprite("Assets/UI/btn_normal.png");
            if (btnSprite != null)
            {
                bg.sprite = btnSprite;
                bg.type = Image.Type.Sliced;
                bg.color = new Color(1f, 0.88f, 0.58f, 1f);
            }
            else
            {
                bg.color = new Color(0.92f, 0.56f, 0.16f, 1f);
            }

            Button btn = btnGo.GetComponent<Button>();
            btn.onClick.AddListener(Show);

            TextMeshProUGUI label = CreateText(
                btnGo.transform,
                "Label",
                "MENU",
                24f,
                FontStyles.Bold,
                new Color(0.30f, 0.14f, 0.03f, 1f),
                TextAlignmentOptions.Center);
            TMP_FontAsset mainFont = LoadMainMenuFont();
            if (mainFont != null) label.font = mainFont;
            StretchFull(label.rectTransform);
            return btn;
        }

        private TextMeshProUGUI CreateMenuOptionButton(
            Transform parent,
            string name,
            string text,
            Color color,
            Action onClick,
            float fontSize = 24f,
            float height = 64f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(0f, height);

            go.GetComponent<Image>().color = color;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.25f, 0.12f, 0.03f, 0.85f);
            outline.effectDistance = new Vector2(2f, -2f);

            Button btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI label = CreateText(
                go.transform,
                "Label",
                text,
                fontSize,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center);
            label.enableWordWrapping = true;
            StretchFull(label.rectTransform);
            return label;
        }

        private void ShowMainOptions()
        {
            if (titleText != null) titleText.text = "MENU GAME";
            if (mainButtonsContainer != null) mainButtonsContainer.SetActive(true);
            if (saveSlotsContainer != null) saveSlotsContainer.SetActive(false);
        }

        private void ShowSaveSlotOptions()
        {
            if (titleText != null) titleText.text = "PILIH SLOT SAVE";
            if (mainButtonsContainer != null) mainButtonsContainer.SetActive(false);
            if (saveSlotsContainer != null) saveSlotsContainer.SetActive(true);
            RefreshSlotLabels();
        }

        private void RefreshSlotLabels()
        {
            if (slotLabels == null) return;
            for (int i = 0; i < slotLabels.Length; i++)
            {
                if (slotLabels[i] == null) continue;
                SaveSystem.SlotData data = SaveSystem.GetSlot(i);
                if (data.HasData)
                {
                    slotLabels[i].text = $"SLOT {i + 1}  —  Lv.{data.Level} • {data.Coins} Koin • {data.CustomersServed} Pesanan\n{data.SavedAt}";
                }
                else
                {
                    slotLabels[i].text = $"SLOT {i + 1}  —  (Kosong)";
                }
            }
        }

        private void OnResumeClicked()
        {
            Hide();
        }

        private void OnRestartClicked()
        {
            RestaurantGameManager gm = RestaurantGameManager.Instance;
            int level = gm != null ? gm.CurrentLevel : GameScenes.SelectedLevel;
            if (gm != null) gm.SetPaused(false);
            AudioManager.EnsureInstance().StopTimerWarning();
            GameScenes.SelectedLevel = level > 0 ? level : 1;
            GameScenes.LoadGameplay();
        }

        private void OnSaveClicked()
        {
            if (statusText != null) statusText.text = "";
            ShowSaveSlotOptions();
        }

        private void SaveToChosenSlot(int slotIndex)
        {
            RestaurantGameManager gm = RestaurantGameManager.Instance;
            int level = gm != null ? gm.CurrentLevel : 1;
            int coins = gm != null ? gm.CurrentCoins : 0;
            int served = gm != null ? gm.CustomersServed : 0;
            float timer = gm != null ? gm.RoundTimer : 0f;

            SaveSystem.SaveToSlot(slotIndex, level, coins, served, timer);
            RefreshSlotLabels();

            if (statusText != null)
            {
                statusText.text = $"Tersimpan ke Slot {slotIndex + 1}! (Lv.{level} • {coins} Koin • {served} Pesanan)";
            }
            Debug.Log($"[PauseMenuUI] Game saved to Slot {slotIndex + 1}: Level {level}, Coins {coins}, Served {served}, Timer {timer:F1}");
        }

        private void OnMainMenuClicked()
        {
            if (RestaurantGameManager.Instance != null)
            {
                RestaurantGameManager.Instance.SetPaused(false);
            }
            AudioManager.EnsureInstance().StopTimerWarning();
            GameScenes.LoadMainMenu();
        }

        private static Sprite LoadAssetSprite(string assetPath)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
#else
            return null;
#endif
        }

        private static TMP_FontAsset LoadMainMenuFont()
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset");
#else
            return null;
#endif
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string text,
            float fontSize,
            FontStyles style,
            Color color,
            TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
