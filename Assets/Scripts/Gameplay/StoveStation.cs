using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MasakMasak.Core;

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

        public Sprite RawChickenSprite => GetSprite(rawChickenButton);
        public Sprite RawSpinachSprite => GetSprite(rawSpinachButton);
        public Sprite CookedChickenSprite => (burners != null && burners.Length > 0) ? burners[0].cookedChickenSprite : null;
        public Sprite CookedVeggieSprite => (burners != null && burners.Length > 0) ? burners[0].cookedVeggieSprite : null;

        private static Sprite GetSprite(Component c)
        {
            if (c == null) return null;
            Image[] images = c.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null && images[i].sprite != null)
                {
                    return images[i].sprite;
                }
            }
            return null;
        }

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
                    SetupDiscard(burners[i]);
                    ResetBurner(burners[i]);
                }
            }
        }

        public void OnRawChickenClicked()
        {
            StartCookFromButton(rawChickenButton, MenuId.Ayam);
        }

        public void OnRawSpinachClicked()
        {
            StartCookFromButton(rawSpinachButton, MenuId.Sayur);
        }

        private void StartCookFromButton(Button sourceButton, MenuId dish)
        {
            BurnerSlot emptySlot = GetEmptyBurner();
            if (emptySlot == null) return;

            Sprite cookedSprite = dish == MenuId.Ayam
                ? emptySlot.cookedChickenSprite
                : emptySlot.cookedVeggieSprite;

            Transform target = emptySlot.foodImage != null
                ? emptySlot.foodImage.transform
                : (emptySlot.burnerButton != null ? emptySlot.burnerButton.transform : null);

            if (sourceButton != null && target != null)
            {
                Sprite rawSprite = GetSprite(sourceButton);
#if UNITY_EDITOR
                if (rawSprite == null)
                {
                    string fallbackPath = dish == MenuId.Ayam
                        ? "Assets/Sprites/FoodAndDrink/ayam_mentah.png"
                        : "Assets/Sprites/FoodAndDrink/sayur_bayam.png";
                    rawSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(fallbackPath);
                }
#endif
                emptySlot.isCooking = true;
                FoodFlyAnimator.Fly(
                    sourceButton,
                    target,
                    rawSprite,
                    onArrived: () => StartCoroutine(CookRoutine(emptySlot, dish, cookedSprite)));
            }
            else
            {
                StartCoroutine(CookRoutine(emptySlot, dish, cookedSprite));
            }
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
            SetBurnerDraggable(burner, false);
            UpdateCookingAudio();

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
            UpdateCookingAudio();

            if (burner.cookingProgressFill != null)
            {
                burner.cookingProgressFill.gameObject.SetActive(false);
            }

            if (burner.foodImage != null)
            {
                burner.foodImage.color = Color.white;
            }

            SetBurnerDraggable(burner, true);
        }

        public void OnBurnerClicked(int index)
        {
            if (burners == null || index < 0 || index >= burners.Length) return;

            BurnerSlot burner = burners[index];
            if (!burner.isCooked) return;

            Component source = burner.foodImage != null ? (Component)burner.foodImage : burner.burnerButton;
            bool served = RestaurantGameManager.Instance.TryServeDish(burner.cookedDish, source);
            if (served)
            {
                ResetBurner(burner);
            }
        }

        private void ResetBurner(BurnerSlot burner)
        {
            burner.isCooking = false;
            burner.isCooked = false;
            SetBurnerDraggable(burner, false);
            if (burner.cookingProgressFill != null) burner.cookingProgressFill.gameObject.SetActive(false);
            if (burner.foodImage != null) burner.foodImage.gameObject.SetActive(false);
            UpdateCookingAudio();
        }

        private void UpdateCookingAudio()
        {
            bool anyFrying = false;
            bool anyBoiling = false;

            if (burners != null)
            {
                foreach (var b in burners)
                {
                    if (b != null && b.isCooking)
                    {
                        if (b.cookedDish == MenuId.Sayur)
                            anyBoiling = true;
                        else
                            anyFrying = true;
                    }
                }
            }

            AudioManager audio = AudioManager.EnsureInstance();
            if (anyFrying) audio.StartCooking();
            else audio.StopCooking();

            if (anyBoiling) audio.StartBoiling();
            else audio.StopBoiling();
        }

        /// <summary>Masakan yang sudah matang bisa diseret dari tungku ke tempat sampah.</summary>
        private void SetupDiscard(BurnerSlot burner)
        {
            if (burner == null || burner.foodImage == null) return;

            DraggableDish drag = burner.foodImage.GetComponent<DraggableDish>();
            if (drag == null)
            {
                drag = burner.foodImage.gameObject.AddComponent<DraggableDish>();
            }

            BurnerSlot slot = burner;
            drag.CanDrag = false;
            drag.OnDiscard = () => ResetBurner(slot);
        }

        private static void SetBurnerDraggable(BurnerSlot burner, bool canDrag)
        {
            if (burner == null || burner.foodImage == null) return;

            DraggableDish drag = burner.foodImage.GetComponent<DraggableDish>();
            if (drag != null)
            {
                drag.CanDrag = canDrag;

                if (canDrag)
                {
                    drag.Configure(burner.cookedDish,
                        onDiscard: () => ResetBurner(burner),
                        onDeliver: dishId => ResetBurner(burner));
                }
            }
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
