using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    public class RiceStation : MonoBehaviour
    {
        [Header("Inputs")]
        [SerializeField] private Button riceBowlButton;
        [SerializeField] private StoveStation stoveStation;

        [Header("Dishes on Display")]
        [SerializeField] private Button ricePlateButton;
        [SerializeField] private Button riceBallButton;

        private bool hasRice = false;
        private bool hasRiceBall = false;

        private void Start()
        {
            if (riceBowlButton != null)
            {
                riceBowlButton.onClick.AddListener(OnRiceBowlClicked);
            }

            if (ricePlateButton != null)
            {
                ricePlateButton.onClick.AddListener(OnRicePlateClicked);
            }

            if (riceBallButton != null)
            {
                riceBallButton.onClick.AddListener(OnRiceBallClicked);
            }

            SetupDiscard(ricePlateButton, DiscardRicePlate);
            SetupDiscard(riceBallButton, DiscardRiceBall);

            ConfigureRiceButtons();

            UpdateVisuals();
        }

        private void ConfigureRiceButtons()
        {
            if (ricePlateButton != null)
            {
                var drag = ricePlateButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.Nasi,
                        onDeliver: dishId => { hasRice = false; UpdateVisuals(); });
                }
            }

            if (riceBallButton != null)
            {
                var drag = riceBallButton.GetComponent<DraggableDish>();
                if (drag != null)
                {
                    drag.Configure(MenuId.RiceBallAyamTeriyaki,
                        onDeliver: dishId => { hasRiceBall = false; UpdateVisuals(); });
                }
            }
        }

        public void OnRiceBowlClicked()
        {
            // If in level 4 or 5 and has cooked chicken, can craft Rice Ball!
            if (RestaurantGameManager.Instance.CurrentLevel >= 4 && stoveStation != null && stoveStation.HasCookedChicken() && !hasRiceBall)
            {
                stoveStation.ConsumeCookedChicken();
                hasRiceBall = true;
                UpdateVisuals();
                return;
            }

            // Otherwise, scoop regular rice plate
            if (!hasRice)
            {
                hasRice = true;
                UpdateVisuals();
            }
        }

        public void OnRicePlateClicked()
        {
            if (!hasRice) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.Nasi);
            if (served)
            {
                hasRice = false;
                UpdateVisuals();
            }
        }

        public void OnRiceBallClicked()
        {
            if (!hasRiceBall) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.RiceBallAyamTeriyaki);
            if (served)
            {
                hasRiceBall = false;
                UpdateVisuals();
            }
        }

        private void UpdateVisuals()
        {
            if (ricePlateButton != null) ricePlateButton.gameObject.SetActive(hasRice);
            if (riceBallButton != null) riceBallButton.gameObject.SetActive(hasRiceBall);
        }

        /// <summary>Nasi / rice ball yang sudah jadi bisa diseret ke tempat sampah.</summary>
        private void DiscardRicePlate()
        {
            hasRice = false;
            UpdateVisuals();
        }

        private void DiscardRiceBall()
        {
            hasRiceBall = false;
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
