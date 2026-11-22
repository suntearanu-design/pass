using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MasakMasak.UI;

namespace MasakMasak.EditorTools
{
    public static class MainMenuBuilder
    {
        private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        private const string GameplayPath = "Assets/Scenes/Gameplay.unity";

        // Aset visual baru
        private const string BlurredBackgroundPath = "Assets/Background/bg_restoran_blur.png";
        private const string PanelSpritePath = "Assets/UI/panel_cream.png";
        private const string ButtonNormalPath = "Assets/UI/btn_normal.png";
        private const string ButtonHoverPath = "Assets/UI/btn_hover.png";
        private const string ButtonPressedPath = "Assets/UI/btn_pressed.png";
        private const string IconChefPath = "Assets/UI/icon_chef.png";
        private const string IconSavePath = "Assets/UI/icon_save.png";
        private const string IconSettingsPath = "Assets/UI/icon_settings.png";
        private const string IconExitPath = "Assets/UI/icon_exit.png";
        private const string PlayfulFontPath = "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset";

        // Palet warna: cream, cokelat-oranye, kuning-oranye glossy
        private static readonly Color White = new Color(1f, 1f, 1f, 1f);
        private static readonly Color PanelGray = new Color(1f, 0.96f, 0.86f, 1f);
        private static readonly Color TextBlack = new Color(0.30f, 0.14f, 0.03f, 1f);
        private static readonly Color TitleBrown = new Color(0.36f, 0.17f, 0.05f, 1f);
        private static readonly Color AccentOrange = new Color(0.71f, 0.40f, 0.11f, 1f);
        private static readonly Color HoverGray = new Color(1f, 1f, 1f, 1f);
        private static readonly Color PressedGray = new Color(0.95f, 0.83f, 0.62f, 1f);
        private static readonly Color ContentGray = new Color(1f, 0.93f, 0.78f, 1f);
        private static readonly Color TrackGray = new Color(0.55f, 0.31f, 0.12f, 1f);

        private static Sprite panelSprite;
        private static Sprite buttonNormal;
        private static Sprite buttonHover;
        private static Sprite buttonPressed;
        private static Sprite blurredBackground;
        private static Sprite iconChef;
        private static Sprite iconSave;
        private static Sprite iconSettings;
        private static Sprite iconExit;
        private static TMP_FontAsset playfulFont;

        [MenuItem("Tools/MasakMasak/Build Menu Scenes")]
        public static void BuildAll()
        {
            // Gameplay scene sudah berisi dialogue UI dari commit terakhir.
            // Jangan dibangun ulang dari sini agar wiring dialogue tidak hilang.
            RebuildMainMenuOnly();
        }

        // Dipakai oleh trigger otomatis: hanya membangun ulang MainMenu, Gameplay tidak disentuh.
        [MenuItem("Tools/MasakMasak/Rebuild Main Menu Only")]
        public static void RebuildMainMenuOnly()
        {
            PrepareAssets();

            Scene scene = BuildMainMenuScene();
            bool saved = EditorSceneManager.SaveScene(scene, MainMenuPath);
            Debug.Log("[MainMenuBuilder] Rebuild MainMenu: " + saved + " path=" + MainMenuPath);

            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (System.IO.File.Exists(MainMenuPath))
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            }
        }

