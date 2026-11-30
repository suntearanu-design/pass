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
        private bool isServeReserved = false;

        private RectTransform customerVisualRt;
        private CanvasGroup customerVisualCg;
        private RectTransform orderBubbleRt;
        private RectTransform feedbackRt;
        private Vector2 baseCustomerPos;
        private Vector3 baseCustomerScale = Vector3.one;
        private Vector3 baseBubbleScale = Vector3.one;
        private Vector2 baseFeedbackPos;
        private bool layoutCached = false;
        private bool isEntering = false;
        private float idlePhase = 0f;
        private Coroutine activeAnimRoutine;

        public bool IsOccupied => isOccupied && !isLeaving && !isServeReserved;
        public MenuId CurrentOrder => currentOrder;
        public Transform ServeTargetTransform =>
            orderBubble != null ? orderBubble.transform :
            (customerImage != null ? customerImage.transform : transform);

        public event System.Action<CustomerSlot, bool> OnCustomerLeft; // (slot, wasSatisfied)
        public event System.Action<CustomerSlot> OnOrderServed;

        private void Awake()
        {
            CacheLayout();
            ClearSlotImmediate();
        }

        private void Update()
        {
            if (!isOccupied || isLeaving || isEntering) return;

            float ratio = maxPatience > 0f ? Mathf.Clamp01(currentPatience / maxPatience) : 1f;
            float t = Time.time + idlePhase;

            if (customerVisualRt != null)
            {
                if (ratio <= 0.25f)
                {
                    // Gelisah saat kesabaran menipis: goyang cepat kiri-kanan & sedikit memantul.
                    float shakeX = Mathf.Sin(t * 22f) * 4f;
                    float bounceY = Mathf.Abs(Mathf.Sin(t * 11f)) * 4f;
                    customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(shakeX, bounceY);
                    customerVisualRt.localScale = baseCustomerScale;
                }
                else
                {
                    // Napas halus / idle bobbing.
                    float bobY = Mathf.Sin(t * 2.4f) * 2.5f;
                    float breath = 1f + Mathf.Sin(t * 2.4f) * 0.012f;
                    customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(0f, bobY);
                    customerVisualRt.localScale = new Vector3(
                        baseCustomerScale.x * breath,
                        baseCustomerScale.y * (2f - breath),
                        baseCustomerScale.z);
                }
            }

            if (orderBubbleRt != null && orderBubble != null && orderBubble.activeSelf)
            {
                float bubbleScale = ratio <= 0.25f
                    ? 1f + Mathf.Sin(t * 12f) * 0.06f
                    : 1f + Mathf.Sin(t * 3f) * 0.025f;
                orderBubbleRt.localScale = baseBubbleScale * bubbleScale;
            }
        }

        private void CacheLayout()
        {
            if (layoutCached) return;
            layoutCached = true;

            if (customerVisual != null)
            {
                customerVisualRt = customerVisual.GetComponent<RectTransform>();
                if (customerVisualRt != null)
                {
                    baseCustomerPos = customerVisualRt.anchoredPosition;
                    baseCustomerScale = customerVisualRt.localScale;
                }

                customerVisualCg = customerVisual.GetComponent<CanvasGroup>();
                if (customerVisualCg == null)
                {
                    customerVisualCg = customerVisual.AddComponent<CanvasGroup>();
                }
            }

            if (orderBubble != null)
            {
                orderBubbleRt = orderBubble.GetComponent<RectTransform>();
                if (orderBubbleRt != null)
                {
                    baseBubbleScale = orderBubbleRt.localScale;
                }

                // Tap balon pesanan pelanggan untuk langsung membuka foto resep menu tersebut.
                Button bubbleBtn = orderBubble.GetComponent<Button>();
                if (bubbleBtn == null)
                {
                    bubbleBtn = orderBubble.AddComponent<Button>();
                    bubbleBtn.transition = Selectable.Transition.None;
                }
                bubbleBtn.onClick.RemoveListener(OnOrderBubbleClicked);
                bubbleBtn.onClick.AddListener(OnOrderBubbleClicked);
            }

            if (floatingFeedbackText != null)
            {
                feedbackRt = floatingFeedbackText.GetComponent<RectTransform>();
                if (feedbackRt != null)
                {
                    baseFeedbackPos = feedbackRt.anchoredPosition;
                }
            }
        }

        public void SpawnCustomer(MenuId order, float patience, Sprite orderSprite, Sprite customerSprite = null)
        {
            CacheLayout();
            StopActiveAnim();

            currentOrder = order;
            maxPatience = patience > 0 ? patience : 25f;
            currentPatience = maxPatience;
            isOccupied = true;
            isLeaving = false;
            isServeReserved = false;
            idlePhase = Random.Range(0f, Mathf.PI * 2f);

            if (customerImage != null)
            {
                if (customerSprite != null)
                {
                    customerImage.sprite = customerSprite;
                }
                customerImage.color = Color.white;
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

            activeAnimRoutine = StartCoroutine(SpawnRoutine());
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

        public void ReserveForServe()
        {
            if (!IsOccupied) return;
            isServeReserved = true;
        }

        private void OnOrderBubbleClicked()
        {
            if (!IsOccupied || RecipeBookUI.Instance == null) return;
            RecipeBookUI.Instance.Show(currentOrder);
        }

        public void ServeOrder()
        {
            if (!isOccupied || isLeaving) return;

            StopActiveAnim();
            isServeReserved = false;
            isLeaving = true;
            AudioManager.EnsureInstance().PlayCoin();
            OnOrderServed?.Invoke(this);
            activeAnimRoutine = StartCoroutine(ServeRoutine());
        }

        private IEnumerator SpawnRoutine()
        {
            isEntering = true;

            if (orderBubbleRt != null)
            {
                orderBubbleRt.localScale = Vector3.zero;
            }

            // Pelanggan masuk dari bawah dengan fade-in & sedikit memantul.
            float enterDuration = 0.32f;
            float elapsed = 0f;
            Vector2 startPos = baseCustomerPos + new Vector2(0f, -35f);

            while (elapsed < enterDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / enterDuration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);

                if (customerVisualRt != null)
                {
                    customerVisualRt.anchoredPosition = Vector2.Lerp(startPos, baseCustomerPos, eased);
                    float pop = 1f + Mathf.Sin(t * Mathf.PI) * 0.06f;
                    customerVisualRt.localScale = new Vector3(
                        baseCustomerScale.x * (2f - pop),
                        baseCustomerScale.y * pop,
                        baseCustomerScale.z);
                }

                if (customerVisualCg != null)
                {
                    customerVisualCg.alpha = eased;
                }

                yield return null;
            }

            if (customerVisualRt != null)
            {
                customerVisualRt.anchoredPosition = baseCustomerPos;
                customerVisualRt.localScale = baseCustomerScale;
            }
            if (customerVisualCg != null) customerVisualCg.alpha = 1f;

            // Balon pesanan muncul dengan pop elastis.
            float bubbleDuration = 0.22f;
            elapsed = 0f;
            while (elapsed < bubbleDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / bubbleDuration);
                float overshoot = 1f + 2.5f * Mathf.Pow(t - 1f, 3f) + 1.5f * Mathf.Pow(t - 1f, 2f);
                if (orderBubbleRt != null)
                {
                    orderBubbleRt.localScale = baseBubbleScale * Mathf.Max(0f, overshoot);
                }
                yield return null;
            }

            if (orderBubbleRt != null) orderBubbleRt.localScale = baseBubbleScale;
            isEntering = false;
            activeAnimRoutine = null;
        }

        private IEnumerator ServeRoutine()
        {
            if (orderBubble != null) orderBubble.SetActive(false);

            if (floatingFeedbackText != null)
            {
                floatingFeedbackText.text = "+25 Koin!";
                floatingFeedbackText.color = Color.yellow;
                floatingFeedbackText.gameObject.SetActive(true);
                if (feedbackRt != null) feedbackRt.anchoredPosition = baseFeedbackPos;
            }

            float totalDuration = 0.9f;
            float elapsed = 0f;
            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / totalDuration);

                if (customerVisualRt != null)
                {
                    if (t < 0.45f)
                    {
                        // Lompat senang saat menerima pesanan.
                        float hopT = t / 0.45f;
                        float jump = Mathf.Abs(Mathf.Sin(hopT * Mathf.PI * 2f)) * 18f;
                        float stretch = 1f + Mathf.Sin(hopT * Mathf.PI * 2f) * 0.08f;
                        customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(0f, jump);
                        customerVisualRt.localScale = new Vector3(
                            baseCustomerScale.x * (2f - stretch),
                            baseCustomerScale.y * stretch,
                            baseCustomerScale.z);
                    }
                    else
                    {
                        // Meluncur pergi sambil memudar.
                        float exitT = (t - 0.45f) / 0.55f;
                        float easedExit = exitT * exitT;
                        customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(0f, -30f * easedExit);
                        customerVisualRt.localScale = baseCustomerScale * Mathf.Lerp(1f, 0.9f, easedExit);
                        if (customerVisualCg != null) customerVisualCg.alpha = 1f - easedExit;
                    }
                }

                if (feedbackRt != null)
                {
                    feedbackRt.anchoredPosition = baseFeedbackPos + new Vector2(0f, t * 32f);
                }

                yield return null;
            }

            activeAnimRoutine = null;
            OnCustomerLeft?.Invoke(this, true);
            ClearSlotImmediate();
        }

        public void LeaveAngry()
        {
            if (!IsOccupied) return;

            StopActiveAnim();
            isLeaving = true;
            activeAnimRoutine = StartCoroutine(AngryRoutine());
        }

        private IEnumerator AngryRoutine()
        {
            if (orderBubble != null) orderBubble.SetActive(false);

            if (floatingFeedbackText != null)
            {
                floatingFeedbackText.text = "Kabur!";
                floatingFeedbackText.color = Color.red;
                floatingFeedbackText.gameObject.SetActive(true);
                if (feedbackRt != null) feedbackRt.anchoredPosition = baseFeedbackPos;
            }

            Color angryTint = new Color(1f, 0.55f, 0.55f, 1f);
            float totalDuration = 0.9f;
            float elapsed = 0f;
            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / totalDuration);

                if (customerImage != null)
                {
                    customerImage.color = Color.Lerp(Color.white, angryTint, Mathf.Min(1f, t * 3f));
                }

                if (customerVisualRt != null)
                {
                    if (t < 0.45f)
                    {
                        // Gemetar marah kiri-kanan.
                        float shake = Mathf.Sin(t * 45f) * 9f * (1f - t);
                        customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(shake, 0f);
                    }
                    else
                    {
                        // Kabur ke samping sambil memudar.
                        float exitT = (t - 0.45f) / 0.55f;
                        float easedExit = exitT * exitT;
                        customerVisualRt.anchoredPosition = baseCustomerPos + new Vector2(45f * easedExit, -12f * easedExit);
                        if (customerVisualCg != null) customerVisualCg.alpha = 1f - easedExit;
                    }
                }

                if (feedbackRt != null)
                {
                    feedbackRt.anchoredPosition = baseFeedbackPos + new Vector2(0f, t * 28f);
                }

                yield return null;
            }

            activeAnimRoutine = null;
            OnCustomerLeft?.Invoke(this, false);
            ClearSlotImmediate();
        }

        private void StopActiveAnim()
        {
            if (activeAnimRoutine != null)
            {
                StopCoroutine(activeAnimRoutine);
                activeAnimRoutine = null;
            }
            isEntering = false;
        }

        public void ClearSlotImmediate()
        {
            StopActiveAnim();
            isOccupied = false;
            isLeaving = false;
            isServeReserved = false;

            if (customerVisualRt != null)
            {
                customerVisualRt.anchoredPosition = baseCustomerPos;
                customerVisualRt.localScale = baseCustomerScale;
            }
            if (customerVisualCg != null) customerVisualCg.alpha = 1f;
            if (customerImage != null) customerImage.color = Color.white;
            if (orderBubbleRt != null) orderBubbleRt.localScale = baseBubbleScale;
            if (feedbackRt != null) feedbackRt.anchoredPosition = baseFeedbackPos;

            if (customerVisual != null) customerVisual.SetActive(false);
            if (orderBubble != null) orderBubble.SetActive(false);
            if (floatingFeedbackText != null) floatingFeedbackText.gameObject.SetActive(false);
        }
    }
}
