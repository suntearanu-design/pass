using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.UI
{
    [RequireComponent(typeof(Button))]
    public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private float hoverScale = 1.03f;
        [SerializeField] private float animationDuration = 0.12f;

        private RectTransform rectTransform;
        private Coroutine scaleRoutine;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            AnimateTo(hoverScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            AnimateTo(1f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            AnimateTo(0.985f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            AnimateTo(hoverScale);
        }

        public void OnSelect(BaseEventData eventData)
        {
            AnimateTo(hoverScale);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            AnimateTo(1f);
        }

        private void AnimateTo(float target)
        {
            if (rectTransform == null)
            {
                rectTransform = (RectTransform)transform;
            }

            if (gameObject.activeInHierarchy)
            {
                if (scaleRoutine != null)
                {
                    StopCoroutine(scaleRoutine);
                }
                scaleRoutine = StartCoroutine(ScaleRoutine(target));
            }
            else
            {
                rectTransform.localScale = Vector3.one * target;
            }
        }

        private IEnumerator ScaleRoutine(float target)
        {
            Vector3 startScale = rectTransform.localScale;
            Vector3 targetScale = Vector3.one * target;
            float elapsed = 0f;

            while (elapsed < animationDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(animationDuration, 0.001f));
                rectTransform.localScale = Vector3.Lerp(startScale, targetScale, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            rectTransform.localScale = targetScale;
        }
    }
}