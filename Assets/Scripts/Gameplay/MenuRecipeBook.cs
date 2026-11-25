using System.Collections.Generic;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Resep per menu. Ini satu-satunya tempat yang mendefinisikan langkah tiap menu.
    /// Semua 9 menu sehat kini terkonfigurasi lengkap.
    /// </summary>
    public static class MenuRecipeBook
    {
        private static readonly Dictionary<MenuId, MenuRecipe> Recipes = Build();

        public static MenuRecipe Get(MenuId menu)
        {
            MenuRecipe recipe;
            return Recipes.TryGetValue(menu, out recipe) ? recipe : null;
        }

        public static bool IsConfigured(MenuId menu)
        {
            MenuRecipe recipe = Get(menu);
            return recipe != null && recipe.IsConfigured;
        }

        private static Dictionary<MenuId, MenuRecipe> Build()
        {
            var recipes = new Dictionary<MenuId, MenuRecipe>();

            // ---------- LEVEL 1 ----------
            recipes[MenuId.Salad] = new MenuRecipe(
                MenuId.Salad,
                new RecipeStep("salad_selada", "Selada", RecipeAction.ClickIngredient, StationId.CuttingBoard),
                new RecipeStep("salad_tomat", "Tomat", RecipeAction.ClickIngredient, StationId.CuttingBoard));

            recipes[MenuId.JusJambu] = new MenuRecipe(
                MenuId.JusJambu,
                new RecipeStep("jus_jambu_blend", "Blender Jambu", RecipeAction.TapStation, StationId.Blender));

            // ---------- LEVEL 2 ----------
            recipes[MenuId.Sandwich] = new MenuRecipe(
                MenuId.Sandwich,
                new RecipeStep("sandwich_roti", "Roti Tawar", RecipeAction.ClickIngredient, StationId.CuttingBoard),
                new RecipeStep("sandwich_telur", "Telur", RecipeAction.ClickIngredient, StationId.CuttingBoard),
                new RecipeStep("sandwich_tomat", "Tomat", RecipeAction.ClickIngredient, StationId.CuttingBoard),
                new RecipeStep("sandwich_sayur", "Sayur", RecipeAction.ClickIngredient, StationId.CuttingBoard));

            recipes[MenuId.Susu] = new MenuRecipe(
                MenuId.Susu,
                new RecipeStep("susu_pour", "Tuang Segelas Susu", RecipeAction.TapStation, StationId.Fridge));

            // ---------- LEVEL 3 ----------
            recipes[MenuId.Nasi] = new MenuRecipe(
                MenuId.Nasi,
                new RecipeStep("nasi_scoop", "Sendok Nasi dari Baskom", RecipeAction.TapStation, StationId.RiceCooker));

            recipes[MenuId.Ayam] = new MenuRecipe(
                MenuId.Ayam,
                new RecipeStep("ayam_grill", "Panggang Ayam di Kompor", RecipeAction.TapStation, StationId.Stove));

            recipes[MenuId.Sayur] = new MenuRecipe(
                MenuId.Sayur,
                new RecipeStep("sayur_cook", "Masak Sayur Bayam", RecipeAction.TapStation, StationId.Stove));

            // ---------- LEVEL 4 ----------
            recipes[MenuId.DessertYogurt] = new MenuRecipe(
                MenuId.DessertYogurt,
                new RecipeStep("yogurt_base", "Cup Yogurt", RecipeAction.TapStation, StationId.ServingCounter),
                new RecipeStep("yogurt_topping", "Topping Buah", RecipeAction.ClickIngredient, StationId.ServingCounter));

            recipes[MenuId.RiceBallAyamTeriyaki] = new MenuRecipe(
                MenuId.RiceBallAyamTeriyaki,
                new RecipeStep("riceball_nasi", "Nasi Baskom", RecipeAction.TapStation, StationId.RiceCooker),
                new RecipeStep("riceball_ayam", "Ayam Teriyaki", RecipeAction.ClickIngredient, StationId.CuttingBoard));

            return recipes;
        }
    }
}
