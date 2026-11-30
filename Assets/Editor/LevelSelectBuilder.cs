using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Core;
using MasakMasak.UI;

namespace MasakMasak.EditorTools
{
    public static class LevelSelectBuilder
    {
        private const string LevelSelectPath = "Assets/Scenes/Level.unity";
        private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        private const string GameplayPath = "Assets/Scenes/Gameplay.unity";

        // Aset tema masak-masak
        private const string BgBlurPath = "Assets/Background/bg_restoran_blur.png";
        private const string ChefIconPath = "Assets/UI/icon_chef.png";
        private const string FontPath = "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset";
        private const string PanelCreamPath = "Assets/UI/panel_cream.png";

        private const float NodeDiameter = 220f;
        private const float ContentWidth = 3840f; // 2x lebar layar, agar peta bisa di-scroll horizontal

        // Posisi relatif terhadap titik tengah content (content 2x lebar layar).
        // Level bergerak dari kiri ke kanan mengikuti pola zig-zag.
        private static readonly Vector2[] LevelPositions =
        {
            new Vector2(-1520f, 240f),  // Level 1
            new Vector2(-760f, 20f),    // Level 2
            new Vector2(0f, 220f),      // Level 3
            new Vector2(760f, 0f),      // Level 4
            new Vector2(1520f, -200f)   // Level 5
        };

        private static readonly float[] ConnectorCurvatures = { -40f, 40f, -40f, 30f };

        // Palet warna tema masak-masak (coklat/oranye hangat)
        private static readonly Color BrownDark = new Color(0.30f, 0.14f, 0.03f, 1f);
        private static readonly Color BrownMid = new Color(0.55f, 0.30f, 0.10f, 1f);
        private static readonly Color Orange = new Color(0.88f, 0.45f, 0.10f, 1f);
        private static readonly Color Cream = new Color(0.98f, 0.94f, 0.85f, 1f);
        private static readonly Color TextBrown = new Color(0.20f, 0.10f, 0.05f, 1f);
        private static readonly Color ConnectorBrown = new Color(0.70f, 0.50f, 0.30f, 1f);
        private static readonly Color NodeLocked = new Color(0.6f, 0.6f, 0.6f, 0.7f);
        private static readonly Color OutlaneSoft = new Color(1f, 0.82f, 0.55f, 0.55f); // outer ring lembut, tidak mencolok

        private static Sprite bgBlurSprite;
        private static Sprite chefIconSprite;
        private static Sprite panelCreamSprite;
        private static TMP_FontAsset bangersFont;

        [MenuItem("Tools/MasakMasak/Build Level Select Scene")]
        public static void BuildLevelSelect()
        {
            LoadThemeAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildCamera();
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            RectTransform canvasRT = BuildCanvas();
            BuildBackground(canvasRT);

            GameObject rootGo = CreateObject("LevelSelectRoot", canvasRT);
            RectTransform rootRT = (RectTransform)rootGo.transform;
            SetStretch(rootRT);
            CanvasGroup rootGroup = rootGo.AddComponent<CanvasGroup>();

            RectTransform contentRT;
            ScrollRect scrollRect = BuildLevelScroll(rootRT, out contentRT);

            GameObject connectorsGo = CreateObject("Connectors", contentRT);
            SetStretch((RectTransform)connectorsGo.transform);

            GameObject levelsGo = CreateObject("Levels", contentRT);
            SetStretch((RectTransform)levelsGo.transform);

            Button[] levelButtons = new Button[LevelPositions.Length];
            for (int i = 0; i < LevelPositions.Length; i++)
            {
                int levelNumber = i + 1;
                bool isUnlocked = GameScenes.IsLevelUnlocked(levelNumber);
                levelButtons[i] = CreateLevelButton((RectTransform)levelsGo.transform, "Level" + levelNumber, "Level " + levelNumber, LevelPositions[i], levelNumber, isUnlocked);

                ScrollIntoViewOnSelect scrollIntoView = levelButtons[i].gameObject.AddComponent<ScrollIntoViewOnSelect>();
                SetSerializedField(scrollIntoView, "scrollRect", scrollRect);
            }

            for (int i = 0; i < LevelPositions.Length - 1; i++)
            {
                CreateConnector((RectTransform)connectorsGo.transform, "Connector" + (i + 1), LevelPositions[i], LevelPositions[i + 1], ConnectorCurvatures[i]);
            }

            // Tidak ada dekorasi makanan di sekitar level (permintaan pengguna: background blur polosan saja).

            CreateScrollbar(rootRT, scrollRect);

            Button backButton = BuildHeader(rootRT);

            LevelSelectUI controller = rootGo.AddComponent<LevelSelectUI>();
            Object[] levelObjects = new Object[levelButtons.Length];
            for (int i = 0; i < levelButtons.Length; i++)
            {
                levelObjects[i] = levelButtons[i];
            }

            SetSerializedField(controller, "levelButtons", levelObjects);
            SetSerializedField(controller, "backButton", backButton);
            SetSerializedField(controller, "canvasGroup", rootGroup);
            SetSerializedField(controller, "levelScrollRect", scrollRect);
            SetSerializedField(controller, "fadeDuration", 0.25f);

            bool saved = EditorSceneManager.SaveScene(scene, LevelSelectPath);
            Debug.Log("[LevelSelectBuilder] Save Level select: " + saved + " path=" + LevelSelectPath);

            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void LoadThemeAssets()
        {
            bgBlurSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BgBlurPath);
            if (bgBlurSprite == null)
            {
                var tex = AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(BgBlurPath);
                if (tex != null)
                    bgBlurSprite = UnityEngine.Sprite.Create(tex, new UnityEngine.Rect(0f, 0f, tex.width, tex.height), new UnityEngine.Vector2(0.5f, 0.5f));
            }

            chefIconSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ChefIconPath);
            if (chefIconSprite == null)
            {
                var tex = AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(ChefIconPath);
                if (tex != null)
                    chefIconSprite = UnityEngine.Sprite.Create(tex, new UnityEngine.Rect(0f, 0f, tex.width, tex.height), new UnityEngine.Vector2(0.5f, 0.5f));
            }

            panelCreamSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PanelCreamPath);
            bangersFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        }

        private static void BuildCamera()
        {
            GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";

            Camera cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.94f, 0.88f, 0.72f, 1f);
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
            SetStretch((RectTransform)bg.transform);

            Image image = bg.AddComponent<Image>();
            image.color = new Color(0.94f, 0.88f, 0.72f, 1f);
            image.raycastTarget = false;

            if (bgBlurSprite != null)
            {
                image.sprite = bgBlurSprite;
                image.type = Image.Type.Sliced;
                image.fillCenter = true;
            }
        }

        private static ScrollRect BuildLevelScroll(RectTransform parent, out RectTransform contentRT)
        {
            GameObject scrollGo = CreateObject("LevelScroll", parent);
            RectTransform scrollRT = (RectTransform)scrollGo.transform;
            SetStretch(scrollRT);

            // Area transparan agar drag pada ruang kosong tetap diteruskan ke ScrollRect.
            Image hitArea = scrollGo.AddComponent<Image>();
            hitArea.color = new Color(0f, 0f, 0f, 0f);
            hitArea.raycastTarget = true;

            ScrollRect scrollRect = scrollGo.AddComponent<ScrollRect>();
            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.135f;
            scrollRect.scrollSensitivity = 60f;
            scrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            GameObject viewportGo = CreateObject("Viewport", scrollRT);
            RectTransform viewportRT = (RectTransform)viewportGo.transform;
            SetStretch(viewportRT);
            viewportGo.AddComponent<RectMask2D>();

            GameObject contentGo = CreateObject("Content", viewportRT);
            contentRT = (RectTransform)contentGo.transform;
            contentRT.anchorMin = new Vector2(0f, 0f);
            contentRT.anchorMax = new Vector2(0f, 1f);
            contentRT.pivot = new Vector2(0f, 0.5f);
            contentRT.anchoredPosition = Vector2.zero;
            contentRT.sizeDelta = new Vector2(ContentWidth, 0f);

            scrollRect.viewport = viewportRT;
            scrollRect.content = contentRT;

            return scrollRect;
        }

        private static Scrollbar CreateScrollbar(RectTransform parent, ScrollRect scrollRect)
        {
            GameObject go = new GameObject("Scrollbar", typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, new Vector2(520f, 10f), new Vector2(0f, -512f));

            Image track = go.AddComponent<Image>();
            track.color = new Color(0.94f, 0.88f, 0.72f, 1f);
            track.raycastTarget = true;

            Scrollbar scrollbar = go.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.LeftToRight;
            scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform));
            RectTransform handleRT = (RectTransform)handleGo.transform;
            handleGo.transform.SetParent(go.transform, false);
            SetStretch(handleRT);

            Image handle = handleGo.AddComponent<Image>();
            handle.color = Orange;
            handle.raycastTarget = true;

            scrollbar.handleRect = handleRT;
            scrollbar.targetGraphic = handle;
            scrollbar.value = 0f;

            ColorBlock colors = scrollbar.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            colors.selectedColor = Color.white;
            colors.fadeDuration = 0.1f;
            scrollbar.colors = colors;

            scrollRect.horizontalScrollbar = scrollbar;
            return scrollbar;
        }

        private static Button CreateLevelButton(RectTransform parent, string goName, string label, Vector2 position, int levelNumber, bool isUnlocked)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, new Vector2(NodeDiameter, NodeDiameter), position);

            // Warna lingkaran: oranye kalau terbuka, abu-abu kalau terkunci.
            Color circleColor = isUnlocked ? Orange : new Color(0.55f, 0.55f, 0.55f, 1f);
            Color borderColor = isUnlocked ? BrownDark : new Color(0.35f, 0.35f, 0.35f, 1f);
            Color textColor = isUnlocked ? BrownDark : new Color(0.75f, 0.75f, 0.75f, 1f);

            RoundedRectImage circle = go.AddComponent<RoundedRectImage>();
            circle.color = circleColor;
            circle.raycastTarget = true;
            SetSerializedField(circle, "cornerRadius", NodeDiameter * 0.5f);
            SetSerializedField(circle, "cornerSegments", 32);

            // Border coklat di sekitar lingkaran.
            GameObject borderGo = new GameObject("Border", typeof(RectTransform));
            RectTransform borderRt = (RectTransform)borderGo.transform;
            borderGo.transform.SetParent(rt, false);
            borderRt.anchorMin = Vector2.zero;
            borderRt.anchorMax = Vector2.one;
            borderRt.pivot = new Vector2(0.5f, 0.5f);
            borderRt.offsetMin = new Vector2(-4f, -4f);
            borderRt.offsetMax = new Vector2(4f, 4f);
            RoundedRectImage border = borderGo.AddComponent<RoundedRectImage>();
            border.color = borderColor;
            SetSerializedField(border, "cornerRadius", (NodeDiameter * 0.5f) + 4f);
            SetSerializedField(border, "cornerSegments", 32);
            border.raycastTarget = false;

            // Outer ring (outlane) warna lembut di luar border — GameObjectnya sedikit lebih besar
            // dari lingkaran utama agar muncul sebagai bingkai di tepi luar, bukan menutupi tengah.
            GameObject outlaneGo = new GameObject("Outlane", typeof(RectTransform));
            RectTransform outlaneRt = (RectTransform)outlaneGo.transform;
            outlaneGo.transform.SetParent(rt, false);
            outlaneGo.transform.SetSiblingIndex(0);
            float outlaneSize = NodeDiameter + 16f;
            outlaneRt.anchorMin = new Vector2(0.5f, 0.5f);
            outlaneRt.anchorMax = new Vector2(0.5f, 0.5f);
            outlaneRt.pivot = new Vector2(0.5f, 0.5f);
            outlaneRt.sizeDelta = new Vector2(outlaneSize, outlaneSize);
            outlaneRt.anchoredPosition = Vector2.zero;
            RoundedRectImage outlane = outlaneGo.AddComponent<RoundedRectImage>();
            outlane.color = isUnlocked ? OutlaneSoft : new Color(0.5f, 0.5f, 0.5f, 0.35f);
            SetSerializedField(outlane, "cornerRadius", outlaneSize * 0.5f);
            SetSerializedField(outlane, "cornerSegments", 32);
            outlane.raycastTarget = false;

            Button button = go.AddComponent<Button>();
            button.targetGraphic = circle;
            button.transition = Selectable.Transition.ColorTint;
            button.interactable = isUnlocked;

            ColorBlock colors = button.colors;
            colors.normalColor = circleColor;
            colors.highlightedColor = isUnlocked ? new Color(1f, 0.6f, 0.2f, 1f) : new Color(0.65f, 0.65f, 0.65f, 1f);
            colors.selectedColor = isUnlocked ? new Color(1f, 0.6f, 0.2f, 1f) : new Color(0.65f, 0.65f, 0.65f, 1f);
            colors.pressedColor = isUnlocked ? BrownDark : new Color(0.35f, 0.35f, 0.35f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
            button.colors = colors;

            MenuButton menuButton = go.AddComponent<MenuButton>();
            SetSerializedField(menuButton, "hoverScale", 1.08f);
            SetSerializedField(menuButton, "animationDuration", 0.12f);

            // Angka level di tengah lingkaran.
            AddLabelTMP(go.transform, levelNumber.ToString(), 48, textColor);

            return button;
        }

        private static void CreateConnector(RectTransform parent, string goName, Vector2 from, Vector2 to, float curvature)
        {
            GameObject go = CreateObject(goName, parent);
            SetStretch((RectTransform)go.transform);

            DashedCurveGraphic line = go.AddComponent<DashedCurveGraphic>();
            line.color = ConnectorBrown;
            line.raycastTarget = false;
            line.Thickness = 6f;
            line.DashLength = 24f;
            line.GapLength = 15f;

            Vector2 direction = (to - from).normalized;
            Vector2 start = from + direction * (NodeDiameter * 0.5f + 2f);
            Vector2 end = to - direction * (NodeDiameter * 0.5f + 2f);
            Vector2 midpoint = (start + end) * 0.5f;
            Vector2 perpendicular = new Vector2(-direction.y, direction.x);
            Vector2 control = midpoint + perpendicular * curvature;

            line.SetPath(start, control, end);
        }

        private static Button BuildHeader(RectTransform parent)
        {
            // Judul "SELEKSI LEVEL" dengan font Bangers dan warna coklat.
            TextMeshProUGUI title = CreateLabelTMP(parent, "Title", "SELEKSI LEVEL",
                60, TextBrown, new Vector2(700f, 80f), new Vector2(0f, 470f), TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            if (bangersFont != null) title.font = bangersFont;

            // Ikon chef di sisi kiri judul.
            if (chefIconSprite != null)
            {
                GameObject chefGo = new GameObject("ChefIcon", typeof(RectTransform), typeof(Image));
                RectTransform chefRt = (RectTransform)chefGo.transform;
                chefGo.transform.SetParent(parent, false);
                chefRt.anchorMin = new Vector2(0.5f, 0.5f);
                chefRt.anchorMax = new Vector2(0.5f, 0.5f);
                chefRt.pivot = new Vector2(0.5f, 0.5f);
                chefRt.anchoredPosition = new Vector2(-430f, 470f);
                chefRt.sizeDelta = new Vector2(64f, 64f);

                Image chefImg = chefGo.GetComponent<Image>();
                chefImg.sprite = chefIconSprite;
                chefImg.preserveAspect = true;
                chefImg.raycastTarget = false;
                chefImg.color = BrownDark;
            }

            CreateLabelTMP(parent, "Subtitle", "Pilih level untuk memulai memasak",
                22, BrownMid, new Vector2(600f, 30f), new Vector2(0f, 410f), TextAlignmentOptions.Center);

            CreateLabelTMP(parent, "Hint", "DRAG / SCROLL  -  ESC untuk kembali",
                16, BrownMid, new Vector2(600f, 24f), new Vector2(0f, -470f), TextAlignmentOptions.Center);

            return CreatePillButton(parent, "BackButton", "KEMBALI",
                new Vector2(200f, 60f), new Vector2(-850f, 470f), 22);
        }

        private static Button CreatePillButton(Transform parent, string goName, string label,
            Vector2 size, Vector2 anchoredPosition, int fontSize)
        {
            GameObject go = new GameObject(goName, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            go.transform.SetParent(parent, false);
            SetFixedRect(rt, size, anchoredPosition);

            // Background pill menggunakan warna cream + border coklat (RoundedRectImage hanya mendukung warna).
            RoundedRectImage background = go.AddComponent<RoundedRectImage>();
            background.color = Cream;
            background.raycastTarget = true;
            SetSerializedField(background, "cornerRadius", 20f);
            SetSerializedField(background, "cornerSegments", 16);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.ColorTint;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Orange;
            colors.selectedColor = Orange;
            colors.pressedColor = BrownDark;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
            button.colors = colors;

            go.AddComponent<MenuButton>();
            AddLabelTMP(go.transform, label, fontSize, TextBrown);

            return button;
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
            int fontSize, Color textColor, Vector2 size, Vector2 anchoredPosition,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            GameObject textGo = new GameObject(name, typeof(RectTransform));
            RectTransform textRT = (RectTransform)textGo.transform;
            textGo.transform.SetParent(parent, false);
            SetFixedRect(textRT, size, anchoredPosition);

            return ConfigureTMP(textGo, content, fontSize, textColor, alignment);
        }

        private static TextMeshProUGUI ConfigureTMP(GameObject textGo, string content, int fontSize,
            Color textColor, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = textColor;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            if (bangersFont != null) tmp.font = bangersFont;
            return tmp;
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

        private static void UpdateBuildSettings()
        {
            List<string> paths = new List<string>
            {
                MainMenuPath,
                LevelSelectPath,
                GameplayPath
            };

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
                Debug.LogError("[LevelSelectBuilder] Field not found on " + target.name + ": " + field);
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
                Debug.LogError("[LevelSelectBuilder] Field not found on " + target.name + ": " + field);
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
                Debug.LogError("[LevelSelectBuilder] Field not found on " + target.name + ": " + field);
                return;
            }
            prop.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedField(Object target, string field, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[LevelSelectBuilder] Field not found on " + target.name + ": " + field);
                return;
            }
            prop.intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}