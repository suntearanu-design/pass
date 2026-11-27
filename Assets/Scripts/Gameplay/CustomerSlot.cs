using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    public class CustomerSlot : MonoBehaviour
    {
        [Header("UI Visuals")]
        [SerializeField] private GameObject customerVisual;
        [SerializeField] private Image customerImage;
        [SerializeField] private GameObject orderBubble;
        [SerializeField] private Image orderIcon;
        [SerializeField] private Image patienceBarFill;
        [SerializeField] private TextMeshProUGUI floatingFeedbackText;

        [Header("Visual Feedback Colors")]
        [SerializeField] private Color patienceHighColor = new Color(0.2f, 0.85f, 0.3f);
        [SerializeField] private Color patienceMediumColor = new Color(0.95f, 0.75f, 0.1f);
        [SerializeField] private Color patienceLowColor = new Color(0.9f, 0.25f, 0.2f);

        private MenuId currentOrder;
        private float maxPatience = 25f;
        private float currentPatience = 25f;
        private bool isOccupied = false;
        private bool isLeaving = false;

        public bool IsOccupied => isOccupied && !isLeaving;
        public MenuId CurrentOrder => currentOrder;

        public event System.Action<CustomerSlot, bool> OnCustomerLeft; // (slot, wasSatisfied)

        private void Awake()
        {
            ClearSlotImmediate();
        }

        public void SpawnCustomer(MenuId order, float patience, Sprite orderSprite, Sprite customerSprite = null)
        {
            currentOrder = order;
            maxPatience = patience > 0 ? patience : 25f;
            currentPatience = maxPatience;
            isOccupied = true;
            isLeaving = false;

            if (customerImage != null && customerSprite != null)
            {
                customerImage.sprite = customerSprite;
            }

            if (orderSprite == null && RestaurantGameManager.Instance != null)
            {
                orderSprite = RestaurantGameManager.Instance.GetMenuSprite(order);
            }

            if (orderIcon != null)
            {
                orderIcon.sprite = orderSprite;
                orderIcon.enabled = orderSprite != null;
                orderIcon.color = Color.white;
                orderIcon.gameObject.SetActive(orderSprite != null);
            }

            if (customerVisual != null) customerVisual.SetActive(true);
            if (orderBubble != null) orderBubble.SetActive(true);
            if (floatingFeedbackText != null) floatingFeedbackText.gameObject.SetActive(false);

            UpdatePatienceVisual();
            AudioManager.EnsureInstance().PlayCustomerVoice();
        }

        public void TickPatience(float deltaTime)
        {
            if (!IsOccupied) return;

            currentPatience -= deltaTime;
            UpdatePatienceVisual();

            if (currentPatience <= 0f)
            {
                LeaveAngry();
            }
        }

        private void UpdatePatienceVisual()
        {
            if (patienceBarFill == null) return;

            float ratio = Mathf.Clamp01(currentPatience / maxPatience);
            patienceBarFill.fillAmount = ratio;

            if (ratio > 0.5f)
            {
                patienceBarFill.color = patienceHighColor;
            }
            else if (ratio > 0.25f)
            {
                patienceBarFill.color = patienceMediumColor;
            }
            else
            {
                patienceBarFill.color = patienceLowColor;
            }
        }

        public void ServeOrder()
        {
            if (!IsOccupied) return;

            isLeaving = true;
            AudioManager.EnsureInstance().PlayCoin();
            StartCoroutine(ServeRoutine());
        }

        private IEnumerator ServeRoutine()
        {
            if (orderBubble != null) orderBubble.SetActive(false);

            if (floatingFeedbackText != null)
            {
                floatingFeedbackText.text = "+25 Koin!";
                floatingFeedbackText.color = Color.yellow;
                floatingFeedbackText.gameObject.SetActive(true);
            }

            yield return new WaitForSeconds(1.0f);

            OnCustomerLeft?.Invoke(this, true);
            ClearSlotImmediate();
        }

        public void LeaveAngry()
        {
            if (!IsOccupied) return;

            isLeaving = true;
            StartCoroutine(AngryRoutine());
        }

        private IEnumerator AngryRoutine()
        {
            if (orderBubble != null) orderBubble.SetActive(false);

            if (floatingFeedbackText != null)
            {
                floatingFeedbackText.text = "Kabur!";
                floatingFeedbackText.color = Color.red;
                floatingFeedbackText.gameObject.SetActive(true);
            }

            yield return new WaitForSeconds(1.0f);

            OnCustomerLeft?.Invoke(this, false);
            ClearSlotImmediate();
        }

        public void ClearSlotImmediate()
        {
            isOccupied = false;
            isLeaving = false;
            if (customerVisual != null) customerVisual.SetActive(false);
            if (orderBubble != null) orderBubble.SetActive(false);
            if (floatingFeedbackText != null) floatingFeedbackText.gameObject.SetActive(false);
        }
    }
}
