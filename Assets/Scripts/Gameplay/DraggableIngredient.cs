using UnityEngine;
using UnityEngine.EventSystems;

namespace MasakMasak.Gameplay
{
    /// <summary>Bahan yang bisa diseret ke area blender.</summary>
    public class DraggableIngredient : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform dropZone;
        [SerializeField] private CookingGameManager cookingManager;
        [SerializeField] private JuiceStation juiceStation;

        private RectTransform rect;
        private CanvasGroup group;
        private Vector3 originalLocalPosition;
        private Transform originalParent;
        private int originalSiblingIndex;
        private bool originStored;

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
            originalSiblingIndex = rect.GetSiblingIndex();
            originStored = true;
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

            if (droppedOnZone)
            {
                // Level lama (CookingGameManager) memakai jalur ini.
                if (cookingManager != null)
                {
                    cookingManager.OnGuavaDropped(this);
                    return;
                }

                // Scene restoran (level 1-5) memakai JuiceStation.
                if (juiceStation != null && juiceStation.OnGuavaDropped(this))
                {
                    return;
                }
            }

            ResetToOrigin();
        }

        /// <summary>Kembalikan bahan ke posisi & parent awal.</summary>
        public void ResetToOrigin()
        {
            if (!originStored)
            {
                return;
            }

            if (originalParent != null && rect.parent != originalParent)
            {
                rect.SetParent(originalParent, false);
            }

            rect.localPosition = originalLocalPosition;
            rect.SetSiblingIndex(originalSiblingIndex);
        }
    }
}
