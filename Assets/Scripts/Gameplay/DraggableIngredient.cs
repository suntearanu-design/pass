using UnityEngine;
using UnityEngine.EventSystems;

namespace MasakMasak.Gameplay
{
    /// <summary>Bahan yang bisa diseret ke area blender.</summary>
    public class DraggableIngredient : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform dropZone;
        [SerializeField] private CookingGameManager cookingManager;

        private RectTransform rect;
        private CanvasGroup group;
        private Vector3 originalLocalPosition;
        private Transform originalParent;

        private void Awake()
        {
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = gameObject.AddComponent<CanvasGroup>();
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            originalLocalPosition = rect.localPosition;
            originalParent = rect.parent;
            rect.SetAsLastSibling();
            group.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (rect.parent == null)
            {
                return;
            }

            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)rect.parent,
                eventData.position,
                eventData.pressEventCamera,
                out local);

            rect.anchoredPosition = local;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            group.blocksRaycasts = true;

            bool droppedOnZone = dropZone != null &&
                RectTransformUtility.RectangleContainsScreenPoint(
                    dropZone,
                    eventData.position,
                    eventData.pressEventCamera);

            if (droppedOnZone && cookingManager != null)
            {
                cookingManager.OnGuavaDropped(this);
                return;
            }

            rect.SetParent(originalParent, false);
            rect.localPosition = originalLocalPosition;
        }
    }
}
