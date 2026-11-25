using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Area tempat sampah. Hidangan jadi yang diseret dan dilepas di sini akan dibuang.
    /// </summary>
    public class TrashBin : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Color highlightColor = new Color(1f, 0.92f, 0.55f, 1f);

        private Image image;
        private Color normalColor;

        private void Awake()
        {
            image = GetComponent<Image>();
            if (image != null)
            {
                normalColor = image.color;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (image != null)
            {
                image.color = highlightColor;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (image != null)
            {
                image.color = normalColor;
            }
        }
    }
}
