using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Gameplay;
using MasakMasak.UI;

namespace MasakMasak.EditorTools
{
    public static class MainMenuBuilder
    {
        private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        private const string GameplayPath = "Assets/Scenes/Gameplay.unity";

        private static readonly Color White = new Color(1f, 1f, 1f, 1f);
        private static readonly Color PanelGray = new Color(0.851f, 0.851f, 0.851f, 1f);
        private static readonly Color TextBlack = new Color(0.067f, 0.067f, 0.067f, 1f);
        private static readonly Color HoverGray = new Color(0.941f, 0.941f, 0.941f, 1f);
        private static readonly Color PressedGray = new Color(0.812f, 0.812f, 0.812f, 1f);
        private static readonly Color ContentGray = new Color(0.933f, 0.933f, 0.933f, 1f);
        private static readonly Color TrackGray = new Color(0.710f, 0.710f, 0.710f, 1f);

        // Visual = GameObject + Component Unity (Image, Button, TextMeshProUGUI)
        // Tidak menggunakan RoundedRectImage / custom drawing di builder ini.

        [MenuItem("Tools/MasakMasak/Build Menu Scenes")]
        public static void BuildAll()
        {
            Scene mainMenu = BuildMainMenuScene();
            bool savedMain = EditorSceneManager.SaveScene(mainMenu, MainMenuPath);
            Debug.Log("[MainMenuBuilder] Save MainMenu: " + savedMain + " path=" + MainMenuPath);
            Scene gameplay = BuildGameplayScene();
            bool savedGame = EditorSceneManager.SaveScene(gameplay, GameplayPath);
            Debug.Log("[MainMenuBuilder] Save Gameplay: " + savedGame + " path=" + GameplayPath);

            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (System.IO.File.Exists(MainMenuPath))
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            }
            else
            {
                Debug.LogError("[MainMenuBuilder] MainMenu file not found after save! Path=" + MainMenuPath);
            }
            Debug.Log("[MainMenuBuilder] MainMenu and Gameplay scenes created and added to Build Settings. Visual menggunakan Image/Button/TMP, bukan drawing via script.");
        }

        [MenuItem("Tools/MasakMasak/Open Main Menu")]
        public static void OpenMainMenu()
        {
            if (System.IO.File.Exists(MainMenuPath))
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            }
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

        private static Scene BuildGameplayScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildCamera();

            GameObject managerGo = new GameObject("GameManager");
            managerGo.AddComponent<GameplayPlaceholder>();

            RectTransform canvasRT = BuildCanvas();

