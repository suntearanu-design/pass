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
    /// <summary>
    /// Menyusun Level 1 di Gameplay.unity memakai aset asli dari Assets/AsetLevel1.
    /// Semua layer 735x339 ditumpuk tepat sesuai posisi gambar aslinya.
    /// </summary>
    public static class Level1SceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Gameplay.unity";
        private const string FontPath = "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset";
        private const string PanelPath = "Assets/UI/panel_cream.png";
        private const string AssetFolder = "Assets/Background/AsetLevel1";
        private const string CropFolder = AssetFolder + "/Crops";

        private static readonly Vector2 ArtSize = new Vector2(735f, 339f);
        private static readonly Color Brown = new Color(0.30f, 0.14f, 0.03f, 1f);
        private static readonly Color Orange = new Color(0.78f, 0.38f, 0.08f, 1f);

        private static TMP_FontAsset font;
        private static Sprite panelSprite;

        [MenuItem("Tools/MasakMasak/Build Level 1 Scene %#b")]
        public static void Build()
        {
            // Pastikan semua gambar sudah jadi Sprite sebelum dibaca builder.
            Level1AssetImporter.Import();

            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PanelPath);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Canvas canvas = Object.FindObjectOfType<Canvas>();
            DialogueManager dialogueManager = Object.FindObjectOfType<DialogueManager>();
            if (canvas == null || dialogueManager == null)
            {
                Debug.LogError("[Level1SceneBuilder] Canvas atau DialogueManager tidak ditemukan.");
                return;
            }

            GameObject gameManager = GameObject.Find("GameManager");
            if (gameManager == null)
            {
                gameManager = new GameObject("GameManager");
            }

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            CanvasGroup dialogueGroup = EnsureDialogueGroup(canvas.transform);
            GameObject oldUi = GameObject.Find("Level1CookingUI");
            if (oldUi != null)
            {
                Object.DestroyImmediate(oldUi);
            }

            CookingGameManager cook = gameManager.GetComponent<CookingGameManager>();
            if (cook == null)
            {
                cook = gameManager.AddComponent<CookingGameManager>();
            }

            BuildCookingUi(canvas.transform, cook, dialogueManager, dialogueGroup);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Level1SceneBuilder] Level 1 scene berhasil dibangun. (layout gambar)");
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

        private static void BuildCookingUi(Transform canvas, CookingGameManager cook,
            DialogueManager dialogueManager, CanvasGroup dialogueGroup)
        {
            GameObject root = new GameObject("Level1CookingUI", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(canvas, false);
            Stretch((RectTransform)root.transform);

            CanvasGroup cookingGroup = root.GetComponent<CanvasGroup>();
            cookingGroup.alpha = 0f;
            cookingGroup.interactable = false;
            cookingGroup.blocksRaycasts = false;

            // Artboard 735x339; diskalakan oleh ArtboardFitter supaya pas di layar.
            GameObject board = new GameObject("Artboard", typeof(RectTransform), typeof(ArtboardFitter));
            board.transform.SetParent(root.transform, false);
            RectTransform boardRt = (RectTransform)board.transform;
            Fixed(boardRt, ArtSize, Vector2.zero);

            // background_lv1.png HANYA acuan hasil akhir, BUKAN dipasang di scene.
            // Tidak ada WallBase cream yang menutupi area gambar.
            // Aset statis: tiap objek sudah di-crop, diletakkan pada posisi aslinya.
            PlaceStaticCrops(boardRt.transform);

            // Blender + animasi 3 frame: posisi & ukuran hasil fitting ke gambar acuan.
            RectTransform blender = CreateCroppedImage("Blender", boardRt.transform,
                CropFolder + "/blender_idle.png", new Vector2(95f, 142f), new Vector2(320f, -25f), true);
            BlenderAnimator animator = blender.gameObject.AddComponent<BlenderAnimator>();
            SetField(animator, "blenderImage", blender.GetComponent<Image>());
            SetField(animator, "idleSprite", LoadSprite(CropFolder + "/blender_idle.png"));
            SetField(animator, "leftSprite", LoadSprite(CropFolder + "/blender_left.png"));
            SetField(animator, "rightSprite", LoadSprite(CropFolder + "/blender_right.png"));
            SetField(animator, "frameDuration", 0.12f);

            // Gelas jus (muncul setelah diblender).
            GameObject juice = CreateCroppedImage("JuiceGlass", boardRt.transform,
                CropFolder + "/juice_crop.png", new Vector2(36f, 55f), new Vector2(194f, -67f), false).gameObject;
            juice.SetActive(false);

            // Jambu yang bisa diseret (posisi persis seperti gambar acuan).
            GameObject guavaGo = CreateCroppedImage("Guava", boardRt.transform,
                CropFolder + "/guava_crop.png", new Vector2(55f, 63f), new Vector2(-277f, -129f), true).gameObject;
            DraggableIngredient draggable = guavaGo.AddComponent<DraggableIngredient>();
            SetField(draggable, "dropZone", blender);
            SetField(draggable, "cookingManager", cook);

            // Piring salad (muncul setelah 3 bahan ditekan).
            GameObject salad = CreateCroppedImage("SaladPlate", boardRt.transform,
                CropFolder + "/salad_cutout.png", new Vector2(72f, 82f), new Vector2(135f, -60f), false).gameObject;
            salad.SetActive(false);

            // Roti asli dari aset (dipotong dari background_lv1.png), bukan ikon gambar.
            Button roti = CreateIngredientButton("Roti", boardRt.transform,
                CropFolder + "/roti_from_asset.png", new Vector2(64f, 73f), new Vector2(-35f, -66f));
            CreateLabel(roti.transform, "ROTI", new Vector2(0f, -48f));

            // Kotak panjang coklat tua, tomat & sayur rapat berdampingan.
            CreateColorImage("IngredientBox", boardRt.transform,
                new Color(0.32f, 0.17f, 0.07f, 1f), new Vector2(130f, 62f), new Vector2(58f, -138f));

            Button tomat = CreateIngredientButton("Tomat", boardRt.transform,
                CropFolder + "/icon_tomat.png", new Vector2(46f, 46f), new Vector2(35f, -142f));
            Button sayur = CreateIngredientButton("Sayur", boardRt.transform,
                CropFolder + "/icon_sayur.png", new Vector2(46f, 46f), new Vector2(82f, -139f));
            CreateLabel(tomat.transform, "TOMAT", new Vector2(0f, -32f));
            CreateLabel(sayur.transform, "SAYUR", new Vector2(0f, -38f));

            // Catatan resep: dirapikan ke tengah, teks rata tengah & dikunci supaya tidak keluar.
            RectTransform note = CreatePanel("RecipeNote", boardRt.transform,
                new Vector2(180f, 168f), new Vector2(0f, 82f));
            note.gameObject.AddComponent<RectMask2D>();
            TextMeshProUGUI recipeText = CreateText("RecipeText", note, "", 11, Brown, TextAlignmentOptions.Top);
            recipeText.rectTransform.offsetMin = new Vector2(14f, 12f);
            recipeText.rectTransform.offsetMax = new Vector2(-14f, -12f);

            // Banner selesai.
            RectTransform banner = CreatePanel("CompletionBanner", boardRt.transform,
                new Vector2(320f, 48f), new Vector2(0f, 138f));
            CreateText("BannerText", banner, "LEVEL 1 SELESAI!  Jus & Salad siap", 17, Orange,
                TextAlignmentOptions.Center);
            banner.gameObject.SetActive(false);

            // Wiring CookingGameManager.
            SetField(cook, "dialogueManager", dialogueManager);
            SetField(cook, "dialogueGroup", dialogueGroup);
            SetField(cook, "cookingGroup", cookingGroup);
            SetField(cook, "blenderZone", blender);
            SetField(cook, "blenderAnimator", animator);
            SetField(cook, "guava", draggable);
            SetField(cook, "juiceGlass", juice);
            SetField(cook, "blendDuration", 1.1f);
            SetField(cook, "saladIngredientButtons", new Object[] { roti, tomat, sayur });
            SetField(cook, "saladPlate", salad);
            SetField(cook, "recipeText", recipeText);
            SetField(cook, "completionBanner", banner.gameObject);
        }

        /// <summary>
        /// Menaruh tiap objek statis sebagai gambar tersendiri pada posisi aslinya
        /// di artboard 735x339 (bukan layer penuh yang saling menutupi).
        /// </summary>
        private static void PlaceStaticCrops(Transform parent)
        {
            // nama crop, lebar, tinggi, posisi x, posisi y
            string[] data =
            {
                "layer_meja_png.png,735,182,0,-78",
                "layer_kulkas_png.png,207,78,-199.5,-130.5",
                "layer_meja_1_png.png,137,33,-289.5,-12.5",
                "layer_meja_2_png.png,605,29,49.5,-12.5",
                "layer_meja_3_png.png,140,33,-56.5,-12.5",
                "layer_meja_4_png.png,124,34,66.5,-11.5",
                "layer_meja_5_png.png,138,34,189.5,-11.5",
                "layer_mrja_6_png.png,135,34,294.5,-11.5",
                "layer_rak_png.png,510,303,102,-17.5",
                "layer_kompor_png.png,181,62,-127.5,-61.5",
                "layer_talenan_png.png,177,57,266.5,-71.5",
                "layer_tutup_png.png,90,100,-296.5,-45.5"
            };

            foreach (string entry in data)
            {
                string[] p = entry.Split(',');
                CreateCroppedImage(p[0], parent, CropFolder + "/" + p[0],
                    new Vector2(float.Parse(p[1]), float.Parse(p[2])),
                    new Vector2(float.Parse(p[3]), float.Parse(p[4])), false);
            }
        }

        private static Sprite LoadSprite(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static RectTransform CreateLayerImage(string name, Transform parent, Sprite sprite)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Stretch(rt);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.raycastTarget = false;
            return rt;
        }

        private static RectTransform CreateCroppedImage(string name, Transform parent, string path,
            Vector2 size, Vector2 position, bool raycast)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Fixed(rt, size, position);
            Image image = go.GetComponent<Image>();
            image.sprite = LoadSprite(path);
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.raycastTarget = raycast;
            return rt;
        }

        private static void CreateColorImage(string name, Transform parent, Color color, Vector2 size, Vector2 position)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Fixed(rt, size, position);
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private static RectTransform CreatePanel(string name, Transform parent, Vector2 size, Vector2 position)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Fixed(rt, size, position);
            Image image = go.GetComponent<Image>();
            image.sprite = panelSprite;
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            return rt;
        }

        private static Button CreateIngredientButton(string name, Transform parent, string spritePath,
            Vector2 size, Vector2 position)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Fixed(rt, size, position);

            Image image = go.GetComponent<Image>();
            image.sprite = LoadSprite(spritePath);
            image.preserveAspect = true;
            image.raycastTarget = true;

            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.9f, 0.7f, 1f);
            colors.pressedColor = new Color(0.9f, 0.7f, 0.45f, 1f);
            colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.5f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string content, int size,
            Color color, TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);

            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.enableWordWrapping = true;
            text.raycastTarget = false;
            text.fontStyle = FontStyles.Bold;
            if (font != null)
            {
                text.font = font;
            }
            return text;
        }

        private static void CreateLabel(Transform parent, string content, Vector2 position)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            Fixed(rt, new Vector2(100f, 24f), position);

            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = 12;
            text.color = Brown;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            text.fontStyle = FontStyles.Bold;
            if (font != null)
            {
                text.font = font;
            }
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Fixed(RectTransform rt, Vector2 size, Vector2 position)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = position;
        }

        private static void SetField(Object target, string field, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[Level1SceneBuilder] Field tidak ditemukan: " + field);
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetField(Object target, string field, Object[] values)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[Level1SceneBuilder] Field tidak ditemukan: " + field);
                return;
            }
            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetField(Object target, string field, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError("[Level1SceneBuilder] Field tidak ditemukan: " + field);
                return;
            }
            prop.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Trigger sekali pakai saat editor masuk Edit Mode.</summary>
    [InitializeOnLoad]
    public static class Level1BuildTrigger
    {
        private const string Sentinel = "Assets/Editor/.build_level1_scene";

        static Level1BuildTrigger()
        {
            EditorApplication.update += TryBuild;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.delayCall += TryBuild;
            }
        }

        private static void TryBuild()
        {
            if (!System.IO.File.Exists(Sentinel))
            {
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            try
            {
                System.IO.File.Delete(Sentinel);
            }
            catch (System.Exception)
            {
                return;
            }

            Level1SceneBuilder.Build();
        }
    }
}
