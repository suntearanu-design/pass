using System;

namespace MasakMasak.Gameplay
{
    /// <summary>Stasiun kerja di dapur. Dipakai untuk memetakan langkah resep ke area layout.</summary>
    public enum StationId
    {
        None = 0,
        Blender = 1,
        CuttingBoard = 2,
        Stove = 3,
        RiceCooker = 4,
        Fridge = 5,
        ServingCounter = 6
    }

    /// <summary>Jenis interaksi yang dibutuhkan sebuah langkah resep.</summary>
    public enum RecipeAction
    {
        /// <summary>Seret bahan ke stasiun (contoh: jambu ke blender).</summary>
        DragToStation = 0,

        /// <summary>Klik bahan di baki (contoh: roti, tomat, sayur untuk salad).</summary>
        ClickIngredient = 1,

        /// <summary>Klik stasiun untuk memproses (contoh: kompor, magic com).</summary>
        TapStation = 2,

        /// <summary>Langkah tunggu tanpa input pemain.</summary>
        Wait = 3
    }

    /// <summary>Satu langkah dalam resep sebuah menu.</summary>
    [Serializable]
    public class RecipeStep
    {
        /// <summary>Kunci unik, dipakai manager untuk menandai langkah selesai. Jangan diubah sembarangan.</summary>
        public string Id;

        /// <summary>Teks yang tampil di daftar resep.</summary>
        public string Label;

        public RecipeAction Action;

        public StationId Station;

        public RecipeStep(string id, string label, RecipeAction action, StationId station = StationId.None)
        {
            Id = id;
            Label = label;
            Action = action;
            Station = station;
        }
    }

    /// <summary>Resep lengkap untuk satu menu.</summary>
    [Serializable]
    public class MenuRecipe
    {
        public MenuId Menu;

        public RecipeStep[] Steps;

        public MenuRecipe(MenuId menu, params RecipeStep[] steps)
        {
            Menu = menu;
            Steps = steps ?? new RecipeStep[0];
        }

        /// <summary>False kalau resepnya belum diisi (menu masih TODO).</summary>
        public bool IsConfigured
        {
            get { return Steps != null && Steps.Length > 0; }
        }
    }
}