        [MenuItem("Tools/MasakMasak/Open Main Menu")]
        public static void OpenMainMenu()
        {
            if (System.IO.File.Exists(MainMenuPath))
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            }
        }

        private static void PrepareAssets()
        {
            blurredBackground = LoadSprite(BlurredBackgroundPath, Vector4.zero);
            panelSprite = LoadSprite(PanelSpritePath, new Vector4(40f, 40f, 40f, 40f));
            buttonNormal = LoadSprite(ButtonNormalPath, new Vector4(36f, 36f, 36f, 36f));
            buttonHover = LoadSprite(ButtonHoverPath, new Vector4(36f, 36f, 36f, 36f));
            buttonPressed = LoadSprite(ButtonPressedPath, new Vector4(36f, 36f, 36f, 36f));
            iconChef = LoadSprite(IconChefPath, Vector4.zero);
            iconSave = LoadSprite(IconSavePath, Vector4.zero);
            iconSettings = LoadSprite(IconSettingsPath, Vector4.zero);
            iconExit = LoadSprite(IconExitPath, Vector4.zero);

            playfulFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PlayfulFontPath);
            if (playfulFont == null)
            {
                Debug.LogWarning("[MainMenuBuilder] Font Bangers SDF tidak ditemukan. Memakai font default TMP.");
            }

            if (blurredBackground == null || panelSprite == null || buttonNormal == null)
            {
                Debug.LogWarning("[MainMenuBuilder] Sebagian aset UI belum tersedia di Assets/UI atau Assets/Background.");
            }
        }

        private static Sprite LoadSprite(string path, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }
                if (importer.spriteBorder != border)
                {
                    importer.spriteBorder = border;
                    changed = true;
                }
                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    changed = true;
                }
                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Scene BuildMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildCamera();

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            RectTransform canvasRT = BuildCanvas();

            BuildBackground(canvasRT);

            Button play;
            Button save;
            Button settings;
            Button quit;
            CanvasGroup panelGroup;
            BuildMainPanel(canvasRT, out play, out save, out settings, out quit, out panelGroup);

            SaveMenu saveMenu = BuildSaveMenu(canvasRT);
            SettingsMenu settingsMenu = BuildSettingsMenu(canvasRT);

            BuildController(canvasRT, play, save, settings, quit, panelGroup, saveMenu, settingsMenu);

            return scene;
        }

        private static void BuildCamera()
        {
            GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";

            Camera cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(1f, 1f, 1f, 1f);
            cam.nearClipPlane = -10f;
            cam.farClipPlane = 100f;
        }

        private static RectTransform BuildCanvas()
        {
            GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform rt = (RectTransform)canvasGo.transform;
            SetStretch(rt);
            return rt;
        }

        private static void BuildBackground(RectTransform parent)
        {
            GameObject bg = CreateObject("Background", parent);
            RectTransform rt = (RectTransform)bg.transform;
            SetStretch(rt);

            Image image = bg.AddComponent<Image>();
            image.color = White;
            image.raycastTarget = false;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            if (blurredBackground != null)
            {
                image.sprite = blurredBackground;
            }
        }

        private static GameObject BuildMainPanel(RectTransform parent,
            out Button play, out Button save, out Button settings, out Button quit, out CanvasGroup group)
        {
            GameObject panelGo = new GameObject("MainPanel", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform panelRT = (RectTransform)panelGo.transform;
            panelGo.transform.SetParent(parent, false);
            SetFixedRect(panelRT, new Vector2(960f, 700f), Vector2.zero);

            Image panelImage = panelGo.AddComponent<Image>();
            panelImage.sprite = panelSprite;
            panelImage.type = Image.Type.Sliced;
            panelImage.color = White;
            panelImage.raycastTarget = false;

            group = panelGo.GetComponent<CanvasGroup>();

            TextMeshProUGUI title = CreateLabelTMP(panelRT, "Title", "MASAK MASAK",
                76, TitleBrown, new Vector2(820f, 120f), new Vector2(0f, 250f));
            AddTextShadow(title, new Vector2(4f, -4f), new Color(0.35f, 0.18f, 0.06f, 0.55f));

            TextMeshProUGUI subtitle = CreateLabelTMP(panelRT, "Subtitle", "Cooking Adventure",
                30, AccentOrange, new Vector2(600f, 50f), new Vector2(0f, 184f));
            AddTextShadow(subtitle, new Vector2(2f, -2f), new Color(1f, 1f, 1f, 0.6f));

            GameObject buttonGroup = CreateObject("ButtonGroup", panelRT);
            RectTransform groupRT = (RectTransform)buttonGroup.transform;
            SetFixedRect(groupRT, new Vector2(720f, 410f), new Vector2(0f, -70f));

            VerticalLayoutGroup layout = buttonGroup.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(0, 0, 6, 6);

            play = CreateMenuButton("PlayButton", groupRT, "PLAY", iconChef);
            save = CreateMenuButton("SaveButton", groupRT, "SAVE", iconSave);
            settings = CreateMenuButton("SettingsButton", groupRT, "SETTINGS", iconSettings);
            quit = CreateMenuButton("QuitButton", groupRT, "QUIT", iconExit);

            return panelGo;
        }

        private static SaveMenu BuildSaveMenu(RectTransform parent)
        {
            GameObject root = new GameObject("SaveMenu", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform rootRT = (RectTransform)root.transform;
            root.transform.SetParent(parent, false);
            SetStretch(rootRT);

            CanvasGroup group = root.GetComponent<CanvasGroup>();
            SetHidden(group);

            GameObject panelGo = CreatePanel(root.transform, "SavePanel", new Vector2(750f, 480f), Vector2.zero);
            RectTransform panelRT = (RectTransform)panelGo.transform;

            CreateLabelTMP(panelRT, "Title", "SAVE", 40, TitleBrown, new Vector2(500f, 60f), new Vector2(0f, 190f));
            CreateLabelTMP(panelRT, "Hint",
                "Save system placeholder.\nSave slots will be implemented later.",
                22, TextBlack, new Vector2(680f, 60f), new Vector2(0f, 130f));

            Button slot1 = CreateButton(panelRT, "SaveSlot1", "SLOT 1", new Vector2(200f, 75f), new Vector2(-220f, 20f), 24);
            Button slot2 = CreateButton(panelRT, "SaveSlot2", "SLOT 2", new Vector2(200f, 75f), new Vector2(0f, 20f), 24);
            Button slot3 = CreateButton(panelRT, "SaveSlot3", "SLOT 3", new Vector2(200f, 75f), new Vector2(220f, 20f), 24);

            Button back = CreateButton(panelRT, "BackButton", "BACK", new Vector2(320f, 65f), new Vector2(0f, -180f), 26);

            SaveMenu menu = root.AddComponent<SaveMenu>();
            SetSerializedField(menu, "canvasGroup", group);
            SetSerializedField(menu, "backButton", back);
            SetSerializedField(menu, "slotButtons", new Object[] { slot1, slot2, slot3 });

            return menu;
        }

        private static SettingsMenu BuildSettingsMenu(RectTransform parent)
        {
            GameObject root = new GameObject("SettingsMenu", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform rootRT = (RectTransform)root.transform;
            root.transform.SetParent(parent, false);
            SetStretch(rootRT);

            CanvasGroup group = root.GetComponent<CanvasGroup>();
            SetHidden(group);

            GameObject panelGo = CreatePanel(root.transform, "SettingsPanel", new Vector2(850f, 550f), Vector2.zero);
            RectTransform panelRT = (RectTransform)panelGo.transform;

            CreateLabelTMP(panelRT, "Title", "SETTINGS", 40, TitleBrown, new Vector2(500f, 60f), new Vector2(0f, 220f));

            GameObject tabsGo = CreateObject("Tabs", panelRT);
            RectTransform tabsRT = (RectTransform)tabsGo.transform;
            SetFixedRect(tabsRT, new Vector2(620f, 55f), new Vector2(0f, 150f));

            HorizontalLayoutGroup tabLayout = tabsGo.AddComponent<HorizontalLayoutGroup>();
            tabLayout.spacing = 14f;
            tabLayout.childAlignment = TextAnchor.MiddleCenter;
            tabLayout.childControlWidth = true;
            tabLayout.childControlHeight = true;
            tabLayout.childForceExpandWidth = false;
            tabLayout.childForceExpandHeight = false;

            Button audioTab = CreateTabButton(tabsRT, "AudioTab", "AUDIO");
            Button controlsTab = CreateTabButton(tabsRT, "ControlsTab", "CONTROLS");
            Button displayTab = CreateTabButton(tabsRT, "DisplayTab", "DISPLAY");

            GameObject contentContainer = CreatePanel(panelRT, "Content", new Vector2(720f, 200f), new Vector2(0f, -10f));
            RectTransform contentRT = (RectTransform)contentContainer.transform;

            GameObject audioContent = CreateObject("AudioContent", contentRT);
            RectTransform audioRT = (RectTransform)audioContent.transform;
            SetStretch(audioRT);

            CreateLabelTMP(audioRT, "VolumeLabel", "Volume", 24, TextBlack, new Vector2(150f, 35f), new Vector2(-250f, 0f), TextAlignmentOptions.Left);
            Slider slider = CreateVolumeSlider(audioRT, new Vector2(10f, 0f));
            TextMeshProUGUI volumeValue = CreateLabelTMP(audioRT, "VolumeValue", "80%", 24, TextBlack, new Vector2(80f, 35f), new Vector2(280f, 0f), TextAlignmentOptions.Center);

            GameObject controlsContent = CreateObject("ControlsContent", contentRT);
            RectTransform controlsRT = (RectTransform)controlsContent.transform;
            SetStretch(controlsRT);
            CreateLabelTMP(controlsRT, "ControlsText",
                "Move  -  WASD / Arrow Keys\nInteract  -  E\nSelect  -  Enter / Space\nOpen Menu  -  Esc",
                22, TextBlack, new Vector2(680f, 160f), Vector2.zero, TextAlignmentOptions.Center);

            GameObject displayContent = CreateObject("DisplayContent", contentRT);
            RectTransform displayRT = (RectTransform)displayContent.transform;
            SetStretch(displayRT);
            CreateLabelTMP(displayRT, "DisplayText",
                "Resolution and fullscreen options\nwill be added here.",
                22, TextBlack, new Vector2(680f, 80f), Vector2.zero, TextAlignmentOptions.Center);

            controlsContent.SetActive(false);
            displayContent.SetActive(false);

            Button back = CreateButton(panelRT, "BackButton", "BACK", new Vector2(320f, 65f), new Vector2(0f, -210f), 26);

            SettingsMenu menu = root.AddComponent<SettingsMenu>();
            SetSerializedField(menu, "canvasGroup", group);
            SetSerializedField(menu, "backButton", back);
            SetSerializedField(menu, "tabButtons", new Object[] { audioTab, controlsTab, displayTab });
            SetSerializedField(menu, "tabContents", new Object[] { audioContent, controlsContent, displayContent });
            SetSerializedField(menu, "volumeSlider", slider);
            SetSerializedField(menu, "volumeValueText", volumeValue);

            return menu;
        }

        private static void BuildController(RectTransform parent,
            Button play, Button save, Button settings, Button quit,
            CanvasGroup panelGroup, SaveMenu saveMenu, SettingsMenu settingsMenu)
        {
            GameObject controllerGo = CreateObject("MainMenuUI", parent);

            MainMenuUI controller = controllerGo.AddComponent<MainMenuUI>();
            SetSerializedField(controller, "playButton", play);
            SetSerializedField(controller, "saveButton", save);
            SetSerializedField(controller, "settingsButton", settings);
            SetSerializedField(controller, "quitButton", quit);
            SetSerializedField(controller, "menuPanelGroup", panelGroup);
            SetSerializedField(controller, "saveMenu", saveMenu);
            SetSerializedField(controller, "settingsMenu", settingsMenu);
            SetSerializedField(controller, "fadeDuration", 0.3f);
        }

        private static Button CreateMenuButton(string goName, Transform parent, string label, Sprite icon)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.sprite = buttonNormal;
            image.type = Image.Type.Sliced;
            image.color = White;
            image.raycastTarget = true;

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = 560f;
            layout.preferredHeight = 88f;

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddButtonIcon(go.transform, icon);
            TextMeshProUGUI text = AddLabelTMP(go.transform, label, 38, TextBlack);
            text.rectTransform.offsetMin = new Vector2(104f, 0f);
            text.rectTransform.offsetMax = new Vector2(-28f, 0f);
            text.alignment = TextAlignmentOptions.MidlineLeft;
            AddTextShadow(text, new Vector2(2f, -2f), new Color(1f, 1f, 1f, 0.45f));

            return button;
        }

        private static void AddButtonIcon(Transform parent, Sprite icon)
        {
            if (icon == null)
            {
                return;
            }

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconGo.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)iconGo.transform;
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(66f, 66f);
            rt.anchoredPosition = new Vector2(26f, 0f);

            Image image = iconGo.GetComponent<Image>();
            image.sprite = icon;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        private static Button CreateTabButton(Transform parent, string goName, string label)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.sprite = buttonNormal;
            image.type = Image.Type.Sliced;
            image.color = White;
            image.raycastTarget = true;

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = 180f;
            layout.preferredHeight = 50f;

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddLabelTMP(go.transform, label, 22, TextBlack);
            return button;
        }

        private static Button CreateButton(Transform parent, string goName, string label,
            Vector2 size, Vector2 anchoredPosition, int fontSize)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, size, anchoredPosition);

            Image image = go.AddComponent<Image>();
            image.sprite = buttonNormal;
            image.type = Image.Type.Sliced;
            image.color = White;
            image.raycastTarget = true;

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddLabelTMP(go.transform, label, fontSize, TextBlack);
            return button;
        }

        private static Button AddButton(GameObject go)
        {
            Button button = go.AddComponent<Button>();
            Image graphic = go.GetComponent<Image>();
            button.targetGraphic = graphic;

            button.transition = Selectable.Transition.SpriteSwap;
            SpriteState state = button.spriteState;
            state.highlightedSprite = buttonHover;
            state.selectedSprite = buttonHover;
            state.pressedSprite = buttonPressed;
            state.disabledSprite = buttonNormal;
            button.spriteState = state;

            ColorBlock colors = button.colors;
            colors.normalColor = White;
            colors.highlightedColor = HoverGray;
            colors.selectedColor = HoverGray;
            colors.pressedColor = PressedGray;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        private static Slider CreateVolumeSlider(Transform parent, Vector2 anchoredPosition)
        {
            GameObject go = new GameObject("VolumeSlider", typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, new Vector2(300f, 28f), anchoredPosition);

            Image track = go.AddComponent<Image>();
            track.color = TrackGray;
            track.raycastTarget = true;
            AssignDefaultUISprite(track);

            Slider slider = go.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;
            slider.direction = Slider.Direction.LeftToRight;

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform));
            RectTransform handleRT = (RectTransform)handleGo.transform;
            handleGo.transform.SetParent(go.transform, false);
            SetFixedRect(handleRT, new Vector2(34f, 34f), Vector2.zero);

            Image handleImage = handleGo.AddComponent<Image>();
            handleImage.sprite = buttonNormal;
            handleImage.type = Image.Type.Sliced;
            handleImage.color = new Color(1f, 0.85f, 0.35f, 1f);
            handleImage.raycastTarget = true;

            slider.targetGraphic = handleImage;
            slider.handleRect = handleRT;

            return slider;
        }

        private static TextMeshProUGUI AddLabelTMP(Transform parent, string content, int fontSize, Color textColor)
        {
            GameObject textGo = new GameObject("Text", typeof(RectTransform));
            RectTransform textRT = (RectTransform)textGo.transform;
            textGo.transform.SetParent(parent, false);
            SetStretch(textRT);

            return ConfigureTMP(textGo, content, fontSize, textColor, TextAlignmentOptions.Center);
        }

        private static TextMeshProUGUI CreateLabelTMP(Transform parent, string name, string content,
            int fontSize, Color textColor, Vector2 size, Vector2 anchoredPosition, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            GameObject textGo = new GameObject(name, typeof(RectTransform));
            RectTransform textRT = (RectTransform)textGo.transform;
            textGo.transform.SetParent(parent, false);
            SetFixedRect(textRT, size, anchoredPosition);

            return ConfigureTMP(textGo, content, fontSize, textColor, alignment);
        }

        private static TextMeshProUGUI ConfigureTMP(GameObject textGo, string content, int fontSize, Color textColor, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = textColor;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.fontStyle = FontStyles.Bold;
            if (playfulFont != null)
            {
                tmp.font = playfulFont;
            }
            return tmp;
        }

        private static void AddTextShadow(TextMeshProUGUI text, Vector2 distance, Color color)
        {
            if (text == null)
            {
                return;
            }
            Shadow shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 anchoredPosition)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, size, anchoredPosition);

            Image image = go.AddComponent<Image>();
            image.sprite = panelSprite;
            image.type = Image.Type.Sliced;
            image.color = White;
            image.raycastTarget = false;

            return go;
        }

        private static void AssignDefaultUISprite(Image image)
        {
            // Dipakai hanya untuk elemen sederhana (track slider) yang tidak memakai sprite kustom.
        }

        private static GameObject CreateObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void SetStretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetFixedRect(RectTransform rt, Vector2 size, Vector2 anchoredPosition)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPosition;
        }

        private static void SetHidden(CanvasGroup group)
        {
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        private static void UpdateBuildSettings()
        {
            List<string> paths = new List<string>();
            paths.Add(MainMenuPath);
            paths.Add(GameplayPath);

            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            for (int i = 0; i < current.Length; i++)
            {
                if (!paths.Contains(current[i].path))
                {
                    paths.Add(current[i].path);
                }
            }

            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[paths.Count];
            for (int i = 0; i < paths.Count; i++)
            {
                scenes[i] = new EditorBuildSettingsScene(paths[i], true);
            }

            EditorBuildSettings.scenes = scenes;
        }

        private static void SetSerializedField(Object target, string field, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[MainMenuBuilder] Field not found on " + target.name + ": " + field);
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedField(Object target, string field, Object[] values)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[MainMenuBuilder] Field not found on " + target.name + ": " + field);
                return;
            }
            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedField(Object target, string field, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[MainMenuBuilder] Field not found on " + target.name + ": " + field);
                return;
            }
            prop.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
