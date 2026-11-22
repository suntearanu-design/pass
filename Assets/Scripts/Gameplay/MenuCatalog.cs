using System.Collections.Generic;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Daftar menu yang ada di game.
    /// Urutan enum sengaja dibuat kronologis sesuai level saat menu pertama terbuka.
    /// </summary>
    public enum MenuId
    {
        Salad = 0,
        JusJambu = 1,
        Sandwich = 2,
        Susu = 3,
        Nasi = 4,
        Ayam = 5,
        Sayur = 6,
        DessertYogurt = 7,
        RiceBallAyamTeriyaki = 8
    }

    /// <summary>
    /// Sumber tunggal untuk progres menu per level.
    ///
    /// Aturan (sesuai desain):
    /// - Level 1: Salad, Jus Jambu
    /// - Level 2: + Sandwich, Susu
    /// - Level 3: + Nasi, Ayam, Sayur
    /// - Level 4: + Dessert Yogurt, Rice Ball Ayam Teriyaki
    /// - Level 5: semua menu terbuka
    ///
    /// Unlock bersifat kumulatif: menu level sebelumnya tetap terbuka.
    /// Level di luar 1..<see cref="MaxLevel"/> akan di-clamp.
    /// </summary>
    public static class MenuCatalog
    {
        public const int MinLevel = 1;
        public const int MaxLevel = 5;

        // Menu yang BARU terbuka di tiap level (bukan akumulasi).
        private static readonly MenuId[] Level1Unlocks =
        {
            MenuId.Salad,
            MenuId.JusJambu
        };

        private static readonly MenuId[] Level2Unlocks =
        {
            MenuId.Sandwich,
            MenuId.Susu
        };

        private static readonly MenuId[] Level3Unlocks =
        {
            MenuId.Nasi,
            MenuId.Ayam,
            MenuId.Sayur
        };

        private static readonly MenuId[] Level4Unlocks =
        {
            MenuId.DessertYogurt,
            MenuId.RiceBallAyamTeriyaki
        };

        // Level 5 tidak menambah menu baru; semua sudah terbuka di level 4.
        private static readonly MenuId[] Level5Unlocks = new MenuId[0];

        private static readonly MenuId[][] UnlocksByLevel =
        {
            Level1Unlocks,
            Level2Unlocks,
            Level3Unlocks,
            Level4Unlocks,
            Level5Unlocks
        };

        /// <summary>Semua menu, dipakai untuk validasi dan UI katalog.</summary>
        public static readonly IReadOnlyList<MenuId> AllMenus = new[]
        {
            MenuId.Salad,
            MenuId.JusJambu,
            MenuId.Sandwich,
            MenuId.Susu,
            MenuId.Nasi,
            MenuId.Ayam,
            MenuId.Sayur,
            MenuId.DessertYogurt,
            MenuId.RiceBallAyamTeriyaki
        };

        /// <summary>Menu yang terbuka (akumulatif) saat pemain berada di <paramref name="level"/>.</summary>
        public static IReadOnlyList<MenuId> GetMenusForLevel(int level)
        {
            int capped = ClampLevel(level);
            var result = new List<MenuId>();

            for (int i = 0; i < capped; i++)
            {
                MenuId[] unlocks = UnlocksByLevel[i];
                for (int j = 0; j < unlocks.Length; j++)
                {
                    if (!result.Contains(unlocks[j]))
                    {
                        result.Add(unlocks[j]);
                    }
                }
            }

            return result;
        }

        /// <summary>Menu yang baru terbuka tepat di <paramref name="level"/>.</summary>
        public static IReadOnlyList<MenuId> GetNewlyUnlockedAt(int level)
        {
            return UnlocksByLevel[ClampLevel(level) - 1];
        }

        public static bool IsUnlocked(MenuId menu, int level)
        {
            IReadOnlyList<MenuId> menus = GetMenusForLevel(level);
            for (int i = 0; i < menus.Count; i++)
            {
                if (menus[i] == menu)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Level terkecil di mana menu ini bisa dimasak.</summary>
        public static int GetUnlockLevel(MenuId menu)
        {
            for (int i = 0; i < UnlocksByLevel.Length; i++)
            {
                MenuId[] unlocks = UnlocksByLevel[i];
                for (int j = 0; j < unlocks.Length; j++)
                {
                    if (unlocks[j] == menu)
                    {
                        return i + MinLevel;
                    }
                }
            }

            return MaxLevel;
        }

        /// <summary>Nama tampilan untuk UI dan teks resep.</summary>
        public static string GetDisplayName(MenuId menu)
        {
            switch (menu)
            {
                case MenuId.Salad: return "Salad";
                case MenuId.JusJambu: return "Jus Jambu";
                case MenuId.Sandwich: return "Sandwich";
                case MenuId.Susu: return "Susu";
                case MenuId.Nasi: return "Nasi";
                case MenuId.Ayam: return "Ayam";
                case MenuId.Sayur: return "Sayur";
                case MenuId.DessertYogurt: return "Dessert Yogurt";
                case MenuId.RiceBallAyamTeriyaki: return "Rice Ball Ayam Teriyaki";
                default: return menu.ToString();
            }
        }

        private static int ClampLevel(int level)
        {
            if (level < MinLevel)
            {
                return MinLevel;
            }

            if (level > MaxLevel)
            {
                return MaxLevel;
            }

            return level;
        }
    }
}
