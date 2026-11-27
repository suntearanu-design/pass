using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Mengatur sesi memasak untuk level yang dipilih di Level Select.
    ///
    /// Data-driven:
    /// - Menu yang tersedia diambil dari <see cref="MenuCatalog"/> berdasarkan level aktif.
    /// - Daftar langkah tiap menu diambil dari <see cref="MenuRecipeBook"/>.
    /// - Manager hanya perlu tahu cara mengeksekusi tiap langkah; menambah menu cukup lewat data.
    ///
    /// Level 1 tetap berperilaku sama seperti sebelumnya: jambu -> blender -> gelas jus,
    /// dan salad lewat tombol Roti / Tomat / Sayur.
    /// </summary>
    public class CookingGameManager : MonoBehaviour
    {
        [Header("Dialog -> Cooking")]
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private CanvasGroup dialogueGroup;
        [SerializeField] private CanvasGroup cookingGroup;

        [Header("Blender / Jus")]
        [SerializeField] private RectTransform blenderZone;
        [SerializeField] private BlenderAnimator blenderAnimator;
        [SerializeField] private DraggableIngredient guava;
        [SerializeField] private GameObject juiceGlass;
        [SerializeField] private float blendDuration = 1.1f;

        [Header("Salad")]
        [SerializeField] private Button[] saladIngredientButtons;
        [SerializeField] private GameObject saladPlate;

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI recipeText;
        [SerializeField] private GameObject completionBanner;

        private const string JuiceStepId = "jus_jambu_blend";

        // Urutan harus sama dengan urutan tombol di saladIngredientButtons (0=Roti, 1=Tomat, 2=Sayur).
        private static readonly string[] SaladStepIds = { "salad_roti", "salad_tomat", "salad_sayur" };

        private readonly Dictionary<string, bool> stepDone = new Dictionary<string, bool>();

        private int currentLevel = 1;
        private bool cookingActive;

        public int CurrentLevel
        {
            get { return currentLevel; }
        }

        private void OnEnable()
        {
            if (dialogueManager != null)
            {
                dialogueManager.DialogueCompleted += StartCooking;
            }

            if (saladIngredientButtons != null)
            {
                for (int i = 0; i < saladIngredientButtons.Length; i++)
                {
                    int index = i;
                    if (saladIngredientButtons[i] != null)
                    {
                        saladIngredientButtons[i].onClick.AddListener(() => OnSaladIngredientClicked(index));
                    }
                }
            }
        }

        private void OnDisable()
        {
            if (dialogueManager != null)
            {
                dialogueManager.DialogueCompleted -= StartCooking;
            }

            if (saladIngredientButtons != null)
            {
                for (int i = 0; i < saladIngredientButtons.Length; i++)
                {
                    if (saladIngredientButtons[i] != null)
                    {
                        saladIngredientButtons[i].onClick.RemoveAllListeners();
                    }
                }
            }
        }

        private void Start()
        {
            currentLevel = GameScenes.SelectedLevel;
            BuildRecipes();

            SetGroup(cookingGroup, 0f, false);

            if (juiceGlass != null) juiceGlass.SetActive(false);
            if (saladPlate != null) saladPlate.SetActive(false);
            if (completionBanner != null) completionBanner.SetActive(false);

            UpdateRecipe();

            if (currentLevel != 1 || dialogueManager == null)
            {
                StartCooking();
            }
        }

        /// <summary>Menyiapkan resep & status langkah untuk semua menu yang terbuka di level ini.</summary>
        private void BuildRecipes()
        {
            stepDone.Clear();

            IReadOnlyList<MenuId> menus = MenuCatalog.GetMenusForLevel(currentLevel);
            for (int i = 0; i < menus.Count; i++)
            {
                MenuRecipe recipe = MenuRecipeBook.Get(menus[i]);
                if (recipe == null)
                {
                    continue;
                }

                if (recipe.Steps == null)
                {
                    continue;
                }

                for (int s = 0; s < recipe.Steps.Length; s++)
                {
                    RecipeStep step = recipe.Steps[s];
                    if (step != null && !string.IsNullOrEmpty(step.Id))
                    {
                        stepDone[step.Id] = false;
                    }
                }
            }
        }

        private void StartCooking()
        {
            if (cookingActive)
            {
                return;
            }

            cookingActive = true;

            if (dialogueManager != null)
            {
                dialogueManager.enabled = false;
            }

            SetGroup(dialogueGroup, 0f, false);
            SetGroup(cookingGroup, 1f, true);
            UpdateRecipe();
        }

        private static void SetGroup(CanvasGroup group, float alpha, bool interactable)
        {
            if (group == null)
            {
                return;
            }
            group.alpha = alpha;
            group.interactable = interactable;
            group.blocksRaycasts = interactable;
        }

        // ---------- Aksi pemain ----------

        public void OnGuavaDropped(DraggableIngredient ingredient)
        {
            if (!cookingActive || IsStepDone(JuiceStepId))
            {
                return;
            }

            if (!stepDone.ContainsKey(JuiceStepId))
            {
                // Menu jus belum terbuka di level ini.
                return;
            }

            if (ingredient != null)
            {
                ingredient.gameObject.SetActive(false);
            }

            StartCoroutine(BlendJuice());
        }

        public void OnSaladIngredientClicked(int index)
        {
            if (!cookingActive)
            {
                return;
            }

            if (SaladStepIds == null || index < 0 || index >= SaladStepIds.Length)
            {
                return;
            }

            string stepId = SaladStepIds[index];
            if (IsStepDone(stepId) || !stepDone.ContainsKey(stepId))
            {
                return;
            }

            if (saladIngredientButtons == null || index >= saladIngredientButtons.Length)
            {
                return;
            }

            CompleteStep(stepId);

            if (saladIngredientButtons[index] != null)
            {
                saladIngredientButtons[index].interactable = false;
            }

            UpdateRecipe();

            if (IsMenuComplete(MenuId.Salad))
            {
                if (saladPlate != null)
                {
                    saladPlate.SetActive(true);
                }
                UpdateRecipe();
                CheckComplete();
            }
        }

        private IEnumerator BlendJuice()
        {
            if (recipeText != null)
            {
                recipeText.text = "MEM BLENDER JAMBU...";
            }

            if (blenderAnimator != null)
            {
                blenderAnimator.Play();
            }

            yield return new WaitForSeconds(blendDuration);

            if (blenderAnimator != null)
            {
                blenderAnimator.Stop();
            }

            CompleteStep(JuiceStepId);

            if (juiceGlass != null)
            {
                juiceGlass.SetActive(true);
            }

            UpdateRecipe();
            CheckComplete();
        }

        // ---------- Status resep ----------

        private bool IsStepDone(string stepId)
        {
            bool done;
            return stepDone.TryGetValue(stepId, out done) && done;
        }

        private void CompleteStep(string stepId)
        {
            if (stepDone.ContainsKey(stepId))
            {
                stepDone[stepId] = true;
            }
        }

        private bool IsMenuComplete(MenuId menu)
        {
            MenuRecipe recipe = MenuRecipeBook.Get(menu);
            if (recipe == null || !recipe.IsConfigured)
            {
                return false;
            }

            for (int i = 0; i < recipe.Steps.Length; i++)
            {
                RecipeStep step = recipe.Steps[i];
                if (step == null || string.IsNullOrEmpty(step.Id))
                {
                    continue;
                }

                if (!IsStepDone(step.Id))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Banner hanya muncul kalau semua menu di level ini resensinya sudah diisi
        /// dan semua langkahnya selesai. Level yang resepnya belum lengkap tidak akan
        /// menampilkan banner palsu.
        /// </summary>
        private void CheckComplete()
        {
            if (completionBanner == null)
            {
                return;
            }

            IReadOnlyList<MenuId> menus = MenuCatalog.GetMenusForLevel(currentLevel);
            if (menus.Count == 0)
            {
                return;
            }

            for (int i = 0; i < menus.Count; i++)
            {
                if (!MenuRecipeBook.IsConfigured(menus[i]))
                {
                    return;
                }

                if (!IsMenuComplete(menus[i]))
                {
                    return;
                }
            }

            completionBanner.SetActive(true);
        }

        private void UpdateRecipe()
        {
            if (recipeText == null)
            {
                return;
            }

            var sb = new StringBuilder();
            sb.Append("RESEP LEVEL ").Append(currentLevel);

            IReadOnlyList<MenuId> menus = MenuCatalog.GetMenusForLevel(currentLevel);
            for (int i = 0; i < menus.Count; i++)
            {
                MenuId menu = menus[i];
                MenuRecipe recipe = MenuRecipeBook.Get(menu);

                sb.Append("\n\n").Append(MenuCatalog.GetDisplayName(menu).ToUpperInvariant());

                if (recipe == null || !recipe.IsConfigured)
                {
                    sb.Append("\n[ ] (resep belum diisi)");
                    continue;
                }

                for (int s = 0; s < recipe.Steps.Length; s++)
                {
                    RecipeStep step = recipe.Steps[s];
                    if (step == null)
                    {
                        continue;
                    }

                    sb.Append('\n').Append(IsStepDone(step.Id) ? "[X] " : "[ ] ").Append(step.Label);
                }
            }

            recipeText.text = sb.ToString();
        }
    }
}
