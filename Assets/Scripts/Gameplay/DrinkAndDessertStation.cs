using UnityEngine;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    public class DrinkAndDessertStation : MonoBehaviour
    {
        [Header("Yogurt")]
        [SerializeField] private Button yogurtBaseButton;
        [SerializeField] private Button strawberryButton;
        [SerializeField] private Button blueberryButton;
        [SerializeField] private Button yogurtReadyButton;
        [SerializeField] private Image yogurtReadyImage;
        [SerializeField] private Sprite strawberryYogurtSprite;
        [SerializeField] private Sprite blueberryYogurtSprite;

        [Header("Milk")]
        [SerializeField] private Button milkDispenserButton;
        [SerializeField] private Button milkGlassButton;

        public Sprite YogurtBaseSprite => GetSprite(yogurtBaseButton);
        public Sprite StrawberrySprite => GetSprite(strawberryButton);
        public Sprite BlueberrySprite => GetSprite(blueberryButton);
        public Sprite YogurtReadySprite => yogurtReadyImage != null && yogurtReadyImage.sprite != null
            ? yogurtReadyImage.sprite
            : (strawberryYogurtSprite != null ? strawberryYogurtSprite : GetSprite(yogurtReadyButton));
        public Sprite MilkDispenserSprite => GetSprite(milkDispenserButton);
        public Sprite MilkGlassSprite => GetSprite(milkGlassButton);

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

        private bool hasYogurtBase = false;
        private bool hasStrawberry = false;
        private bool hasBlueberry = false;
        private bool yogurtReady = false;
        private bool milkReady = false;
        private bool isPouringMilk = false;

        private void Start()
        {
            if (yogurtBaseButton != null) yogurtBaseButton.onClick.AddListener(OnYogurtBaseClicked);
            if (strawberryButton != null) strawberryButton.onClick.AddListener(OnStrawberryClicked);
            if (blueberryButton != null) blueberryButton.onClick.AddListener(OnBlueberryClicked);
            if (yogurtReadyButton != null) yogurtReadyButton.onClick.AddListener(OnYogurtDishClicked);

            if (milkDispenserButton != null) milkDispenserButton.onClick.AddListener(OnMilkDispenserClicked);
            if (milkGlassButton != null) milkGlassButton.onClick.AddListener(OnMilkGlassClicked);

            SetupDiscard(yogurtReadyButton, DiscardYogurt);
            SetupDiscard(milkGlassButton, DiscardMilk);

            ConfigureDrinkButtons();

            UpdateVisuals();
        }

        private void ConfigureDrinkButtons()
        {
            if (yogurtReadyButton != null)
            {
                var drag = yogurtReadyButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.DessertYogurt,
                        onDeliver: dishId =>
                        {
                            hasYogurtBase = false;
                            hasStrawberry = false;
                            hasBlueberry = false;
                            yogurtReady = false;
                            UpdateVisuals();
                        });
                }
            }

            if (milkGlassButton != null)
            {
                var drag = milkGlassButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.Susu,
                        onDeliver: dishId =>
                        {
                            milkReady = false;
                            UpdateVisuals();
                        });
                }
            }
        }

        public void OnYogurtBaseClicked()
        {
            if (yogurtReady) return;

            if (!hasYogurtBase)
            {
                hasStrawberry = false;
                hasBlueberry = false;
            }

            hasYogurtBase = true;
            FlyToYogurtTarget(yogurtBaseButton, "Assets/Sprites/FoodAndDrink/dessert_yogurt.png");
        }

        public void OnStrawberryClicked()
        {
            if (!hasYogurtBase || yogurtReady) return;

            hasStrawberry = true;
            FlyToYogurtTarget(strawberryButton, "Assets/Sprites/FoodAndDrink/dessert_yogurt_stroberry.png", TryFinishYogurt);
        }

        public void OnBlueberryClicked()
        {
            if (!hasYogurtBase || yogurtReady) return;

            hasBlueberry = true;
            FlyToYogurtTarget(blueberryButton, "Assets/Sprites/FoodAndDrink/dessert_yogurt_blueberry.png", TryFinishYogurt);
        }

        private void FlyToYogurtTarget(Button sourceButton, string fallbackSpritePath, System.Action onArrived = null)
        {
            Transform target = yogurtReadyButton != null ? yogurtReadyButton.transform : transform;
            if (sourceButton != null && target != null)
            {
                Sprite sprite = GetSprite(sourceButton);
#if UNITY_EDITOR
                if (sprite == null && !string.IsNullOrEmpty(fallbackSpritePath))
                {
                    sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(fallbackSpritePath);
                }
#endif
                FoodFlyAnimator.Fly(sourceButton, target, sprite, onArrived: onArrived);
            }
            else
            {
                onArrived?.Invoke();
            }
        }

        private void TryFinishYogurt()
        {
            // Dessert Yogurt memakai yogurt + stroberi + blueberry.
            if (yogurtReady || !hasStrawberry || !hasBlueberry) return;

            yogurtReady = true;
            Sprite readySprite = strawberryYogurtSprite != null ? strawberryYogurtSprite : blueberryYogurtSprite;
            if (yogurtReadyImage != null && readySprite != null)
            {
                yogurtReadyImage.sprite = readySprite;
            }
            UpdateVisuals();
        }

        public void OnYogurtDishClicked()
        {
            if (!yogurtReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.DessertYogurt, yogurtReadyButton);
            if (served)
            {
                hasYogurtBase = false;
                hasStrawberry = false;
                hasBlueberry = false;
                yogurtReady = false;
                UpdateVisuals();
            }
        }

        public void OnMilkDispenserClicked()
        {
            if (milkReady || isPouringMilk) return;

            if (milkDispenserButton != null && milkGlassButton != null)
            {
                isPouringMilk = true;
                Image milkGlassImg = milkGlassButton.GetComponent<Image>();
                Sprite milkSprite = milkGlassImg != null ? milkGlassImg.sprite : null;
                FoodFlyAnimator.Fly(
                    milkDispenserButton,
                    milkGlassButton.transform,
                    milkSprite,
                    onArrived: () =>
                    {
                        isPouringMilk = false;
                        milkReady = true;
                        UpdateVisuals();
                    });
            }
            else
            {
                milkReady = true;
                UpdateVisuals();
            }
        }

        public void OnMilkGlassClicked()
        {
            if (!milkReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Susu, milkGlassButton);
            if (served)
            {
                milkReady = false;
                UpdateVisuals();
            }
        }

        private void UpdateVisuals()
        {
            if (yogurtReadyButton != null) yogurtReadyButton.gameObject.SetActive(yogurtReady);
            if (milkGlassButton != null) milkGlassButton.gameObject.SetActive(milkReady);
        }

        private void DiscardYogurt()
        {
            hasYogurtBase = false;
            hasStrawberry = false;
            hasBlueberry = false;
            yogurtReady = false;
            UpdateVisuals();
        }

        private void DiscardMilk()
        {
            milkReady = false;
            UpdateVisuals();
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
