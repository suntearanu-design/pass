using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Menggerakkan salinan visual makanan/bahan dari posisi asal ke tujuan saat di-tap.
    /// </summary>
    public class FoodFlyAnimator : MonoBehaviour
    {
        private static FoodFlyAnimator runner;

        public static void Fly(
            Component source,
            Transform target,
            Sprite overrideSprite = null,
            float duration = 0.34f,
            float endScale = 0.85f,
            float arcHeight = 20f,
            Action onArrived = null)
        {
            if (source == null || target == null)
            {
                onArrived?.Invoke();
                return;
            }

            Canvas canvas = source.GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                canvas = target.GetComponentInParent<Canvas>();
            }

            if (canvas == null)
            {
                onArrived?.Invoke();
                return;
            }

            Canvas rootCanvas = canvas.rootCanvas;
            Sprite sprite = overrideSprite != null ? overrideSprite : FindSprite(source);
            sprite = SpriteCropper.GetTightSprite(sprite);
            if (sprite == null)
            {
                onArrived?.Invoke();
                return;
            }

            FoodFlyAnimator host = EnsureRunner(rootCanvas);
            host.StartCoroutine(host.FlyRoutine(
                rootCanvas.transform,
                source.transform as RectTransform,
                source.transform.position,
                target.position,
                sprite,
                duration,
                endScale,
                arcHeight,
                onArrived));
        }

        private static FoodFlyAnimator EnsureRunner(Canvas rootCanvas)
        {
            if (runner != null)
            {
                return runner;
            }

            runner = rootCanvas.GetComponent<FoodFlyAnimator>();
            if (runner == null)
            {
                runner = rootCanvas.gameObject.AddComponent<FoodFlyAnimator>();
            }
            return runner;
        }

        private static Sprite FindSprite(Component source)
        {
            Image img = source.GetComponent<Image>();
            if (img != null && img.sprite != null)
            {
                return img.sprite;
            }

            img = source.GetComponentInChildren<Image>();
            return img != null ? img.sprite : null;
        }

        private IEnumerator FlyRoutine(
            Transform parent,
            RectTransform sourceRt,
            Vector3 startPos,
            Vector3 endPos,
            Sprite sprite,
            float duration,
            float endScale,
            float arcHeight,
            Action onArrived)
        {
            GameObject go = new GameObject("FlyingFood", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);
            go.transform.SetAsLastSibling();

            RectTransform rt = (RectTransform)go.transform;
            rt.position = startPos;
            Vector2 baseSize = sourceRt != null && sourceRt.rect.size.sqrMagnitude > 1f
                ? sourceRt.rect.size
                : new Vector2(80f, 80f);
            rt.sizeDelta = new Vector2(
                Mathf.Clamp(baseSize.x, 64f, 120f),
                Mathf.Clamp(baseSize.y, 64f, 120f));

            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;

            CanvasGroup cg = go.GetComponent<CanvasGroup>();
            cg.interactable = false;
            cg.blocksRaycasts = false;
            cg.alpha = 1f;

            float safeDuration = Mathf.Max(duration, 0.08f);
            float elapsed = 0f;

            // Arah gerak horizontal dipakai untuk sedikit memiringkan item seolah sedang diseret tangan.
            float dx = endPos.x - startPos.x;
            float dragTilt = Mathf.Clamp(-dx * 0.02f, -10f, 10f);

            while (elapsed < safeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / safeDuration);

                // EaseInOutCubic: mulai halus (seperti baru diangkat), meluncur cepat di tengah, lalu melambat saat sampai di target.
                float eased = t < 0.5f
                    ? 4f * t * t * t
                    : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

                Vector3 pos = Vector3.Lerp(startPos, endPos, eased);
                pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
                rt.position = pos;

                // Fase 1 (0..0.18): sedikit membesar seperti diangkat; Fase 2 (0.18..1): menyusut halus ke endScale saat ditaruh.
                float scale;
                if (t < 0.18f)
                {
                    float liftT = t / 0.18f;
                    scale = Mathf.Lerp(1f, 1.14f, 1f - Mathf.Pow(1f - liftT, 2f));
                }
                else
                {
                    float settleT = (t - 0.18f) / 0.82f;
                    scale = Mathf.Lerp(1.14f, endScale, settleT * settleT);
                }
                rt.localScale = new Vector3(scale, scale, 1f);

                // Miring sedikit selama diseret, lalu tegak kembali saat tiba di target.
                float tiltWeight = Mathf.Sin(t * Mathf.PI);
                rt.localRotation = Quaternion.Euler(0f, 0f, dragTilt * tiltWeight);

                if (t > 0.85f)
                {
                    cg.alpha = Mathf.Lerp(1f, 0f, (t - 0.85f) / 0.15f);
                }

                yield return null;
            }

            Destroy(go);
            onArrived?.Invoke();
        }
    }
}
