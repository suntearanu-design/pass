using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    public class StoveStation : MonoBehaviour
    {
        [System.Serializable]
        public class BurnerSlot
        {
            public Button burnerButton;
            public Image cookingProgressFill;
            public Image foodImage;
            public Sprite cookedChickenSprite;
            public Sprite cookedVeggieSprite;

            [HideInInspector] public bool isCooking = false;
            [HideInInspector] public bool isCooked = false;
            [HideInInspector] public MenuId cookedDish = MenuId.Ayam;
        }

        [Header("Inputs")]
        [SerializeField] private Button rawChickenButton;
        [SerializeField] private Button rawSpinachButton;

        [Header("Burners (2 Slots)")]
        [SerializeField] private BurnerSlot[] burners;
        [SerializeField] private float cookDuration = 3.0f;

        private void Start()
        {
            if (rawChickenButton != null)
            {
                rawChickenButton.onClick.AddListener(OnRawChickenClicked);
            }

            if (rawSpinachButton != null)
            {
                rawSpinachButton.onClick.AddListener(OnRawSpinachClicked);
            }

            if (burners != null)
            {
                for (int i = 0; i < burners.Length; i++)
                {
                    int index = i;
                    if (burners[i].burnerButton != null)
                    {
                        burners[i].burnerButton.onClick.AddListener(() => OnBurnerClicked(index));
                    }
                    ResetBurner(burners[i]);
                }
            }
        }

        public void OnRawChickenClicked()
        {
            BurnerSlot emptySlot = GetEmptyBurner();
            if (emptySlot == null) return;

            StartCoroutine(CookRoutine(emptySlot, MenuId.Ayam, emptySlot.cookedChickenSprite));
        }

        public void OnRawSpinachClicked()
        {
            BurnerSlot emptySlot = GetEmptyBurner();
            if (emptySlot == null) return;

            StartCoroutine(CookRoutine(emptySlot, MenuId.Sayur, emptySlot.cookedVeggieSprite));
        }

        private BurnerSlot GetEmptyBurner()
        {
            if (burners == null) return null;
            foreach (var burner in burners)
            {
                if (!burner.isCooking && !burner.isCooked)
                {
                    return burner;
                }
            }
            return null;
        }

        private IEnumerator CookRoutine(BurnerSlot burner, MenuId dish, Sprite cookedSprite)
        {
            burner.isCooking = true;
            burner.isCooked = false;
            burner.cookedDish = dish;

            if (burner.cookingProgressFill != null)
            {
                burner.cookingProgressFill.gameObject.SetActive(true);
                burner.cookingProgressFill.fillAmount = 0f;
            }

            if (burner.foodImage != null)
            {
                burner.foodImage.gameObject.SetActive(true);
                burner.foodImage.color = new Color(0.8f, 0.8f, 0.8f, 0.6f); // Semi-transparent while cooking
                burner.foodImage.sprite = cookedSprite;
            }

            float elapsed = 0f;
            while (elapsed < cookDuration)
            {
                elapsed += Time.deltaTime;
                if (burner.cookingProgressFill != null)
                {
                    burner.cookingProgressFill.fillAmount = Mathf.Clamp01(elapsed / cookDuration);
                }
                yield return null;
            }

            burner.isCooking = false;
            burner.isCooked = true;

            if (burner.cookingProgressFill != null)
            {
                burner.cookingProgressFill.gameObject.SetActive(false);
            }

            if (burner.foodImage != null)
            {
                burner.foodImage.color = Color.white;
            }
        }

        public void OnBurnerClicked(int index)
        {
            if (burners == null || index < 0 || index >= burners.Length) return;

            BurnerSlot burner = burners[index];
            if (!burner.isCooked) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(burner.cookedDish);
            if (served)
            {
                ResetBurner(burner);
            }
        }

        private void ResetBurner(BurnerSlot burner)
        {
            burner.isCooking = false;
            burner.isCooked = false;
            if (burner.cookingProgressFill != null) burner.cookingProgressFill.gameObject.SetActive(false);
            if (burner.foodImage != null) burner.foodImage.gameObject.SetActive(false);
        }

        public bool HasCookedChicken()
        {
            if (burners == null) return false;
            foreach (var b in burners)
            {
                if (b.isCooked && b.cookedDish == MenuId.Ayam) return true;
            }
            return false;
        }

        public void ConsumeCookedChicken()
        {
            if (burners == null) return;
            foreach (var b in burners)
            {
                if (b.isCooked && b.cookedDish == MenuId.Ayam)
                {
                    ResetBurner(b);
                    return;
                }
            }
        }
    }
}
