using UnityEngine;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Menyesuaikan skala artboard 735x339 supaya pas di dalam Canvas.
    /// Semua elemen di dalam artboard memakai koordinat gambar asli, jadi mudah ditata.
    /// </summary>
    public class ArtboardFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 referenceSize = new Vector2(735f, 339f);
        [SerializeField] private float padding = 0f;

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

        private void Fit()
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

            float scale = Mathf.Min(width / referenceSize.x, height / referenceSize.y);
            if (scale <= 0f)
            {
                return;
            }

            transform.localScale = Vector3.one * scale;
        }
    }
}
