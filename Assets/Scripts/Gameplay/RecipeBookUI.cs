using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Buku Resep Bergambar otomatis di gameplay.
    /// Menampilkan resep dalam bentuk foto bahan -> alat -> hasil jadi agar pemain langsung paham.
    /// </summary>
    public class RecipeBookUI : MonoBehaviour
    {
        public static RecipeBookUI Instance { get; private set; }

        private struct RecipeItemVisual
        {
            public Sprite Sprite;
            public string Label;

            public RecipeItemVisual(Sprite sprite, string label)
            {
                Sprite = sprite;
                Label = label;
            }
        }

        private GameObject modalRoot;
        private RectTransform contentRoot;
        private Button openButton;
        private readonly Dictionary<MenuId, Image> rowBackgrounds = new Dictionary<MenuId, Image>();
        private readonly Dictionary<MenuId, RectTransform> rowRects = new Dictionary<MenuId, RectTransform>();

        private JuiceStation juiceStation;
        private AssemblyStation assemblyStation;
        private DrinkAndDessertStation drinkStation;
        private RiceStation riceStation;
        private StoveStation stoveStation;
        private int builtForLevel = -1;

        private static readonly Color CardBgNormal = new Color(1f, 0.98f, 0.94f, 1f);
        private static readonly Color CardBgHighlight = new Color(1f, 0.93f, 0.72f, 1f);

        public static RecipeBookUI EnsureOnGameplay(CanvasGroup gameplayGroup)
        {
            if (Instance != null) return Instance;
            if (gameplayGroup == null) return null;

            RecipeBookUI existing = gameplayGroup.GetComponentInChildren<RecipeBookUI>(true);
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }

            GameObject host = new GameObject("RecipeBookUI", typeof(RectTransform));
            host.transform.SetParent(gameplayGroup.transform, false);
            RectTransform rt = (RectTransform)host.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            RecipeBookUI ui = host.AddComponent<RecipeBookUI>();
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

        public void Show(MenuId? highlightMenu = null)
        {
            if (modalRoot == null) BuildUI();

            int level = RestaurantGameManager.Instance != null ? RestaurantGameManager.Instance.CurrentLevel : 1;
            if (builtForLevel != level)
            {
                RebuildRecipeRows(level);
            }

            foreach (var kvp in rowBackgrounds)
            {
                if (kvp.Value != null)
                {
                    bool isTarget = highlightMenu.HasValue && kvp.Key == highlightMenu.Value;
                    kvp.Value.color = isTarget ? CardBgHighlight : CardBgNormal;
                }
            }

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
            modalRoot = new GameObject("RecipeModal", typeof(RectTransform), typeof(Image), typeof(Button));
            modalRoot.transform.SetParent(transform, false);
            RectTransform modalRt = (RectTransform)modalRoot.transform;
            modalRt.anchorMin = Vector2.zero;
            modalRt.anchorMax = Vector2.one;
            modalRt.offsetMin = Vector2.zero;
            modalRt.offsetMax = Vector2.zero;

            Image backdrop = modalRoot.GetComponent<Image>();
            backdrop.color = new Color(0.08f, 0.05f, 0.03f, 0.65f);
            Button backdropBtn = modalRoot.GetComponent<Button>();
            backdropBtn.transition = Selectable.Transition.None;
            backdropBtn.onClick.AddListener(Hide);

            // Panel utama (hampir full layar dengan margin di sekelilingnya)
            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(Button));
            panel.transform.SetParent(modalRoot.transform, false);
            RectTransform panelRt = (RectTransform)panel.transform;
            panelRt.anchorMin = new Vector2(0.06f, 0.06f);
            panelRt.anchorMax = new Vector2(0.94f, 0.94f);
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            Image panelImg = panel.GetComponent<Image>();
            panelImg.color = new Color(0.98f, 0.94f, 0.85f, 1f);
            // Menahan klik di dalam panel agar tidak menutup backdrop.
            panel.GetComponent<Button>().transition = Selectable.Transition.None;

            // Header
            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(panel.transform, false);
            RectTransform headerRt = (RectTransform)header.transform;
            headerRt.anchorMin = new Vector2(0f, 1f);
            headerRt.anchorMax = new Vector2(1f, 1f);
            headerRt.pivot = new Vector2(0.5f, 1f);
            headerRt.anchoredPosition = Vector2.zero;
            headerRt.sizeDelta = new Vector2(0f, 92f);
            header.GetComponent<Image>().color = new Color(0.86f, 0.52f, 0.18f, 1f);

            TextMeshProUGUI titleTxt = CreateText(
                header.transform,
                "Title",
                "BUKU RESEP DAPUR",
                30f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Left);
            RectTransform titleRt = titleTxt.rectTransform;
            titleRt.anchorMin = new Vector2(0f, 0.45f);
            titleRt.anchorMax = new Vector2(0.85f, 0.95f);
            titleRt.offsetMin = new Vector2(28f, 0f);
            titleRt.offsetMax = Vector2.zero;

            TextMeshProUGUI subTxt = CreateText(
                header.transform,
                "Subtitle",
                "Gabungkan bahan dari kiri ke kanan, lalu tap hasil jadi ke pelanggan!",
                16f,
                FontStyles.Normal,
                new Color(1f, 0.96f, 0.88f, 1f),
                TextAlignmentOptions.Left);
            RectTransform subRt = subTxt.rectTransform;
            subRt.anchorMin = new Vector2(0f, 0.08f);
            subRt.anchorMax = new Vector2(0.85f, 0.48f);
            subRt.offsetMin = new Vector2(28f, 0f);
            subRt.offsetMax = Vector2.zero;

            // Tombol tutup (X)
            GameObject closeGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(header.transform, false);
            RectTransform closeRt = (RectTransform)closeGo.transform;
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.pivot = new Vector2(1f, 0.5f);
            closeRt.anchoredPosition = new Vector2(-20f, 0f);
            closeRt.sizeDelta = new Vector2(52f, 52f);
            closeGo.GetComponent<Image>().color = new Color(0.75f, 0.22f, 0.18f, 1f);
            closeGo.GetComponent<Button>().onClick.AddListener(Hide);

            TextMeshProUGUI closeTxt = CreateText(closeGo.transform, "X", "X", 26f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
            StretchFull(closeTxt.rectTransform);

            // Area ScrollView
            GameObject scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(Mask));
            scrollGo.transform.SetParent(panel.transform, false);
            RectTransform scrollRt = (RectTransform)scrollGo.transform;
            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(20f, 84f);
            scrollRt.offsetMax = new Vector2(-20f, -104f);
            scrollGo.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.02f);
            scrollGo.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            contentRoot = (RectTransform)contentGo.transform;
            contentRoot.anchorMin = new Vector2(0f, 1f);
            contentRoot.anchorMax = new Vector2(1f, 1f);
            contentRoot.pivot = new Vector2(0.5f, 1f);
            contentRoot.anchoredPosition = Vector2.zero;
            contentRoot.sizeDelta = Vector2.zero;

            VerticalLayoutGroup vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentGo.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollGo.GetComponent<ScrollRect>();
            sr.viewport = scrollRt;
            sr.content = contentRoot;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 25f;

            // Tombol Mulai / Tutup di bagian bawah panel
            GameObject startGo = new GameObject("StartCookingButton", typeof(RectTransform), typeof(Image), typeof(Button));
            startGo.transform.SetParent(panel.transform, false);
            RectTransform startRt = (RectTransform)startGo.transform;
            startRt.anchorMin = new Vector2(0.5f, 0f);
            startRt.anchorMax = new Vector2(0.5f, 0f);
            startRt.pivot = new Vector2(0.5f, 0f);
            startRt.anchoredPosition = new Vector2(0f, 16f);
            startRt.sizeDelta = new Vector2(240f, 52f);
            startGo.GetComponent<Image>().color = new Color(0.24f, 0.68f, 0.30f, 1f);
            startGo.GetComponent<Button>().onClick.AddListener(Hide);

            TextMeshProUGUI startTxt = CreateText(
                startGo.transform,
                "Label",
                "MULAI MASAK!",
                22f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center);
            StretchFull(startTxt.rectTransform);

            modalRoot.SetActive(false);
        }

        private Button CreateHudButton()
        {
            GameObject btnGo = new GameObject("RecipeBookButton", typeof(RectTransform), typeof(Image), typeof(Button));

            Transform topHud = FindTopHudTransform();
            if (topHud != null)
            {
                btnGo.transform.SetParent(topHud, false);
                LayoutElement le = btnGo.AddComponent<LayoutElement>();
                le.preferredWidth = 155f;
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
                rt.anchoredPosition = new Vector2(-24f, -12f);
                rt.sizeDelta = new Vector2(148f, 50f);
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
            btn.onClick.AddListener(() => Show(null));

            TextMeshProUGUI label = CreateText(
                btnGo.transform,
                "Label",
                "RESEP",
                24f,
                FontStyles.Bold,
                new Color(0.30f, 0.14f, 0.03f, 1f),
                TextAlignmentOptions.Center);
            TMP_FontAsset mainFont = LoadMainMenuFont();
            if (mainFont != null) label.font = mainFont;
            StretchFull(label.rectTransform);
            return btn;
        }

        private Transform FindTopHudTransform()
        {
            if (transform.parent == null) return null;
            Transform topHud = transform.parent.Find("TopHUD");
            return topHud;
        }

        private void CacheStations()
        {
            if (juiceStation == null) juiceStation = FindObjectOfType<JuiceStation>(true);
            if (assemblyStation == null) assemblyStation = FindObjectOfType<AssemblyStation>(true);
            if (drinkStation == null) drinkStation = FindObjectOfType<DrinkAndDessertStation>(true);
            if (riceStation == null) riceStation = FindObjectOfType<RiceStation>(true);
            if (stoveStation == null) stoveStation = FindObjectOfType<StoveStation>(true);
        }

        private void RebuildRecipeRows(int level)
        {
            builtForLevel = level;
            CacheStations();

            rowBackgrounds.Clear();
            rowRects.Clear();

            for (int i = contentRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(contentRoot.GetChild(i).gameObject);
            }

            IReadOnlyList<MenuId> menus = MenuCatalog.GetMenusForLevel(level);
            foreach (MenuId menu in menus)
            {
                CreateRecipeRow(menu);
            }
        }

        private void CreateRecipeRow(MenuId menu)
        {
            List<RecipeItemVisual> steps;
            RecipeItemVisual result;
            BuildVisualRecipe(menu, out steps, out result);

            GameObject row = new GameObject($"Recipe_{menu}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(contentRoot, false);
            RectTransform rowRt = (RectTransform)row.transform;
            rowRt.sizeDelta = new Vector2(0f, 148f);

            Image rowBg = row.GetComponent<Image>();
            rowBg.color = CardBgNormal;
            rowBackgrounds[menu] = rowBg;
            rowRects[menu] = rowRt;

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(18, 18, 10, 10);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // Nama Menu di sisi kiri
            TextMeshProUGUI menuTitle = CreateText(
                row.transform,
                "MenuName",
                GetMenuDisplayName(menu),
                24f,
                FontStyles.Bold,
                new Color(0.28f, 0.16f, 0.08f, 1f),
                TextAlignmentOptions.Left);
            menuTitle.rectTransform.sizeDelta = new Vector2(210f, 100f);

            // Foto bahan / alat
            for (int i = 0; i < steps.Count; i++)
            {
                if (i > 0)
                {
                    CreateSymbol(row.transform, "+");
                }
                CreatePhotoChip(row.transform, steps[i].Sprite, steps[i].Label);
            }

            // Panah hasil
            CreateSymbol(row.transform, "=");

            // Foto hasil jadi
            CreatePhotoChip(row.transform, result.Sprite, result.Label, isResult: true);
        }

        private void CreatePhotoChip(Transform parent, Sprite sprite, string caption, bool isResult = false)
        {
            GameObject chip = new GameObject("Chip", typeof(RectTransform), typeof(Image));
            chip.transform.SetParent(parent, false);
            RectTransform chipRt = (RectTransform)chip.transform;
            chipRt.sizeDelta = new Vector2(130f, 120f);

            Image chipBg = chip.GetComponent<Image>();
            chipBg.color = isResult
                ? new Color(0.80f, 0.93f, 0.78f, 1f)
                : new Color(0.89f, 0.80f, 0.67f, 1f);

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(chip.transform, false);
            RectTransform iconRt = (RectTransform)iconGo.transform;
            iconRt.anchorMin = new Vector2(0.5f, 1f);
            iconRt.anchorMax = new Vector2(0.5f, 1f);
            iconRt.pivot = new Vector2(0.5f, 1f);
            iconRt.anchoredPosition = new Vector2(0f, -10f);
            iconRt.sizeDelta = new Vector2(110f, 100f);

            Image iconImg = iconGo.GetComponent<Image>();
            Sprite tightSprite = SpriteCropper.GetTightSprite(sprite);
            iconImg.sprite = tightSprite;
            iconImg.preserveAspect = true;
            iconImg.enabled = tightSprite != null;

            TextMeshProUGUI cap = CreateText(
                chip.transform,
                "Caption",
                caption,
                13f,
                isResult ? FontStyles.Bold : FontStyles.Normal,
                new Color(0.22f, 0.14f, 0.08f, 1f),
                TextAlignmentOptions.Center);
            RectTransform capRt = cap.rectTransform;
            capRt.anchorMin = new Vector2(0f, 0f);
            capRt.anchorMax = new Vector2(1f, 0f);
            capRt.pivot = new Vector2(0.5f, 0f);
            capRt.anchoredPosition = new Vector2(0f, 4f);
            capRt.sizeDelta = new Vector2(-4f, 28f);
        }

        private void CreateSymbol(Transform parent, string symbol)
        {
            TextMeshProUGUI txt = CreateText(
                parent,
                "Symbol",
                symbol,
                28f,
                FontStyles.Bold,
                new Color(0.55f, 0.32f, 0.12f, 1f),
                TextAlignmentOptions.Center);
            txt.rectTransform.sizeDelta = new Vector2(28f, 80f);
        }

        private void BuildVisualRecipe(MenuId menu, out List<RecipeItemVisual> steps, out RecipeItemVisual result)
        {
            steps = new List<RecipeItemVisual>();
            RestaurantGameManager gm = RestaurantGameManager.Instance;
            Sprite resultSprite = gm != null ? gm.GetMenuSprite(menu) : null;

            switch (menu)
            {
                case MenuId.JusJambu:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(juiceStation != null ? juiceStation.GuavaSprite : null, "Assets/Sprites/Tools/jus_jambu.png"),
                        "Jambu"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(juiceStation != null ? juiceStation.BlenderSprite : null, "Assets/Sprites/Tools/animasi_blender_berhenti.png"),
                        "Blender"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (juiceStation != null ? juiceStation.JuiceSprite : null), "Assets/Sprites/FoodAndDrink/jus_jambu.png"),
                        "Jus Jambu");
                    break;

                case MenuId.Salad:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.LettuceSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_selada.png"),
                        "Selada"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.TomatoSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_tomat.png"),
                        "Tomat"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (assemblyStation != null ? assemblyStation.SaladSprite : null), "Assets/Sprites/FoodAndDrink/salad.png"),
                        "Salad");
                    break;

                case MenuId.Sandwich:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.BreadSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_roti.png"),
                        "Roti"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.EggSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_telur.png"),
                        "Telur"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.TomatoSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_tomat.png"),
                        "Tomat"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(assemblyStation != null ? assemblyStation.LettuceSprite : null, "Assets/Sprites/FoodAndDrink/sandwich_selada.png"),
                        "Selada/Timun"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (assemblyStation != null ? assemblyStation.SandwichSprite : null), "Assets/Sprites/FoodAndDrink/sendwich.png"),
                        "Sandwich");
                    break;

                case MenuId.Susu:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(drinkStation != null ? drinkStation.MilkDispenserSprite : null, "Assets/Sprites/Tools/kulkas.png", "Assets/Sprites/FoodAndDrink/susu_gelas.png"),
                        "Tap Susu"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (drinkStation != null ? drinkStation.MilkGlassSprite : null), "Assets/Sprites/FoodAndDrink/susu_gelas.png"),
                        "Susu");
                    break;

                case MenuId.Nasi:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(riceStation != null ? riceStation.RiceBowlSprite : null, "Assets/Sprites/FoodAndDrink/rice_ball_nasi_di_baskom.png"),
                        "Baskom Nasi"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (riceStation != null ? riceStation.RicePlateSprite : null), "Assets/Sprites/FoodAndDrink/nasi_piring.png"),
                        "Nasi");
                    break;

                case MenuId.Ayam:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(stoveStation != null ? stoveStation.RawChickenSprite : null, "Assets/Sprites/FoodAndDrink/ayam_mentah.png"),
                        "Ayam Mentah"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (stoveStation != null ? stoveStation.CookedChickenSprite : null), "Assets/Sprites/FoodAndDrink/ayam_masak.png"),
                        "Ayam Matang");
                    break;

                case MenuId.Sayur:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(stoveStation != null ? stoveStation.RawSpinachSprite : null, "Assets/Sprites/FoodAndDrink/sayur_bayam.png"),
                        "Bayam"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (stoveStation != null ? stoveStation.CookedVeggieSprite : null), "Assets/Sprites/FoodAndDrink/sayur_masak.png"),
                        "Sayur");
                    break;

                case MenuId.DessertYogurt:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(drinkStation != null ? drinkStation.YogurtBaseSprite : null, "Assets/Sprites/FoodAndDrink/dessert_yogurt.png"),
                        "Cup Yogurt"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(drinkStation != null ? drinkStation.StrawberrySprite : null, "Assets/Sprites/FoodAndDrink/dessert_yogurt_stroberry.png"),
                        "Stroberi"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(drinkStation != null ? drinkStation.BlueberrySprite : null, "Assets/Sprites/FoodAndDrink/dessert_yogurt_blueberry.png"),
                        "Blueberry"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (drinkStation != null ? drinkStation.YogurtReadySprite : null), "Assets/Sprites/FoodAndDrink/yogurt_stroberi.png"),
                        "Yogurt");
                    break;

                case MenuId.RiceBallAyamTeriyaki:
                    steps.Add(new RecipeItemVisual(
                        FirstValid(stoveStation != null ? stoveStation.CookedChickenSprite : null, "Assets/Sprites/FoodAndDrink/ayam_masak.png"),
                        "Ayam Matang"));
                    steps.Add(new RecipeItemVisual(
                        FirstValid(riceStation != null ? riceStation.RiceBowlSprite : null, "Assets/Sprites/FoodAndDrink/rice_ball_nasi_di_baskom.png"),
                        "Baskom Nasi"));
                    result = new RecipeItemVisual(
                        FirstValid(resultSprite ?? (riceStation != null ? riceStation.RiceBallSprite : null), "Assets/Sprites/FoodAndDrink/rice ball.png"),
                        "Rice Ball");
                    break;

                default:
                    result = new RecipeItemVisual(resultSprite, menu.ToString());
                    break;
            }
        }

        private static Sprite FirstValid(Sprite primary, params string[] fallbackPaths)
        {
            if (primary != null) return primary;
            if (fallbackPaths == null) return null;

            for (int i = 0; i < fallbackPaths.Length; i++)
            {
                Sprite loaded = LoadAssetSprite(fallbackPaths[i]);
                if (loaded != null) return loaded;
            }
            return null;
        }

        private static Sprite LoadAssetSprite(string assetPath)
        {
#if UNITY_EDITOR
            // Coba muat langsung sebagai Sprite (aset yang importer-nya sudah disetel ke Sprite).
            Sprite s = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (s != null) return s;

            // Fallback: aset mungkin diimpor sebagai Texture2D (Default). Buat Sprite dari teksturnya
            // agar gambar tetap tampil di Buku Resep tanpa harus mengubah importer setiap file.
            var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(assetPath);
            if (tex != null)
            {
                return UnityEngine.Sprite.Create(
                    tex,
                    new UnityEngine.Rect(0f, 0f, tex.width, tex.height),
                    new UnityEngine.Vector2(0.5f, 0.5f));
            }
            return null;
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

        private static string GetMenuDisplayName(MenuId menu)
        {
            switch (menu)
            {
                case MenuId.Salad: return "Salad Segar";
                case MenuId.JusJambu: return "Jus Jambu";
                case MenuId.Sandwich: return "Sandwich";
                case MenuId.Susu: return "Segelas Susu";
                case MenuId.Nasi: return "Nasi Putih";
                case MenuId.Ayam: return "Ayam Panggang";
                case MenuId.Sayur: return "Sayur Bayam";
                case MenuId.DessertYogurt: return "Dessert Yogurt";
                case MenuId.RiceBallAyamTeriyaki: return "Rice Ball\nTeriyaki";
                default: return menu.ToString();
            }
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
            tmp.enableWordWrapping = true;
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
