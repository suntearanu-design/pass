using UnityEditor;
using UnityEngine;

namespace MasakMasak.EditorTools
{
    /// <summary>
    /// Menyiapkan semua gambar di Assets/AsetLevel1 sebagai Sprite untuk Unity 2D.
    /// </summary>
    public static class Level1AssetImporter
    {
        private const string Folder = "Assets/Background/AsetLevel1";

        private static readonly string[] SpriteFolders = new[]
        {
            "Assets/Background/AsetLevel1",
            "Assets/Sprites/FoodAndDrink",
            "Assets/Sprites/Tools"
        };

        [MenuItem("Tools/MasakMasak/Import Level 1 Assets")]
        public static void Import()
        {
            ImportFolder(Folder, false);
        }

        [MenuItem("Tools/MasakMasak/Import All Sprite Assets")]
        public static void ImportAll()
        {
            int total = 0;
            foreach (string folder in SpriteFolders)
            {
                total += ImportFolder(folder, true);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Level1AssetImporter] Total sprite siap: " + total);
        }

        public static int ImportFolder(string folder, bool enableReadable)
        {
            if (!AssetDatabase.IsValidFolder(folder)) return 0;

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            int count = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    continue;
                }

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
                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    changed = true;
                }
                if (importer.filterMode != FilterMode.Bilinear)
                {
                    importer.filterMode = FilterMode.Bilinear;
                    changed = true;
                }
                if (!importer.alphaIsTransparency)
                {
                    importer.alphaIsTransparency = true;
                    changed = true;
                }
                if (importer.maxTextureSize < 2048)
                {
                    importer.maxTextureSize = 2048;
                    changed = true;
                }
                if (enableReadable && !importer.isReadable)
                {
                    importer.isReadable = true;
                    changed = true;
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                }
                count++;
            }

            if (!enableReadable)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            Debug.Log("[Level1AssetImporter] Sprite siap: " + count + " file dari " + folder);
            return count;
        }
    }

    /// <summary>Trigger sekali pakai supaya import jalan otomatis saat editor refresh.</summary>
    [InitializeOnLoad]
    public static class Level1ImportTrigger
    {
        private const string Sentinel = "Assets/Editor/.import_level1_assets";

        static Level1ImportTrigger()
        {
            EditorApplication.delayCall += TryImport;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.delayCall += TryImport;
            }
        }

        private static void TryImport()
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
            catch (System.Exception e)
            {
                Debug.LogWarning("[Level1ImportTrigger] " + e.Message);
            }

            Level1AssetImporter.ImportAll();
        }
    }
}
