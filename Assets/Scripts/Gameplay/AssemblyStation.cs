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
            hasBread = true;
            CheckCompletion();
        }

        public void OnLettuceClicked()
        {
            hasLettuce = true;
            CheckCompletion();
        }

        public void OnTomatoClicked()
        {
            hasTomato = true;
            CheckCompletion();
        }

        public void OnCucumberClicked()
        {
            hasCucumber = true;
            CheckCompletion();
        }

        public void OnEggClicked()
        {
            hasEgg = true;
            CheckCompletion();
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

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Salad);
            if (served)
            {
                ClearBoard();
            }
        }

        public void OnSandwichDishClicked()
        {
            if (!sandwichReady) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Sandwich);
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
