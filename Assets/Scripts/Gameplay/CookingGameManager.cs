using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Level 1: selesai dialog -> masak.
    /// Jambu diseret ke blender, diblender (animasi 3 frame), lalu gelas jus muncul.
    /// Salad dibuat dengan menekan Roti, Tomat, Sayur.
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

        private readonly HashSet<int> saladClicks = new HashSet<int>();
        private bool cookingActive;
        private bool juiceDone;
        private bool saladDone;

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
            SetGroup(cookingGroup, 0f, false);

            if (juiceGlass != null) juiceGlass.SetActive(false);
            if (saladPlate != null) saladPlate.SetActive(false);
            if (completionBanner != null) completionBanner.SetActive(false);

            UpdateRecipe();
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

        public void OnGuavaDropped(DraggableIngredient ingredient)
        {
            if (!cookingActive || juiceDone)
            {
                return;
            }

            if (ingredient != null)
            {
                ingredient.gameObject.SetActive(false);
            }

            StartCoroutine(BlendJuice());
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

            juiceDone = true;
            if (juiceGlass != null)
            {
                juiceGlass.SetActive(true);
            }

            UpdateRecipe();
            CheckComplete();
        }

        public void OnSaladIngredientClicked(int index)
        {
            if (!cookingActive || saladDone)
            {
                return;
            }

            if (saladIngredientButtons == null || index < 0 || index >= saladIngredientButtons.Length)
            {
                return;
            }

            saladClicks.Add(index);

            if (saladIngredientButtons[index] != null)
            {
                saladIngredientButtons[index].interactable = false;
            }

            UpdateRecipe();

            if (saladClicks.Count >= 3)
            {
                saladDone = true;
                if (saladPlate != null)
                {
                    saladPlate.SetActive(true);
                }
                UpdateRecipe();
                CheckComplete();
            }
        }

        private void CheckComplete()
        {
            if (juiceDone && saladDone && completionBanner != null)
            {
                completionBanner.SetActive(true);
            }
        }

        private void UpdateRecipe()
        {
            if (recipeText == null)
            {
                return;
            }

            string juiceStep = juiceDone ? "[X] Jambu diblender" : "[ ] Seret jambu ke blender";
            string roti = saladClicks.Contains(0) ? "[X] Roti" : "[ ] Roti";
            string tomat = saladClicks.Contains(1) ? "[X] Tomat" : "[ ] Tomat";
            string sayur = saladClicks.Contains(2) ? "[X] Sayur" : "[ ] Sayur";

            recipeText.text =
                "RESEP LEVEL 1\n\n" +
                "JUS JAMBU\n" + juiceStep + "\n\n" +
                "SALAD\n" + roti + "\n" + tomat + "\n" + sayur;
        }
    }
}
