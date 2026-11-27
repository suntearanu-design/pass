using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MasakMasak.Gameplay;

namespace MasakMasak.EditorTools
{
    public static class RestaurantSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Gameplay.unity";
        private const string FontPath = "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset";
        private const string PanelPath = "Assets/UI/panel_cream.png";
        private const string CropFolder = "Assets/Background/AsetLevel1/Crops";
        private const string SpritesRoot = "Assets/Sprites";
        private const string AsetFolder = "Assets/Background/AsetLevel1";

        private static readonly Vector2 ArtSize = new Vector2(735f, 339f);

        [MenuItem("Tools/MasakMasak/Build Full Restaurant Game Scene %#b")]
        public static void BuildScene()
        {
            Level1AssetImporter.Import();
            EnsureMilkSprite();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
            }

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            DialogueManager dialogueManager = Object.FindObjectOfType<DialogueManager>();
            CanvasGroup dialogueGroup = EnsureDialogueGroup(canvas.transform);

            // Clean up old cooking UIs
            GameObject oldUi1 = GameObject.Find("Level1CookingUI");
            if (oldUi1 != null) Object.DestroyImmediate(oldUi1);
            GameObject oldUi2 = GameObject.Find("RestaurantGameUI");
            if (oldUi2 != null) Object.DestroyImmediate(oldUi2);