            CreateLabelTMP(canvasRT, "GameplayNote",
                "GAMEPLAY - placeholder scene\n\nConnect your real gameplay here.\n\nPress ESC to return to the Main Menu.",
                32, TextBlack, new Vector2(1200f, 300f), Vector2.zero, TextAlignmentOptions.Center);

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
            // Sprite dibiarkan default (putih). User bisa assign rounded sprite dari Inspector jika ingin sudut membulat.
            AssignDefaultUISprite(image);
        }

        // Hierarchy sesuai spec: Canvas -> MainPanel -> 4 Buttons (Play/Save/Settings/Quit)
        private static GameObject BuildMainPanel(RectTransform parent,
            out Button play, out Button save, out Button settings, out Button quit, out CanvasGroup group)
        {
            GameObject panelGo = new GameObject("MainPanel", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform panelRT = (RectTransform)panelGo.transform;
            panelGo.transform.SetParent(parent, false);
            // Diperbesar agar mudah terlihat & ditekan (sebelumnya 535x350 terlalu kecil di 1920x1080)
            SetFixedRect(panelRT, new Vector2(850f, 600f), Vector2.zero);

            Image panelImage = panelGo.AddComponent<Image>();
            panelImage.color = PanelGray;
            panelImage.raycastTarget = false;
            AssignDefaultUISprite(panelImage);
            // Untuk sudut membulat: assign sprite rounded rectangle (mis. 16px radius) di Inspector pada Image ini.
            // Tidak menggunakan custom drawing via script.

            group = panelGo.GetComponent<CanvasGroup>();

            // Layout vertikal langsung di MainPanel (tidak ada ButtonGroup perantara)
            // Agar sesuai spec, gunakan VerticalLayoutGroup di MainPanel dengan padding agar tombol di tengah.
            VerticalLayoutGroup layout = panelGo.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            // Diperbesar: 4 tombol 68 tinggi + 18 spacing = 326, panel 600 tinggi => padding (600-326)/2 = 137
            layout.padding = new RectOffset(0, 0, 137, 137);

            // ContentSizeFitter tidak diperlukan, layout langsung mengatur anak.

            play = CreateMenuButton("PlayButton", panelGo.transform, "PLAY");
            save = CreateMenuButton("SaveButton", panelGo.transform, "SAVE");
            settings = CreateMenuButton("SettingsButton", panelGo.transform, "SETTINGS");
            quit = CreateMenuButton("QuitButton", panelGo.transform, "QUIT");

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

            GameObject panelGo = CreatePanel(root.transform, "SavePanel", new Vector2(750f, 480f), Vector2.zero, PanelGray);
            RectTransform panelRT = (RectTransform)panelGo.transform;

            CreateLabelTMP(panelRT, "Title", "SAVE", 34, TextBlack, new Vector2(500f, 50f), new Vector2(0f, 190f), TextAlignmentOptions.Center);
            CreateLabelTMP(panelRT, "Hint",
                "Save system placeholder.\nSave slots will be implemented later.",
                20, TextBlack, new Vector2(680f, 50f), new Vector2(0f, 130f), TextAlignmentOptions.Center);

            Button slot1 = CreateButton(panelRT, "SaveSlot1", "SLOT 1", new Vector2(200f, 75f), new Vector2(-220f, 20f), 22);
            Button slot2 = CreateButton(panelRT, "SaveSlot2", "SLOT 2", new Vector2(200f, 75f), new Vector2(0f, 20f), 22);
            Button slot3 = CreateButton(panelRT, "SaveSlot3", "SLOT 3", new Vector2(200f, 75f), new Vector2(220f, 20f), 22);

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

            GameObject panelGo = CreatePanel(root.transform, "SettingsPanel", new Vector2(850f, 550f), Vector2.zero, PanelGray);
            RectTransform panelRT = (RectTransform)panelGo.transform;

            CreateLabelTMP(panelRT, "Title", "SETTINGS", 34, TextBlack, new Vector2(500f, 50f), new Vector2(0f, 220f), TextAlignmentOptions.Center);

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

            GameObject contentContainer = CreatePanel(panelRT, "Content", new Vector2(720f, 200f), new Vector2(0f, -10f), ContentGray);
            RectTransform contentRT = (RectTransform)contentContainer.transform;

            GameObject audioContent = CreateObject("AudioContent", contentRT);
            RectTransform audioRT = (RectTransform)audioContent.transform;
            SetStretch(audioRT);

            CreateLabelTMP(audioRT, "VolumeLabel", "Volume", 22, TextBlack, new Vector2(150f, 35f), new Vector2(-250f, 0f), TextAlignmentOptions.Left);
            Slider slider = CreateVolumeSlider(audioRT, new Vector2(10f, 0f));
            TextMeshProUGUI volumeValue = CreateLabelTMP(audioRT, "VolumeValue", "80%", 22, TextBlack, new Vector2(80f, 35f), new Vector2(280f, 0f), TextAlignmentOptions.Center);

            GameObject controlsContent = CreateObject("ControlsContent", contentRT);
            RectTransform controlsRT = (RectTransform)controlsContent.transform;
            SetStretch(controlsRT);
            CreateLabelTMP(controlsRT, "ControlsText",
                "Move  -  WASD / Arrow Keys\nInteract  -  E\nSelect  -  Enter / Space\nOpen Menu  -  Esc",
                20, TextBlack, new Vector2(680f, 160f), Vector2.zero, TextAlignmentOptions.Center);

            GameObject displayContent = CreateObject("DisplayContent", contentRT);
            RectTransform displayRT = (RectTransform)displayContent.transform;
            SetStretch(displayRT);
            CreateLabelTMP(displayRT, "DisplayText",
                "Resolution and fullscreen options\nwill be added here.",
                20, TextBlack, new Vector2(680f, 80f), Vector2.zero, TextAlignmentOptions.Center);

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

        private static Button CreateMenuButton(string goName, Transform parent, string label)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.color = White;
            image.raycastTarget = true;
            AssignDefaultUISprite(image);

            LayoutElement layout = go.AddComponent<LayoutElement>();
            // Diperbesar dari 203x43 agar mudah ditekan (target minimal 48dp)
            layout.preferredWidth = 360f;
            layout.preferredHeight = 68f;

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddLabelTMP(go.transform, label, 32, TextBlack);

            return button;
        }

        private static Button CreateTabButton(Transform parent, string goName, string label)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.color = White;
            image.raycastTarget = true;
            AssignDefaultUISprite(image);

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = 180f;
            layout.preferredHeight = 50f;

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddLabelTMP(go.transform, label, 20, TextBlack);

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
            image.color = White;
            image.raycastTarget = true;
            AssignDefaultUISprite(image);

            Button button = AddButton(go);
            go.AddComponent<MenuButton>();

            AddLabelTMP(go.transform, label, fontSize, TextBlack);

            return button;
        }

        private static Button AddButton(GameObject go)
        {
            Button button = go.AddComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = White;
            colors.highlightedColor = HoverGray;
            colors.selectedColor = HoverGray;
            colors.pressedColor = PressedGray;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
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
            handleImage.color = White;
            handleImage.raycastTarget = true;
            AssignDefaultUISprite(handleImage);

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
            // Font akan menggunakan TMP default (LiberationSans SDF) yang sudah termasuk di package.
            // Jika ingin kustom, ganti via Inspector.
            return tmp;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size,
            Vector2 anchoredPosition, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, size, anchoredPosition);

            Image image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            AssignDefaultUISprite(image);

            return go;
        }

        private static void AssignDefaultUISprite(Image image)
        {
            // Biarkan Image menggunakan sprite default (null = putih 1x1).
            // Jangan panggil Resources.GetBuiltinResource untuk UISprite karena path built-in berbeda tiap versi Unity dan memicu log error.
            // User bisa assign sprite rounded rectangle via Inspector untuk mendapatkan sudut membulat.
            // Unity akan tetap merender Image dengan warna solid.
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
