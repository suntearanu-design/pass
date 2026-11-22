using UnityEngine;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Menyesuaikan skala artboard 735x339 supaya pas di dalam Canvas.
    /// Mendukung alignBottom supaya meja dapur mentok ke bagian paling bawah layar.
    /// </summary>
    public class ArtboardFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 referenceSize = new Vector2(735f, 339f);
        [SerializeField] private float padding = 0f;
        [SerializeField] private bool alignBottom = true;

        private RectTransform rect;
        private RectTransform parentRect;

        private void Awake()
        {
            rect = (RectTransform)transform;
            parentRect = transform.parent as RectTransform;
        }

        private void OnEnable()
        {
            Fit();
        }

        private void LateUpdate()
        {
            Fit();
        }

        public void Fit()
        {
            if (rect == null || parentRect == null)
            {
                return;
            }

            float width = parentRect.rect.width - padding * 2f;
            float height = parentRect.rect.height - padding * 2f;
            if (width <= 0f || height <= 0f)
            {
                return;
            }

            // Gunakan skala yang menjaga aspek rasio dan mengisi layar dengan baik
            float scale = Mathf.Min(width / referenceSize.x, height / referenceSize.y);
            if (scale <= 0f)
            {
                return;
            }

            rect.localScale = Vector3.one * scale;

            if (alignBottom)
            {
                rect.pivot = new Vector2(0.5f, 0f);
                rect.anchorMin = new Vector2(0.5f, 0f);
                rect.anchorMax = new Vector2(0.5f, 0f);
                rect.anchoredPosition = Vector2.zero;
            }
            else
            {
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
            }
        }
    }
}
