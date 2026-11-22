using UnityEngine;
using UnityEngine.UI;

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

        private bool hasYogurtBase = false;
        private bool yogurtReady = false;
        private bool milkReady = false;

        private void Start()
        {
            if (yogurtBaseButton != null) yogurtBaseButton.onClick.AddListener(OnYogurtBaseClicked);
            if (strawberryButton != null) strawberryButton.onClick.AddListener(OnStrawberryClicked);
            if (blueberryButton != null) blueberryButton.onClick.AddListener(OnBlueberryClicked);
            if (yogurtReadyButton != null) yogurtReadyButton.onClick.AddListener(OnYogurtDishClicked);

            if (milkDispenserButton != null) milkDispenserButton.onClick.AddListener(OnMilkDispenserClicked);
            if (milkGlassButton != null) milkGlassButton.onClick.AddListener(OnMilkGlassClicked);

            UpdateVisuals();
        }

        public void OnYogurtBaseClicked()
        {
            if (yogurtReady) return;
            hasYogurtBase = true;
        }

        public void OnStrawberryClicked()
        {
            if (!hasYogurtBase || yogurtReady) return;

            yogurtReady = true;
            if (yogurtReadyImage != null && strawberryYogurtSprite != null)
            {
                yogurtReadyImage.sprite = strawberryYogurtSprite;
            }
            UpdateVisuals();
        }

        public void OnBlueberryClicked()
        {
            if (!hasYogurtBase || yogurtReady) return;

            yogurtReady = true;
            if (yogurtReadyImage != null && blueberryYogurtSprite != null)
            {
                yogurtReadyImage.sprite = blueberryYogurtSprite;
            }
            UpdateVisuals();
        }

        public void OnYogurtDishClicked()
        {
            if (!yogurtReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.DessertYogurt);
            if (served)
            {
                hasYogurtBase = false;
                yogurtReady = false;
                UpdateVisuals();
            }
        }

        public void OnMilkDispenserClicked()
        {
            if (milkReady) return;
            milkReady = true;
            UpdateVisuals();
        }

        public void OnMilkGlassClicked()
        {
            if (!milkReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Susu);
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
    }
}
