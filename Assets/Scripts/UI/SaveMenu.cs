using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MasakMasak.UI
{
    public class SaveMenu : MonoBehaviour
    {
        public MainMenuUI MainMenu { get; set; }

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button[] slotButtons;
        [SerializeField] private Button backButton;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(Close);
            }

            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    int index = i;
                    slotButtons[i].onClick.AddListener(() => OnSlotClick(index));
                }
            }
        }

        public void Open()
        {
            SetVisible(true);

            if (EventSystem.current != null)
            {
                GameObject target = backButton != null ? backButton.gameObject : null;
                if (slotButtons != null && slotButtons.Length > 0 && slotButtons[0] != null)
                {
                    target = slotButtons[0].gameObject;
                }
                if (target != null)
                {
                    EventSystem.current.SetSelectedGameObject(target);
                }
            }
        }

        public void Close()
        {
            SetVisible(false);
            if (MainMenu != null)
            {
                MainMenu.ReturnFromSubMenu();
            }
        }

        private void OnSlotClick(int index)
        {
            Debug.Log("[Save] Slot " + (index + 1) + " selected - save system is not implemented yet.");
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup == null)
            {
                return;
            }

            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;
        }
    }
}