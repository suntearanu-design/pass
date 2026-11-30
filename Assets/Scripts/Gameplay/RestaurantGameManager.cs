using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    public class RestaurantGameManager : MonoBehaviour
    {
        public static RestaurantGameManager Instance { get; private set; }

        [Header("Level & Flow")]
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private CanvasGroup dialogueGroup;
        [SerializeField] private CanvasGroup gameplayGroup;

        [Header("Customer System")]
        [SerializeField] private CustomerSlot[] customerSlots;
        [SerializeField] private Sprite[] menuSprites; // Indexed by MenuId (0..8)
        [SerializeField] private Sprite customerSprite;
        [SerializeField] private float customerSpawnIntervalMin = 2.0f;
        [SerializeField] private float customerSpawnIntervalMax = 4.5f;
        [SerializeField] private float customerPatienceDuration = 30.0f;

        [Header("Station Visibility by Level")]
        [SerializeField] private GameObject[] level2Objects; // Roti, Telur, Susu
        [SerializeField] private GameObject[] level3Objects; // Kompor, Ayam, Sayur, Nasi
        [SerializeField] private GameObject[] level4Objects; // Yogurt, Stroberi, Blueberry

        [Header("HUD")]
        [SerializeField] private TextMeshProUGUI levelTitleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI customerCountText;

        [Header("End Screens")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TextMeshProUGUI winScoreText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button levelSelectButtonWin;

        [SerializeField] private GameObject losePanel;
        [SerializeField] private TextMeshProUGUI loseReasonText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button levelSelectButtonLose;

        private int currentLevel = 1;
        private int currentCoins = 0;
        private int customersServed = 0;
        private int customersLost = 0;
        private int targetCustomers = 4;
        private float roundTimer = 90f;
        private bool isGameActive = false;
        private bool isPaused = false;
        private bool timerWarningStarted = false;
        private Coroutine spawnCoroutine;

        public int CurrentLevel => currentLevel;
        public int CurrentCoins => currentCoins;
        public int CustomersServed => customersServed;
        public float RoundTimer => roundTimer;
        public bool IsGameActive => isGameActive;
        public bool IsPaused => isPaused;

        public void SetPaused(bool paused)
        {
            isPaused = paused;
        }

        private void Awake()
        {
            Instance = this;
            EnsureMenuSprites();

            if (GameScenes.SelectedLevel >= 2 || SaveSystem.HasPendingLoad)
            {
                if (dialogueManager != null)
                {
                    dialogueManager.StopAllCoroutines();
                    dialogueManager.enabled = false;
                }
                SetGroup(dialogueGroup, 0f, false);
            }
        }

        private void EnsureMenuSprites()
        {
            if (menuSprites != null && menuSprites.Length == 9 && menuSprites[0] != null) return;

            menuSprites = new Sprite[9];
#if UNITY_EDITOR
            menuSprites[(int)MenuId.Salad] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Background/AsetLevel1/Crops/salad_cutout.png")
                ?? UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/salad.png");
            menuSprites[(int)MenuId.JusJambu] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Background/AsetLevel1/Crops/juice_crop.png")
                ?? UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/jus_jambu.png");
            menuSprites[(int)MenuId.Sandwich] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/sendwich.png")
                ?? UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/sandwich_144cfc9c45cf02cc8c66575c0a169dfb.jpg");
            menuSprites[(int)MenuId.Susu] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/susu_gelas.png");
            menuSprites[(int)MenuId.Nasi] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/nasi_piring.png");
            menuSprites[(int)MenuId.Ayam] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/ayam_masak.png");
            menuSprites[(int)MenuId.Sayur] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/sayur_masak.png");
            menuSprites[(int)MenuId.DessertYogurt] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/yogurt_stroberi.png");
            menuSprites[(int)MenuId.RiceBallAyamTeriyaki] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FoodAndDrink/rice ball.png");

            if (customerSprite == null)
            {
                customerSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/childcustomer.png");
            }
#endif
        }

        private void Start()
        {
            currentLevel = GameScenes.SelectedLevel > 0 ? GameScenes.SelectedLevel : 1;
            StyleTopHudLikeMainMenu();
            SetupLevelTargets();
            UpdateStationVisibility();

            SetGroup(gameplayGroup, 0f, false);
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);

            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);
            if (levelSelectButtonWin != null) levelSelectButtonWin.onClick.AddListener(OnLevelSelectClicked);
            if (levelSelectButtonLose != null) levelSelectButtonLose.onClick.AddListener(OnLevelSelectClicked);

            bool loadedFromSave = false;
            if (SaveSystem.HasPendingLoad)
            {
                SaveSystem.SlotData loaded = SaveSystem.PendingLoadData;
                SaveSystem.ClearPendingLoad();
                currentCoins = loaded.Coins;
                customersServed = Mathf.Clamp(loaded.CustomersServed, 0, Mathf.Max(0, targetCustomers - 1));
                if (loaded.RoundTimer > 1f)
                {
                    roundTimer = loaded.RoundTimer;
                }
                loadedFromSave = true;
                UpdateHud();
            }

            if (!loadedFromSave && currentLevel == 1 && dialogueManager != null)
            {
                dialogueManager.DialogueCompleted += StartGame;
            }
            else
            {
                if (dialogueManager != null)
                {
                    dialogueManager.StopAllCoroutines();
                    dialogueManager.enabled = false;
                }
                StartGameInternal(!loadedFromSave);
            }

            if (customerSlots != null)
            {
                foreach (var slot in customerSlots)
                {
                    if (slot != null)
                    {
                        slot.OnOrderServed += HandleOrderServed;
                        slot.OnCustomerLeft += HandleCustomerLeft;
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (dialogueManager != null)
            {
                dialogueManager.DialogueCompleted -= StartGame;
            }
        }

        private void UpdateStationVisibility()
        {
            SetObjectsActive(level2Objects, currentLevel >= 2);
            SetObjectsActive(level3Objects, currentLevel >= 3);
            SetObjectsActive(level4Objects, currentLevel >= 4);
        }

        private static void SetObjectsActive(GameObject[] list, bool active)
        {
            if (list == null) return;
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i] != null)
                {
                    list[i].SetActive(active);
                }
            }
        }

        private void SetupLevelTargets()
        {
            switch (currentLevel)
            {
                case 1:
                    targetCustomers = 4;
                    roundTimer = 75f;
                    break;
                case 2:
                    targetCustomers = 5;
                    roundTimer = 85f;
                    break;
                case 3:
                    targetCustomers = 6;
                    roundTimer = 95f;
                    break;
                case 4:
                    targetCustomers = 7;
                    roundTimer = 105f;
                    break;
                default:
                    targetCustomers = 8;
                    roundTimer = 120f;
                    break;
            }

            UpdateHud();
        }

        public void StartGame()
        {
            StartGameInternal(true);
        }

        private void StartGameInternal(bool showRecipeBook)
        {
            if (isGameActive) return;

            isGameActive = true;
            if (dialogueManager != null)
            {
                dialogueManager.StopAllCoroutines();
                dialogueManager.enabled = false;
            }
            SetGroup(dialogueGroup, 0f, false);
            SetGroup(gameplayGroup, 1f, true);
            RecipeBookUI recipeBook = RecipeBookUI.EnsureOnGameplay(gameplayGroup);
            PauseMenuUI.EnsureOnGameplay(gameplayGroup);
            if (showRecipeBook && recipeBook != null)
            {
                recipeBook.Show(null);
            }

            UpdateHud();
            spawnCoroutine = StartCoroutine(SpawnCustomerRoutine());
        }

        private void Update()
        {
            if (!isGameActive || isPaused) return;

            roundTimer -= Time.deltaTime;
            if (roundTimer <= 15f && roundTimer > 0f && !timerWarningStarted)
            {
                timerWarningStarted = true;
                AudioManager.EnsureInstance().StartTimerWarning();
            }

            if (roundTimer <= 0f)
            {
                roundTimer = 0f;
                GameOver("Waktu ronde telah habis!");
            }

            if (customerSlots != null)
            {
                foreach (var slot in customerSlots)
                {
                    if (slot != null && slot.IsOccupied)
                    {
                        slot.TickPatience(Time.deltaTime);
                    }
                }
            }

            UpdateHud();
        }

        private IEnumerator SpawnCustomerRoutine()
        {
            yield return new WaitForSeconds(0.8f);

            while (isGameActive)
            {
                if (isPaused)
                {
                    yield return null;
                    continue;
                }

                TrySpawnCustomer();
                float delay = Random.Range(customerSpawnIntervalMin, customerSpawnIntervalMax);
                float elapsed = 0f;
                while (elapsed < delay && isGameActive)
                {
                    if (!isPaused)
                    {
                        elapsed += Time.deltaTime;
                    }
                    yield return null;
                }
            }
        }

        private void TrySpawnCustomer()
        {
            if (!isGameActive) return;

            CustomerSlot emptySlot = null;
            if (customerSlots != null)
            {
                foreach (var slot in customerSlots)
                {
                    if (slot != null && !slot.IsOccupied)
                    {
                        emptySlot = slot;
                        break;
                    }
                }
            }

            if (emptySlot == null) return;

            IReadOnlyList<MenuId> unlocked = MenuCatalog.GetMenusForLevel(currentLevel);
            if (unlocked == null || unlocked.Count == 0) return;

            // Level 2 ke atas: pelanggan yang tadinya memesan Sayur sekarang memesan Sandwich.
            List<MenuId> orderPool = new List<MenuId>(unlocked.Count);
            for (int i = 0; i < unlocked.Count; i++)
            {
                MenuId menu = unlocked[i];
                if (currentLevel >= 2 && menu == MenuId.Sayur)
                {
                    menu = MenuId.Sandwich;
                }

                // Level 4 ke atas: pelanggan yang tadinya memesan Nasi sekarang memesan Rice Ball Ayam Teriyaki.
                if (currentLevel >= 4 && menu == MenuId.Nasi)
                {
                    menu = MenuId.RiceBallAyamTeriyaki;
                }

                if (!orderPool.Contains(menu))
                {
                    orderPool.Add(menu);
                }
            }

            MenuId randomMenu = orderPool[Random.Range(0, orderPool.Count)];
            Sprite orderSprite = GetMenuSprite(randomMenu);

            emptySlot.SpawnCustomer(randomMenu, customerPatienceDuration, orderSprite, customerSprite);
        }

        public bool TryServeDish(MenuId dish, Component source = null, Sprite overrideSprite = null)
        {
            if (!isGameActive || customerSlots == null) return false;

            CustomerSlot targetSlot = null;
            foreach (var slot in customerSlots)
            {
                if (slot != null && slot.IsOccupied && slot.CurrentOrder == dish)
                {
                    targetSlot = slot;
                    break;
                }
            }

            if (targetSlot == null) return false;

            if (source != null)
            {
                targetSlot.ReserveForServe();
                FoodFlyAnimator.Fly(
                    source,
                    targetSlot.ServeTargetTransform,
                    overrideSprite,
                    onArrived: () =>
                    {
                        if (targetSlot != null)
                        {
                            targetSlot.ServeOrder();
                        }
                    });
            }
            else
            {
                targetSlot.ServeOrder();
            }

            return true;
        }

        private void HandleOrderServed(CustomerSlot slot)
        {
            if (!isGameActive) return;

            customersServed++;
            currentCoins += 25;
            UpdateHud();
        }

        private void HandleCustomerLeft(CustomerSlot slot, bool wasSatisfied)
        {
            if (!isGameActive) return;

            if (wasSatisfied)
            {
                if (customersServed >= targetCustomers)
                {
                    LevelVictory();
                }
            }
            else
            {
                customersLost++;
                UpdateHud();

                if (customersLost >= 3)
                {
                    GameOver("3 Pelanggan kecewa dan kabur!");
                }
            }
        }

        public Sprite GetMenuSprite(MenuId menu)
        {
            EnsureMenuSprites();
            int index = (int)menu;
            if (menuSprites != null && index >= 0 && index < menuSprites.Length)
            {
                return menuSprites[index];
            }
            return null;
        }

        private void UpdateHud()
        {
            if (levelTitleText != null)
            {
                levelTitleText.text = $"LEVEL {currentLevel}";
            }

            if (scoreText != null)
            {
                scoreText.text = $"{currentCoins} KOIN";
            }

            if (timerText != null)
            {
                int sec = Mathf.CeilToInt(roundTimer);
                timerText.text = $"{sec / 60:00}:{sec % 60:00}";
            }

            if (customerCountText != null)
            {
                customerCountText.text = $"PESANAN: {customersServed}/{targetCustomers}";
            }
        }

        private void StyleTopHudLikeMainMenu()
        {
            Transform topHud = levelTitleText != null ? levelTitleText.transform.parent : null;
            if (topHud == null) return;

            Image topHudBg = topHud.GetComponent<Image>();
            if (topHudBg != null)
            {
                topHudBg.color = new Color(0.20f, 0.10f, 0.04f, 0.72f);
            }

            HorizontalLayoutGroup hlg = topHud.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null)
            {
                hlg = topHud.gameObject.AddComponent<HorizontalLayoutGroup>();
            }
            hlg.padding = new RectOffset(24, 24, 10, 10);
            hlg.spacing = 16f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            Sprite badgeSprite = null;
            TMP_FontAsset mainMenuFont = null;
