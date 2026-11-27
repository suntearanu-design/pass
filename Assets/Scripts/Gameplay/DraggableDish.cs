using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Hidangan siap saji yang bisa diseret.
    ///
    /// - Seret ke tempat sampah = buang (OnDiscard).
    /// - Seret ke CustomerSlot yang memesan MenuId yang sama = antar dengan animasi terbang,
    ///   lalu pelanggan dilayani (OnDeliver).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class DraggableDish : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Identitas Hidangan")]
        [Tooltip("MenuId hidangan ini. Diisi oleh station pemilik agar bisa diantar ke pelanggan.")]
        [SerializeField] private MenuId dishId;
        [Tooltip("Aktifkan agar hidangan ini bisa diantar ke pelanggan (bukan cuma dibuang).")]
        [SerializeField] private bool hasDishId;
        [SerializeField] private bool canDeliver = true;

        [Header("Pengaturan Animasi Antar")]
        [SerializeField] private float flyDuration = 0.35f;

        /// <summary>Dipanggil saat hidangan dibuang ke tempat sampah.</summary>
        public System.Action OnDiscard;

        /// <summary>Dipanggil saat hidangan berhasil diantar ke pelanggan. Parameter: MenuId hidangan.</summary>
        public System.Action<MenuId> OnDeliver;

        /// <summary>False kalau hidangan belum bisa diseret/diantar.</summary>
        public bool CanDrag = true;

        public MenuId DishId => dishId;
        public bool HasDishId => hasDishId;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Vector2 originalAnchoredPosition;
        private bool isDragging;
        private bool isFlying;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!CanDrag || isFlying) return;

            EnsureInitialized();
            isDragging = true;
            originalAnchoredPosition = rectTransform.anchoredPosition;
            rectTransform.SetAsLastSibling();
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0.85f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging || isFlying) return;

            Vector3 lossy = rectTransform.lossyScale;
            float scaleX = Mathf.Approximately(lossy.x, 0f) ? 1f : lossy.x;
            float scaleY = Mathf.Approximately(lossy.y, 0f) ? 1f : lossy.y;
            rectTransform.anchoredPosition += new Vector2(eventData.delta.x / scaleX, eventData.delta.y / scaleY);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            isDragging = false;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;

            if (isFlying) return;

            GameObject hit = eventData.pointerCurrentRaycast.gameObject;
            CustomerSlot slot = hit != null ? hit.GetComponentInParent<CustomerSlot>() : null;

            // Antar ke pelanggan yang memesan menu yang sama.
            if (slot != null &&
                canDeliver &&
                hasDishId &&
                slot.IsOccupied &&
                slot.CurrentOrder == dishId)
            {
                StartCoroutine(FlyToSlot(slot));
                return;
            }

            // Buang ke tempat sampah.
            if (IsOverTrash(eventData))
            {
                Discard();
                return;
            }

            // Kembali ke posisi asal.
            rectTransform.anchoredPosition = originalAnchoredPosition;
        }

        private IEnumerator FlyToSlot(CustomerSlot slot)
        {
            isFlying = true;
            canvasGroup.blocksRaycasts = false;

            RectTransform slotRect = slot.transform as RectTransform;
            Vector3 startWorld = rectTransform.position;
            Vector3 endWorld = slotRect != null ? slotRect.position : rectTransform.position;

            float elapsed = 0f;
            while (elapsed < flyDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / flyDuration;
                t = t * t * (3f - 2f * t); // smoothstep
                rectTransform.position = Vector3.LerpUnclamped(startWorld, endWorld, t);
                yield return null;
            }

            rectTransform.position = endWorld;
            isFlying = false;

            // Layani pelanggan di tujuan.
            slot.ServeOrder();

            // Beritahu station pemilik agar hidangan dikonsumsi / direset.
            OnDeliver?.Invoke(dishId);

            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;

            // Kembalikan ke posisi asal jika objek tetap aktif.
            if (gameObject.activeInHierarchy)
            {
                rectTransform.anchoredPosition = originalAnchoredPosition;
            }
        }

        public void Discard()
        {
            OnDiscard?.Invoke();
            rectTransform.anchoredPosition = originalAnchoredPosition;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
        }

        private static bool IsOverTrash(PointerEventData eventData)
        {
            GameObject hit = eventData.pointerCurrentRaycast.gameObject;
            return hit != null && hit.GetComponentInParent<TrashBin>() != null;
        }

        /// <summary>Konfigurasi hidangan agar bisa diantar ke pelanggan.</summary>
        public void Configure(MenuId dishId, System.Action onDiscard = null, System.Action<MenuId> onDeliver = null)
        {
            this.dishId = dishId;
            this.hasDishId = true;
            if (onDiscard != null) this.OnDiscard = onDiscard;
            if (onDeliver != null) this.OnDeliver = onDeliver;
        }

        private void EnsureInitialized()
        {
            if (rectTransform == null)
            {
                rectTransform = (RectTransform)transform;
            }

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }
        }
    }
}