            // Root UI
            GameObject root = new GameObject("RestaurantGameUI", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)root.transform);

            CanvasGroup gameplayGroup = root.GetComponent<CanvasGroup>();
            gameplayGroup.alpha = 1f;

            // Fullscreen Background behind everything
            Sprite bgSprite = LoadSprite(SpritesRoot + "/Backgrounds/bg_restoran.jpg");
            Image fullBg = CreateImage("Background_Full", root.transform, bgSprite, Vector2.zero, Vector2.zero);
            Stretch(fullBg.rectTransform);
            fullBg.preserveAspect = false;
            fullBg.raycastTarget = false;

            // Artboard (735x339) with ArtboardFitter (alignBottom = true)
            GameObject board = new GameObject("Artboard", typeof(RectTransform), typeof(ArtboardFitter));
            board.transform.SetParent(root.transform, false);
            RectTransform boardRt = (RectTransform)board.transform;
            boardRt.sizeDelta = ArtSize;

            ArtboardFitter fitter = board.GetComponent<ArtboardFitter>();
            SetField(fitter, "referenceSize", ArtSize);
            SetField(fitter, "alignBottom", true);
            fitter.Fit();

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            Sprite bubblePanel = AssetDatabase.LoadAssetAtPath<Sprite>(PanelPath);

            // 1. Customers (3 slots placed at dining tables in background)
            Sprite customerSprite = LoadSprite(SpritesRoot + "/Characters/childcustomer.png");
            CustomerSlot[] customerSlots = new CustomerSlot[3];
            float[] slotX = { -195f, 0f, 195f };
            for (int i = 0; i < 3; i++)
            {
                customerSlots[i] = CreateCustomerSlot($"CustomerSlot_{i + 1}", boardRt, new Vector2(slotX[i], 55f), customerSprite, bubblePanel);
            }

            // 2. Counter Base & Green Rim (Placed flush with bottom)
            Sprite mejaSprite = LoadSprite(CropFolder + "/layer_meja_png.png");
            Image meja = CreateImage("CounterTable", boardRt, mejaSprite, new Vector2(735f, 184f), new Vector2(0f, -80f));
            meja.raycastTarget = false;

            Sprite rimSprite = LoadSprite(CropFolder + "/layer_meja_2_png.png");
            Image rim = CreateImage("CounterRim", boardRt, rimSprite, new Vector2(609f, 33f), new Vector2(49.5f, -12.5f));
            rim.raycastTarget = false;

            // 3. Left Station: Baskom Nasi Tanah Liat (Earthen Rice Pot)
            Sprite potSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/rice_ball_nasi_di_baskom.png");
            Image potVisual = CreateFullLayer("PotVisual", boardRt, potSprite);
            Button baskomBtn = CreateTransparentButton("Btn_BaskomNasi", boardRt, new Vector2(100f, 100f), new Vector2(-310f, -35f));

            // Piring Saji Nasi
            Sprite nasiSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/nasi_piring.png");
            Button ricePlateBtn = CreateButton("RicePlateDish", boardRt, nasiSprite, new Vector2(55f, 45f), new Vector2(-226f, -45f));
            ricePlateBtn.gameObject.SetActive(false);

            Sprite riceBallSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/rice ball.png");

            // 4. Kompor 2 Tungku
            Sprite komporSprite = LoadSprite(CropFolder + "/layer_kompor_png.png");
            Image kompor = CreateImage("Kompor", boardRt, komporSprite, new Vector2(181f, 62f), new Vector2(-127.5f, -61.5f));
            kompor.raycastTarget = false;

            Button burner1 = CreateTransparentButton("Burner_1", boardRt, new Vector2(55f, 55f), new Vector2(-160f, -61.5f));
            Button burner2 = CreateTransparentButton("Burner_2", boardRt, new Vector2(55f, 55f), new Vector2(-95f, -61.5f));

            // Baki Bahan Mentah (Abu-abu bawah kompor)
            Sprite bakiMentahSprite = LoadSprite(CropFolder + "/layer_kulkas_png.png");
            Image bakiMentah = CreateImage("BakiMentah", boardRt, bakiMentahSprite, new Vector2(207f, 78f), new Vector2(-199.5f, -130.5f));
            bakiMentah.raycastTarget = false;

            // Bahan di Baki: Jambu, Ayam Mentah, Telur
            Sprite guavaSprite = LoadSprite(CropFolder + "/guava_crop.png");
            Button guavaBtn = CreateButton("Btn_Jambu", boardRt, guavaSprite, new Vector2(55f, 63f), new Vector2(-277f, -129f));

            // Jambu bisa diseret ke blender (berlaku di level 1-5).
            DraggableIngredient guavaDrag = guavaBtn.gameObject.AddComponent<DraggableIngredient>();

            Sprite rawChickenSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/ayam_mentah.png");
            Image rawChickenVisual = CreateFullLayer("AyamMentahVisual", boardRt, rawChickenSprite);
            Button rawChickenBtn = CreateTransparentButton("Btn_AyamMentah", boardRt, new Vector2(65f, 55f), new Vector2(-198f, -129f));

            Sprite rawEggSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/sandwich_telur.png");
            Image eggVisual = CreateFullLayer("EggVisual", boardRt, rawEggSprite);
            Button eggBtn = CreateTransparentButton("Btn_Telur", boardRt, new Vector2(50f, 55f), new Vector2(-142f, -129f));

            // 5. Center Work Area: Roti Tawar & Talenan Perakitan
            // Roti Tawar di sebelah kiri talenan
            Sprite rotiSprite = LoadSprite(CropFolder + "/roti_from_asset.png");
            Button rotiBtn = CreateButton("Btn_RotiTawar", boardRt, rotiSprite, new Vector2(64f, 73f), new Vector2(-45f, -65f));

            // TALENAN (CUTTING BOARD) - Diposisikan di TENGAH (X = 65), JAUH DARI BLENDER!
            Sprite talenanSprite = LoadSprite(CropFolder + "/layer_talenan_png.png");
            Image talenan = CreateImage("Talenan", boardRt, talenanSprite, new Vector2(177f, 58f), new Vector2(65f, -68f));
            talenan.raycastTarget = false;

            // Salad & Sandwich Jadi di atas Talenan (Jauh dari blender!)
            Sprite saladSprite = LoadSprite(CropFolder + "/salad_cutout.png");
            Button saladDishBtn = CreateButton("SaladDish", boardRt, saladSprite, new Vector2(75f, 75f), new Vector2(65f, -62f));
            saladDishBtn.gameObject.SetActive(false);

            Sprite sandwichSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/sendwich.png") ?? rotiSprite;
            Button sandwichDishBtn = CreateButton("SandwichDish", boardRt, sandwichSprite, new Vector2(68f, 68f), new Vector2(65f, -62f));
            sandwichDishBtn.gameObject.SetActive(false);

            // 6. Rak Bahan Segar (Bawah Talenan)
            Sprite rakSprite = LoadSprite(CropFolder + "/layer_rak_png.png");
            Image rak = CreateImage("RakBahanSegar", boardRt, rakSprite, new Vector2(510f, 303f), new Vector2(102f, -17.5f));
            rak.raycastTarget = false;

            // Bahan-bahan segar di dalam rak:
            // Tomat
            Sprite tomatSprite = LoadSprite(CropFolder + "/icon_tomat.png");
            Button tomatBtn = CreateButton("Btn_Tomat", boardRt, tomatSprite, new Vector2(46f, 46f), new Vector2(35f, -142f));

            // Selada
            Sprite seladaSprite = LoadSprite(CropFolder + "/icon_sayur.png");
            Button seladaBtn = CreateButton("Btn_Selada", boardRt, seladaSprite, new Vector2(46f, 46f), new Vector2(82f, -139f));

            // Bayam
            Sprite bayamSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/sayur_bayam.png");
            Image bayamVisual = CreateFullLayer("BayamVisual", boardRt, bayamSprite);
            Button bayamBtn = CreateTransparentButton("Btn_Bayam", boardRt, new Vector2(50f, 50f), new Vector2(128f, -139f));

            // Timun
            Sprite timunSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/sandwich_timun.png");
            Image timunVisual = CreateFullLayer("TimunVisual", boardRt, timunSprite);
            Button timunBtn = CreateTransparentButton("Btn_Timun", boardRt, new Vector2(60f, 36f), new Vector2(178f, -139f));

            // Stroberi
            Sprite stroberiSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/dessert_yogurt_stroberry.png");
            Image stroberiVisual = CreateFullLayer("StroberiVisual", boardRt, stroberiSprite);
            Button stroberiBtn = CreateTransparentButton("Btn_Stroberi", boardRt, new Vector2(45f, 45f), new Vector2(292f, -141f));

            // Blueberry
            Sprite blueberrySprite = LoadSprite(SpritesRoot + "/FoodAndDrink/dessert_yogurt_blueberry.png");
            Image blueberryVisual = CreateFullLayer("BlueberryVisual", boardRt, blueberrySprite);
            Button blueberryBtn = CreateTransparentButton("Btn_Blueberry", boardRt, new Vector2(45f, 45f), new Vector2(332f, -142f));

            // Rice Ball yang sudah jadi diletakkan di sebelah sandwich (ukuran sama dengan sandwich).
            Button riceBallBtn = CreateButton("RiceBallDish", boardRt, riceBallSprite, new Vector2(68f, 68f), new Vector2(128f, -71f));
            riceBallBtn.gameObject.SetActive(false);

            // 7. Right Station: Minuman, Yogurt & Blender
            // Gelas Jus Jambu (3 slot)
            Sprite jusSprite = LoadSprite(CropFolder + "/juice_crop.png");
            Button[] juiceGlasses = new Button[3];
            Vector2[] juicePos = { new Vector2(175f, -48f), new Vector2(198f, -68f), new Vector2(220f, -68f) };
            for (int j = 0; j < 3; j++)
            {
                juiceGlasses[j] = CreateButton($"JuiceGlass_{j + 1}", boardRt, jusSprite, new Vector2(34f, 52f), juicePos[j]);
                juiceGlasses[j].gameObject.SetActive(false);
            }

            // Cup Yogurt
            Sprite yogurtSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/dessert_yogurt.png");
            Image yogurtCupVisual = CreateFullLayer("YogurtCupVisual", boardRt, yogurtSprite);
            Button yogurtBaseBtn = CreateTransparentButton("Btn_YogurtBase", boardRt, new Vector2(48f, 55f), new Vector2(252f, -45f));

            Sprite yogurtDishSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/yogurt_stroberi.png");
            Sprite yogurtBlueberryDishSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/yogurt_blueberi.png");
            Button yogurtDishBtn = CreateButton("YogurtDish", boardRt, yogurtDishSprite, new Vector2(48f, 52f), new Vector2(252f, -80f));
            yogurtDishBtn.gameObject.SetActive(false);

            // Susu (dipindah ke kiri gelas jus, jauh dari blender).
            Sprite milkSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/susu_gelas.png");
            Button milkDispenserBtn = CreateButton("Btn_MilkDispenser", boardRt, milkSprite, new Vector2(32f, 45f), new Vector2(140f, -14f));
            Button milkGlassBtn = CreateButton("MilkGlassReady", boardRt, milkSprite, new Vector2(32f, 45f), new Vector2(140f, -14f));
            milkGlassBtn.gameObject.SetActive(false);

            // Blender di paling kanan (X = 320)
            Sprite blenderIdle = LoadSprite(CropFolder + "/blender_idle.png");
            Sprite blenderL = LoadSprite(CropFolder + "/blender_left.png");
            Sprite blenderR = LoadSprite(CropFolder + "/blender_right.png");

            Image blenderImg = CreateImage("Blender", boardRt, blenderIdle, new Vector2(95f, 142f), new Vector2(320f, -25f));
            blenderImg.raycastTarget = false;
            BlenderAnimator blenderAnim = blenderImg.gameObject.AddComponent<BlenderAnimator>();
            SetField(blenderAnim, "blenderImage", blenderImg);
            SetField(blenderAnim, "idleSprite", blenderIdle);
            SetField(blenderAnim, "leftSprite", blenderL);
            SetField(blenderAnim, "rightSprite", blenderR);

            // Tempat sampah di bawah roti: semua hidangan jadi bisa diseret ke sini (semua level).
            // Dibuat paling akhir agar tampil di atas meja/rak dan mudah dijadikan target lemparan.
            Sprite trashSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/tempat sampah.png");
            Image trashBin = CreateImage("TrashBin", boardRt, trashSprite, new Vector2(52f, 64f), new Vector2(-45f, -136f));
            trashBin.gameObject.AddComponent<TrashBin>();

            // Wiring Stations
            JuiceStation juiceStation = root.AddComponent<JuiceStation>();
            SetField(juiceStation, "guavaButton", guavaBtn);
            SetField(juiceStation, "blenderAnimator", blenderAnim);
            SetField(juiceStation, "juiceGlasses", juiceGlasses);

            // Drag jambu -> blender.
            SetField(guavaDrag, "dropZone", blenderImg.rectTransform);
            SetField(guavaDrag, "juiceStation", juiceStation);

            AssemblyStation assemblyStation = root.AddComponent<AssemblyStation>();
            SetField(assemblyStation, "breadButton", rotiBtn);
            SetField(assemblyStation, "lettuceButton", seladaBtn);
            SetField(assemblyStation, "tomatoButton", tomatBtn);
            SetField(assemblyStation, "cucumberButton", timunBtn);
            SetField(assemblyStation, "eggButton", eggBtn);
            SetField(assemblyStation, "saladDisplayButton", saladDishBtn);
            SetField(assemblyStation, "sandwichDisplayButton", sandwichDishBtn);

            StoveStation stoveStation = root.AddComponent<StoveStation>();
            SetField(stoveStation, "rawChickenButton", rawChickenBtn);
            SetField(stoveStation, "rawSpinachButton", bayamBtn);

            Sprite cookedChickenSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/ayam_masak.png");
            Sprite cookedVeggieSprite = LoadSprite(SpritesRoot + "/FoodAndDrink/sayur_masak.png");

            StoveStation.BurnerSlot bSlot1 = CreateBurnerSlotUI("Burner1_UI", burner1.transform, cookedChickenSprite, cookedVeggieSprite);
            bSlot1.burnerButton = burner1;
            StoveStation.BurnerSlot bSlot2 = CreateBurnerSlotUI("Burner2_UI", burner2.transform, cookedChickenSprite, cookedVeggieSprite);
            bSlot2.burnerButton = burner2;
            SetField(stoveStation, "burners", new[] { bSlot1, bSlot2 });

            RiceStation riceStation = root.AddComponent<RiceStation>();
            SetField(riceStation, "riceBowlButton", baskomBtn);
            SetField(riceStation, "stoveStation", stoveStation);
            SetField(riceStation, "ricePlateButton", ricePlateBtn);
            SetField(riceStation, "riceBallButton", riceBallBtn);

            DrinkAndDessertStation dessertStation = root.AddComponent<DrinkAndDessertStation>();
            SetField(dessertStation, "yogurtBaseButton", yogurtBaseBtn);
            SetField(dessertStation, "strawberryButton", stroberiBtn);
            SetField(dessertStation, "blueberryButton", blueberryBtn);
            SetField(dessertStation, "yogurtReadyButton", yogurtDishBtn);
            SetField(dessertStation, "yogurtReadyImage", yogurtDishBtn.GetComponent<Image>());
            SetField(dessertStation, "strawberryYogurtSprite", yogurtDishSprite);
            SetField(dessertStation, "blueberryYogurtSprite", yogurtBlueberryDishSprite);
            SetField(dessertStation, "milkDispenserButton", milkDispenserBtn);
            SetField(dessertStation, "milkGlassButton", milkGlassBtn);

            // Top HUD Bar (anchored to top of screen on RestaurantGameUI)
            Image topHud = CreateColorBox("TopHUD", root.transform, new Color(0.12f, 0.08f, 0.04f, 0.88f), new Vector2(0f, 75f), Vector2.zero);
            RectTransform topHudRt = topHud.rectTransform;
            topHudRt.anchorMin = new Vector2(0f, 1f);
            topHudRt.anchorMax = new Vector2(1f, 1f);
            topHudRt.pivot = new Vector2(0.5f, 1f);
            topHudRt.anchoredPosition = Vector2.zero;
            topHudRt.sizeDelta = new Vector2(0f, 75f);

            TextMeshProUGUI levelText = CreateTMP("LevelText", topHud.transform, "LEVEL 1", 34, Color.white, font, TextAlignmentOptions.Left, new Vector2(-720f, 0f), new Vector2(360f, 60f));
            TextMeshProUGUI timerText = CreateTMP("TimerText", topHud.transform, "01:30", 34, Color.yellow, font, TextAlignmentOptions.Center, new Vector2(0f, 0f), new Vector2(260f, 60f));
            TextMeshProUGUI scoreText = CreateTMP("ScoreText", topHud.transform, "0 KOIN", 34, new Color(1f, 0.85f, 0.2f), font, TextAlignmentOptions.Right, new Vector2(420f, 0f), new Vector2(280f, 60f));
            TextMeshProUGUI orderCountText = CreateTMP("OrderCountText", topHud.transform, "PESANAN: 0/4", 34, Color.white, font, TextAlignmentOptions.Right, new Vector2(740f, 0f), new Vector2(320f, 60f));

            // Win & Lose Modals
            GameObject winModal = CreateModalPanel("WinPanel", boardRt, bubblePanel, font, "LEVEL SELESAI!", out TextMeshProUGUI winSub, out Button winNext, out Button winSelect);
            winModal.SetActive(false);

            GameObject loseModal = CreateModalPanel("LosePanel", boardRt, bubblePanel, font, "GAME OVER", out TextMeshProUGUI loseSub, out Button loseRetry, out Button loseSelect);
            loseModal.SetActive(false);

            // RestaurantGameManager Setup
            GameObject gm = GameObject.Find("GameManager") ?? new GameObject("GameManager");
            CookingGameManager oldCgm = gm.GetComponent<CookingGameManager>();
            if (oldCgm != null) Object.DestroyImmediate(oldCgm);

            RestaurantGameManager rgm = gm.GetComponent<RestaurantGameManager>() ?? gm.AddComponent<RestaurantGameManager>();
            SetField(rgm, "dialogueManager", dialogueManager);
            SetField(rgm, "dialogueGroup", dialogueGroup);
            SetField(rgm, "gameplayGroup", gameplayGroup);
            SetField(rgm, "customerSlots", customerSlots);
            SetField(rgm, "customerSprite", customerSprite);

            Sprite[] allMenuSprites = new Sprite[9];
            allMenuSprites[(int)MenuId.Salad] = saladSprite;
            allMenuSprites[(int)MenuId.JusJambu] = jusSprite;
            allMenuSprites[(int)MenuId.Sandwich] = sandwichSprite;
            allMenuSprites[(int)MenuId.Susu] = milkSprite;
            allMenuSprites[(int)MenuId.Nasi] = nasiSprite;
            allMenuSprites[(int)MenuId.Ayam] = cookedChickenSprite;
            allMenuSprites[(int)MenuId.Sayur] = cookedVeggieSprite;
            allMenuSprites[(int)MenuId.DessertYogurt] = yogurtDishSprite;
            allMenuSprites[(int)MenuId.RiceBallAyamTeriyaki] = riceBallSprite;
            SetField(rgm, "menuSprites", allMenuSprites);

            // Grouping objects by level unlock
            GameObject[] lvl2 = new GameObject[]
            {
                rotiBtn.gameObject,
                eggVisual.gameObject,
                eggBtn.gameObject,
                timunVisual.gameObject,
                timunBtn.gameObject,
                milkDispenserBtn.gameObject
            };

            GameObject[] lvl3 = new GameObject[]
            {
                potVisual.gameObject,
                baskomBtn.gameObject,
                kompor.gameObject,
                burner1.gameObject,
                burner2.gameObject,
                rawChickenVisual.gameObject,
                rawChickenBtn.gameObject,
                bayamVisual.gameObject,
                bayamBtn.gameObject
            };

            GameObject[] lvl4 = new GameObject[]
            {
                yogurtCupVisual.gameObject,
                yogurtBaseBtn.gameObject,
                stroberiVisual.gameObject,
                stroberiBtn.gameObject,
                blueberryVisual.gameObject,
                blueberryBtn.gameObject
            };

            SetField(rgm, "level2Objects", lvl2);
            SetField(rgm, "level3Objects", lvl3);
            SetField(rgm, "level4Objects", lvl4);

            SetField(rgm, "levelTitleText", levelText);
            SetField(rgm, "scoreText", scoreText);
            SetField(rgm, "timerText", timerText);
            SetField(rgm, "customerCountText", orderCountText);

            SetField(rgm, "winPanel", winModal);
            SetField(rgm, "winScoreText", winSub);
            SetField(rgm, "nextLevelButton", winNext);
            SetField(rgm, "levelSelectButtonWin", winSelect);

            SetField(rgm, "losePanel", loseModal);
            SetField(rgm, "loseReasonText", loseSub);
            SetField(rgm, "retryButton", loseRetry);
            SetField(rgm, "levelSelectButtonLose", loseSelect);

            EditorUtility.SetDirty(rgm);
            EditorUtility.SetDirty(root);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[RestaurantSceneBuilder] Selesai! Meja mentok ke bawah & talenan salad digeser ke kiri menjauhi blender!");
        }

        private static CustomerSlot CreateCustomerSlot(string name, Transform parent, Vector2 pos, Sprite customerSprite, Sprite panelSprite)
        {
            GameObject slotGo = new GameObject(name, typeof(RectTransform), typeof(CustomerSlot));
            slotGo.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)slotGo.transform;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(80f, 110f);

            // Visual Character
            GameObject visual = new GameObject("Visual", typeof(RectTransform), typeof(Image));
            visual.transform.SetParent(slotGo.transform, false);
            RectTransform visualRt = (RectTransform)visual.transform;
            visualRt.sizeDelta = new Vector2(75f, 100f);
            visualRt.anchoredPosition = Vector2.zero;
            Image charImg = visual.GetComponent<Image>();
            charImg.sprite = customerSprite;
            charImg.preserveAspect = true;
            charImg.raycastTarget = false;

            // Order Bubble (Rounded Box with panelSprite)
            GameObject bubble = new GameObject("Bubble", typeof(RectTransform), typeof(Image));
            bubble.transform.SetParent(slotGo.transform, false);
            RectTransform bubbleRt = (RectTransform)bubble.transform;
            bubbleRt.sizeDelta = new Vector2(58f, 58f);
            bubbleRt.anchoredPosition = new Vector2(0f, 68f);
            Image bubbleImg = bubble.GetComponent<Image>();
            bubbleImg.sprite = panelSprite;
            bubbleImg.type = Image.Type.Sliced;
            bubbleImg.color = new Color(1f, 1f, 1f, 0.98f);
            bubbleImg.raycastTarget = false;

            // Order Icon
            GameObject icon = new GameObject("OrderIcon", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(bubble.transform, false);
            RectTransform iconRt = (RectTransform)icon.transform;
            iconRt.sizeDelta = new Vector2(40f, 40f);
            iconRt.anchoredPosition = new Vector2(0f, 4f);
            Image iconImg = icon.GetComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            // Patience Bar Background
            GameObject pBarBg = new GameObject("PatienceBarBg", typeof(RectTransform), typeof(Image));
            pBarBg.transform.SetParent(bubble.transform, false);
            RectTransform pBarBgRt = (RectTransform)pBarBg.transform;
            pBarBgRt.sizeDelta = new Vector2(46f, 6f);
            pBarBgRt.anchoredPosition = new Vector2(0f, -22f);
            Image pBarBgImg = pBarBg.GetComponent<Image>();
            pBarBgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
            pBarBgImg.raycastTarget = false;

            // Patience Bar Fill
            GameObject pBarFill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            pBarFill.transform.SetParent(pBarBg.transform, false);
            Stretch((RectTransform)pBarFill.transform);
            Image pBarFillImg = pBarFill.GetComponent<Image>();
            pBarFillImg.type = Image.Type.Filled;
            pBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            pBarFillImg.fillAmount = 1f;
            pBarFillImg.color = Color.green;
            pBarFillImg.raycastTarget = false;

            // Feedback Text
            GameObject feedGo = new GameObject("FeedbackText", typeof(RectTransform), typeof(TextMeshProUGUI));
            feedGo.transform.SetParent(slotGo.transform, false);
            RectTransform feedRt = (RectTransform)feedGo.transform;
            feedRt.sizeDelta = new Vector2(100f, 30f);
            feedRt.anchoredPosition = new Vector2(0f, 45f);
            TextMeshProUGUI feedTmp = feedGo.GetComponent<TextMeshProUGUI>();
            feedTmp.alignment = TextAlignmentOptions.Center;
            feedTmp.fontSize = 16;
            feedTmp.fontStyle = FontStyles.Bold;
            feedGo.SetActive(false);

            CustomerSlot slot = slotGo.GetComponent<CustomerSlot>();
            SetField(slot, "customerVisual", visual);
            SetField(slot, "customerImage", charImg);
            SetField(slot, "orderBubble", bubble);
            SetField(slot, "orderIcon", iconImg);
            SetField(slot, "patienceBarFill", pBarFillImg);
            SetField(slot, "floatingFeedbackText", feedTmp);

            EditorUtility.SetDirty(slot);
            return slot;
        }

        private static StoveStation.BurnerSlot CreateBurnerSlotUI(string name, Transform parent, Sprite chicken, Sprite veggie)
        {
            StoveStation.BurnerSlot slot = new StoveStation.BurnerSlot();
            slot.cookedChickenSprite = chicken;
            slot.cookedVeggieSprite = veggie;

            GameObject foodGo = new GameObject("FoodVisual", typeof(RectTransform), typeof(Image));
            foodGo.transform.SetParent(parent, false);
            RectTransform foodRt = (RectTransform)foodGo.transform;
            foodRt.sizeDelta = new Vector2(44f, 44f);
            foodRt.anchoredPosition = Vector2.zero;
            slot.foodImage = foodGo.GetComponent<Image>();
            slot.foodImage.preserveAspect = true;
            foodGo.SetActive(false);

            GameObject progressGo = new GameObject("ProgressFill", typeof(RectTransform), typeof(Image));
            progressGo.transform.SetParent(parent, false);
            RectTransform progRt = (RectTransform)progressGo.transform;
            progRt.sizeDelta = new Vector2(40f, 7f);
            progRt.anchoredPosition = new Vector2(0f, -18f);
            Image progImg = progressGo.GetComponent<Image>();
            progImg.type = Image.Type.Filled;
            progImg.fillMethod = Image.FillMethod.Horizontal;
            progImg.color = Color.yellow;
            slot.cookingProgressFill = progImg;
            progressGo.SetActive(false);

            return slot;
        }

        private static GameObject CreateModalPanel(string name, Transform parent, Sprite bg, TMP_FontAsset font, string title,
            out TextMeshProUGUI subText, out Button btnPrimary, out Button btnSecondary)
        {
            GameObject modal = new GameObject(name, typeof(RectTransform), typeof(Image));
            modal.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)modal.transform;
            rt.sizeDelta = new Vector2(360f, 200f);
            rt.anchoredPosition = Vector2.zero;

            Image img = modal.GetComponent<Image>();
            img.sprite = bg;
            img.type = Image.Type.Sliced;
            img.color = new Color(0.96f, 0.93f, 0.88f, 0.98f);

            CreateTMP("Title", modal.transform, title, 20, new Color(0.3f, 0.15f, 0.05f), font, TextAlignmentOptions.Center, new Vector2(0f, 65f), new Vector2(320f, 35f));
            subText = CreateTMP("SubText", modal.transform, "Pesanan berhasil disajikan!", 13, new Color(0.2f, 0.2f, 0.2f), font, TextAlignmentOptions.Center, new Vector2(0f, 20f), new Vector2(300f, 40f));

            btnPrimary = CreateSimpleButton("BtnPrimary", modal.transform, "LANJUT", font, new Vector2(55f, -50f));
            btnSecondary = CreateSimpleButton("BtnSecondary", modal.transform, "PILIH LEVEL", font, new Vector2(-55f, -50f));

            return modal;
        }

        private static Button CreateSimpleButton(string name, Transform parent, string label, TMP_FontAsset font, Vector2 pos)
        {
            GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)btnGo.transform;
            rt.sizeDelta = new Vector2(100f, 32f);
            rt.anchoredPosition = pos;

            Image img = btnGo.GetComponent<Image>();
            img.color = new Color(0.85f, 0.45f, 0.1f);

            CreateTMP("Label", btnGo.transform, label, 12, Color.white, font, TextAlignmentOptions.Center, Vector2.zero, new Vector2(90f, 25f));
            return btnGo.GetComponent<Button>();
        }

        private static CanvasGroup EnsureDialogueGroup(Transform canvas)
        {
            Transform existing = canvas.Find("DialogueGroup");
            GameObject groupGo;
            if (existing == null)
            {
                groupGo = new GameObject("DialogueGroup", typeof(RectTransform), typeof(CanvasGroup));
                groupGo.transform.SetParent(canvas, false);
                Stretch((RectTransform)groupGo.transform);
            }
            else
            {
                groupGo = existing.gameObject;
            }

            string[] names = { "Character", "Dialog", "Name Character", "Dialog Text", "Name" };
            foreach (string name in names)
            {
                Transform child = canvas.Find(name);
                if (child != null)
                {
                    child.SetParent(groupGo.transform, false);
                }
            }

            return groupGo.GetComponent<CanvasGroup>();
        }

        private static Image CreateFullLayer(string name, Transform parent, Sprite sprite)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = ArtSize;
            rt.anchoredPosition = Vector2.zero;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Vector2 size, Vector2 pos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            return img;
        }

        private static Button CreateButton(string name, Transform parent, Sprite sprite, Vector2 size, Vector2 pos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            return go.GetComponent<Button>();
        }

        private static Button CreateTransparentButton(string name, Transform parent, Vector2 size, Vector2 pos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0f);
            return go.GetComponent<Button>();
        }

        private static Image CreateColorBox(string name, Transform parent, Color color, Vector2 size, Vector2 pos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }

        private static TextMeshProUGUI CreateTMP(string name, Transform parent, string text, float size, Color color, TMP_FontAsset font, TextAlignmentOptions align, Vector2 pos, Vector2 delta)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = delta;
            rt.anchoredPosition = pos;
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            if (font != null) tmp.font = font;
            tmp.alignment = align;
            return tmp;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Sprite LoadSprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void SetField(object target, string name, object value)
        {
            if (target == null) return;
            var f = target.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (f != null) f.SetValue(target, value);
        }

        private static void EnsureMilkSprite()
        {
            string path = SpritesRoot + "/FoodAndDrink/susu_gelas.png";
            if (File.Exists(path)) return;

            int w = 64;
            int h = 96;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color transparent = new Color(0, 0, 0, 0);
            Color glassRim = new Color(0.85f, 0.92f, 1.0f, 0.7f);
            Color milk = new Color(0.98f, 0.98f, 0.97f, 0.95f);
            Color milkHighlight = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    tex.SetPixel(x, y, transparent);
                }
            }

            for (int y = 10; y < 85; y++)
            {
                float progress = (float)(y - 10) / 75f;
                int minX = Mathf.RoundToInt(14 - progress * 2);
                int maxX = Mathf.RoundToInt(50 + progress * 2);

                for (int x = minX; x <= maxX; x++)
                {
                    if (x == minX || x == maxX || y == 10 || y == 84)
                    {
                        tex.SetPixel(x, y, glassRim);
                    }
                    else if (y < 78)
                    {
                        if (x > minX + 2 && x < minX + 7)
                            tex.SetPixel(x, y, milkHighlight);
                        else
                            tex.SetPixel(x, y, milk);
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.9f, 0.95f, 1.0f, 0.3f));
                    }
                }
            }

            tex.Apply();
            byte[] bytes = tex.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spritePixelsPerUnit = 100;
                ti.SaveAndReimport();
            }
        }
    }
}
