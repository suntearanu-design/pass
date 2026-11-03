using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.UI
{
    /// <summary>
    /// Menggeser ScrollRect horizontal agar tombol yang sedang dipilih tetap terlihat.
    /// Dipakai untuk navigasi keyboard pada peta level yang lebih lebar dari layar.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class ScrollIntoViewOnSelect : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private float padding = 40f;

        public ScrollRect ScrollRect
        {
            get { return scrollRect; }
            set { scrollRect = value; }
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (scrollRect == null || scrollRect.content == null)
            {
                return;
            }

            RectTransform content = scrollRect.content;
            RectTransform viewport = scrollRect.viewport != null
                ? scrollRect.viewport
                : (RectTransform)scrollRect.transform;
            RectTransform item = (RectTransform)transform;

            float contentWidth = content.rect.width;
            float viewportWidth = viewport.rect.width;
            float maxScroll = Mathf.Max(0f, contentWidth - viewportWidth);

            if (maxScroll <= 0f)
            {
                return;
            }

            Vector3 worldCenter = item.TransformPoint(item.rect.center);
            float itemCenterX = content.InverseTransformPoint(worldCenter).x;
            float itemHalfWidth = item.rect.width * 0.5f;
            float itemLeft = itemCenterX - itemHalfWidth;
            float itemRight = itemCenterX + itemHalfWidth;

            float viewLeft = scrollRect.horizontalNormalizedPosition * maxScroll;
            float viewRight = viewLeft + viewportWidth;

            bool fullyVisible =
                itemLeft >= viewLeft + padding &&
                itemRight <= viewRight - padding;

            if (fullyVisible)
            {
                return;
            }

            float target = Mathf.Clamp(itemCenterX - viewportWidth * 0.5f, 0f, maxScroll);
            scrollRect.horizontalNormalizedPosition = target / maxScroll;
        }
    }
}
