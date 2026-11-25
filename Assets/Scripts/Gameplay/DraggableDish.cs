using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Membuat hidangan yang sudah jadi bisa diseret ke tempat sampah.
    /// Klik tetap berfungsi untuk menyajikan hidangan; seret lalu lepas di tempat sampah untuk membuangnya.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class DraggableDish : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        /// <summary>Dipanggil saat hidangan dibuang. Diisi oleh station pemilik hidangan.</summary>
        public System.Action OnDiscard;

        /// <summary>False kalau hidangan belum jadi (mis. tungku masih kosong).</summary>
        public bool CanDrag = true;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Vector2 originalPosition;
        private bool isDragging;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!CanDrag) return;

            EnsureInitialized();
            isDragging = true;
            originalPosition = rectTransform.anchoredPosition;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0.85f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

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

            if (IsOverTrash(eventData))
            {
                Discard();
            }
            else
            {
                rectTransform.anchoredPosition = originalPosition;
            }
        }

        public void Discard()
        {
            OnDiscard?.Invoke();
            rectTransform.anchoredPosition = originalPosition;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
        }

        private static bool IsOverTrash(PointerEventData eventData)
        {
            GameObject hit = eventData.pointerCurrentRaycast.gameObject;
            return hit != null && hit.GetComponentInParent<TrashBin>() != null;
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
