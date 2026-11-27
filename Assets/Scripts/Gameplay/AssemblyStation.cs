using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    public class AssemblyStation : MonoBehaviour
    {
        [Header("Ingredients Inputs")]
        [SerializeField] private Button breadButton;
        [SerializeField] private Button lettuceButton;
        [SerializeField] private Button tomatoButton;
        [SerializeField] private Button cucumberButton;
        [SerializeField] private Button eggButton;

        [Header("Display on Cutting Board")]
        [SerializeField] private Button saladDisplayButton;
        [SerializeField] private Button sandwichDisplayButton;
        [SerializeField] private Image workInProgressImage;

        public Sprite BreadSprite => GetSprite(breadButton);
        public Sprite LettuceSprite => GetSprite(lettuceButton);
        public Sprite TomatoSprite => GetSprite(tomatoButton);
        public Sprite CucumberSprite => GetSprite(cucumberButton);
        public Sprite EggSprite => GetSprite(eggButton);
        public Sprite SaladSprite => GetSprite(saladDisplayButton);
        public Sprite SandwichSprite => GetSprite(sandwichDisplayButton);

        private static Sprite GetSprite(Component c)
        {
            if (c == null) return null;
            Image[] images = c.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null && images[i].sprite != null)
                {
                    return images[i].sprite;
                }
            }
            return null;
        }

        // Assembly tracking
        private bool hasBread = false;
        private bool hasLettuce = false;
        private bool hasTomato = false;
        private bool hasCucumber = false;
        private bool hasEgg = false;

        private bool saladReady = false;
        private bool sandwichReady = false;

        private void Start()
        {
            if (breadButton != null) breadButton.onClick.AddListener(OnBreadClicked);
            if (lettuceButton != null) lettuceButton.onClick.AddListener(OnLettuceClicked);
            if (tomatoButton != null) tomatoButton.onClick.AddListener(OnTomatoClicked);
            if (cucumberButton != null) cucumberButton.onClick.AddListener(OnCucumberClicked);
            if (eggButton != null) eggButton.onClick.AddListener(OnEggClicked);

            if (saladDisplayButton != null) saladDisplayButton.onClick.AddListener(OnSaladDishClicked);
            if (sandwichDisplayButton != null) sandwichDisplayButton.onClick.AddListener(OnSandwichDishClicked);

            SetupDiscard(saladDisplayButton, ClearBoard);
            SetupDiscard(sandwichDisplayButton, ClearBoard);

            ConfigureDishButtons();

            ClearBoard();
        }

        private void ConfigureDishButtons()
        {
            if (saladDisplayButton != null)
            {
                var drag = saladDisplayButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.Salad, onDeliver: dishId => ClearBoard());
                }
            }

            if (sandwichDisplayButton != null)
            {
                var drag = sandwichDisplayButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.Sandwich, onDeliver: dishId => ClearBoard());
                }
            }
        }

        public void OnBreadClicked()
        {
            FlyIngredientToBoard(breadButton, "Assets/Sprites/FoodAndDrink/sandwich_roti.png", () => hasBread = true);
        }

        public void OnLettuceClicked()
        {
            FlyIngredientToBoard(lettuceButton, "Assets/Sprites/FoodAndDrink/sandwich_selada.png", () => hasLettuce = true);
        }

        public void OnTomatoClicked()
        {
            FlyIngredientToBoard(tomatoButton, "Assets/Sprites/FoodAndDrink/sandwich_tomat.png", () => hasTomato = true);
        }

        public void OnCucumberClicked()
        {
            FlyIngredientToBoard(cucumberButton, "Assets/Sprites/FoodAndDrink/sandwich_timun.png", () => hasCucumber = true);
        }

        public void OnEggClicked()
        {
            FlyIngredientToBoard(eggButton, "Assets/Sprites/FoodAndDrink/sandwich_telur.png", () => hasEgg = true);
        }

        private void FlyIngredientToBoard(Button sourceButton, string fallbackSpritePath, System.Action markIngredient)
        {
            Transform target = workInProgressImage != null
                ? workInProgressImage.transform
                : (sandwichDisplayButton != null ? sandwichDisplayButton.transform :
                  (saladDisplayButton != null ? saladDisplayButton.transform : transform));

            if (sourceButton != null && target != null)
            {
                Sprite sprite = GetSprite(sourceButton);
#if UNITY_EDITOR
                if (sprite == null && !string.IsNullOrEmpty(fallbackSpritePath))
                {
                    sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(fallbackSpritePath);
                }
#endif
                FoodFlyAnimator.Fly(
                    sourceButton,
                    target,
                    sprite,
                    onArrived: () =>
                    {
                        markIngredient?.Invoke();
                        CheckCompletion();
                    });
            }
            else
            {
                markIngredient?.Invoke();
                CheckCompletion();
            }
        }

        private void CheckCompletion()
        {
            // Sandwich: Roti + Telur + Tomat + Sayur (selada).
            // Timun tetap bisa dipakai sebagai pengganti sayur.
            bool hasVeggie = hasLettuce || hasCucumber;
            sandwichReady = hasBread && hasEgg && hasTomato && hasVeggie;

            // Salad: Sayur + Tomat (tanpa roti/telur).
            saladReady = !hasBread && !hasEgg && hasLettuce && hasTomato;

            if (sandwichDisplayButton != null) sandwichDisplayButton.gameObject.SetActive(sandwichReady);
            if (saladDisplayButton != null) saladDisplayButton.gameObject.SetActive(saladReady);
        }

        public void OnSaladDishClicked()
        {
            if (!saladReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Salad, saladDisplayButton);
            if (served)
            {
                ClearBoard();
            }
        }

        public void OnSandwichDishClicked()
        {
            if (!sandwichReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Sandwich, sandwichDisplayButton);
            if (served)
            {
                ClearBoard();
            }
        }

        public void ClearBoard()
        {
            hasBread = false;
            hasLettuce = false;
            hasTomato = false;
            hasCucumber = false;
            hasEgg = false;
            saladReady = false;
            sandwichReady = false;

            if (saladDisplayButton != null) saladDisplayButton.gameObject.SetActive(false);
            if (sandwichDisplayButton != null) sandwichDisplayButton.gameObject.SetActive(false);
            if (workInProgressImage != null) workInProgressImage.gameObject.SetActive(false);
        }

        private static void SetupDiscard(Button button, System.Action onDiscard)
        {
            if (button == null) return;

            DraggableDish drag = button.GetComponent<DraggableDish>();
            if (drag == null)
            {
                drag = button.gameObject.AddComponent<DraggableDish>();
            }

            drag.OnDiscard = onDiscard;
        }
    }
}