#if UNITY_EDITOR
            badgeSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/btn_normal.png")
                ?? UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/panel_cream.png");
            mainMenuFont = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset");
#endif

            Color textBrown = new Color(0.30f, 0.14f, 0.03f, 1f);
            WrapHudLabelInBadge(topHud, levelTitleText, "LevelBadge", badgeSprite, mainMenuFont, textBrown, 1f);
            WrapHudLabelInBadge(topHud, timerText, "TimerBadge", badgeSprite, mainMenuFont, textBrown, 1f);
            WrapHudLabelInBadge(topHud, scoreText, "ScoreBadge", badgeSprite, mainMenuFont, textBrown, 1f);
            WrapHudLabelInBadge(topHud, customerCountText, "OrderBadge", badgeSprite, mainMenuFont, textBrown, 1.25f);
        }

        private static void WrapHudLabelInBadge(
            Transform topHud,
            TextMeshProUGUI label,
            string badgeName,
            Sprite badgeSprite,
            TMP_FontAsset font,
            Color textColor,
            float flexWeight)
        {
            if (label == null) return;

            GameObject badge = new GameObject(badgeName, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badge.transform.SetParent(topHud, false);

            Image bg = badge.GetComponent<Image>();
            if (badgeSprite != null)
            {
                bg.sprite = badgeSprite;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = new Color(1f, 0.96f, 0.86f, 1f);
            }

            LayoutElement le = badge.GetComponent<LayoutElement>();
            le.flexibleWidth = flexWeight;
            le.minWidth = 170f;
            le.preferredHeight = 52f;

            label.transform.SetParent(badge.transform, false);
            RectTransform rt = label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(12f, 4f);
            rt.offsetMax = new Vector2(-12f, -4f);

            label.color = textColor;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 18f;
            label.fontSizeMax = 28f;
            if (font != null)
            {
                label.font = font;
            }

            Shadow shadow = label.GetComponent<Shadow>() ?? label.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            shadow.effectColor = new Color(1f, 1f, 1f, 0.45f);
        }

        private void LevelVictory()
        {
            isGameActive = false;
            if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
            AudioManager.EnsureInstance().StopTimerWarning();

            // Tandai level ini sebagai selesai sehingga level berikutnya terbuka di Level Select.
            GameScenes.UnlockLevel(currentLevel);

            if (winPanel != null)
            {
                winPanel.SetActive(true);
                if (winScoreText != null)
                {
                    winScoreText.text = $"Hebat! Kamu melayani {customersServed} pelanggan dan mendapatkan {currentCoins} Koin!";
                }
            }
        }

        private void GameOver(string reason)
        {
            isGameActive = false;
            if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
            AudioManager.EnsureInstance().StopTimerWarning();

            if (losePanel != null)
            {
                losePanel.SetActive(true);
                if (loseReasonText != null)
                {
                    loseReasonText.text = reason;
                }
            }
        }

        private void OnNextLevelClicked()
        {
            if (currentLevel < MenuCatalog.MaxLevel)
            {
                GameScenes.SelectedLevel = currentLevel + 1;
                GameScenes.LoadGameplay();
            }
            else
            {
                GameScenes.LoadLevelSelect();
            }
        }

        private void OnRetryClicked()
        {
            GameScenes.SelectedLevel = currentLevel;
            GameScenes.LoadGameplay();
        }

        private void OnLevelSelectClicked()
        {
            GameScenes.LoadLevelSelect();
        }

        private static void SetGroup(CanvasGroup group, float alpha, bool interactable)
        {
            if (group == null) return;
            group.alpha = alpha;
            group.interactable = interactable;
            group.blocksRaycasts = interactable;
        }
    }
}
