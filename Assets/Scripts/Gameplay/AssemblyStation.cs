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

            ClearBoard();
        }

        public void OnBreadClicked()
        {
            if (saladReady || sandwichReady) return;
            hasBread = true;
            CheckCompletion();
        }

        public void OnLettuceClicked()
        {
            if (saladReady || sandwichReady) return;
            hasLettuce = true;
            CheckCompletion();
        }

        public void OnTomatoClicked()
        {
            if (saladReady || sandwichReady) return;
            hasTomato = true;
            CheckCompletion();
        }

        public void OnCucumberClicked()
        {
            if (saladReady || sandwichReady) return;
            hasCucumber = true;
            CheckCompletion();
        }

        public void OnEggClicked()
        {
            if (saladReady || sandwichReady) return;
            hasEgg = true;
            CheckCompletion();
        }

        private void CheckCompletion()
        {
            // Sandwich: Bread + Egg (or Bread + Veggies)
            if (hasBread && (hasEgg || (hasLettuce && hasTomato) || hasCucumber))
            {
                sandwichReady = true;
                if (sandwichDisplayButton != null) sandwichDisplayButton.gameObject.SetActive(true);
                return;
            }

            // Salad: Lettuce + Tomato (tanpa roti)
            if (!hasBread && hasLettuce && hasTomato)
            {
                saladReady = true;
                if (saladDisplayButton != null) saladDisplayButton.gameObject.SetActive(true);
                return;
            }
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
    }
}
