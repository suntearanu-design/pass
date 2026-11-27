using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    public class JuiceStation : MonoBehaviour
    {
        [Header("Guava Input")]
        [SerializeField] private Button guavaButton;

        [Header("Blender")]
        [SerializeField] private BlenderAnimator blenderAnimator;
        [SerializeField] private float blendDuration = 1.4f;

        [Header("Juice Glasses (Up to 3)")]
        [SerializeField] private Button[] juiceGlasses;

        private int filledGlasses = 0;
        private bool isBlending = false;

        public Sprite GuavaSprite => GetSprite(guavaButton);
        public Sprite BlenderSprite => blenderAnimator != null ? GetSprite(blenderAnimator) : null;
        public Sprite JuiceSprite => (juiceGlasses != null && juiceGlasses.Length > 0) ? GetSprite(juiceGlasses[0]) : null;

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

        private int MaxGlasses
        {
            get { return juiceGlasses != null ? juiceGlasses.Length : 3; }
        }

        private void Start()
        {
            if (guavaButton != null)
            {
                guavaButton.onClick.AddListener(OnGuavaClicked);
            }

            if (juiceGlasses != null)
            {
                for (int i = 0; i < juiceGlasses.Length; i++)
                {
                    int index = i;
                    juiceGlasses[i].onClick.AddListener(() => OnJuiceGlassClicked(index));
                    SetupDiscard(juiceGlasses[i], DiscardJuice);
                    ConfigureJuiceGlass(juiceGlasses[i]);
                }
            }

            UpdateGlassesVisual();
        }

        /// <summary>Tap jambu (jalur lama) tetap bisa dipakai sebagai cadangan.</summary>
        public void OnGuavaClicked()
        {
            if (isBlending) return;
            if (filledGlasses >= MaxGlasses) return;

            if (guavaButton != null && blenderAnimator != null)
            {
                isBlending = true;
                FoodFlyAnimator.Fly(
                    guavaButton,
                    blenderAnimator.transform,
                    onArrived: () => StartCoroutine(BlendRoutine(null)));
            }
            else
            {
                StartCoroutine(BlendRoutine(null));
            }
        }

        /// <summary>
        /// Dipanggil saat jambu diseret dan dilepas di atas blender.
        /// Return true kalau jambu diterima (mulai diblender).
        /// </summary>
        public bool OnGuavaDropped(DraggableIngredient ingredient)
        {
            if (isBlending) return false;
            if (filledGlasses >= MaxGlasses) return false;

            StartCoroutine(BlendRoutine(ingredient));
            return true;
        }

        private IEnumerator BlendRoutine(DraggableIngredient ingredient)
        {
            isBlending = true;

            // Jambu yang diseret "masuk" ke blender.
            if (ingredient != null)
            {
                ingredient.gameObject.SetActive(false);
            }

            if (blenderAnimator != null)
            {
                blenderAnimator.Play();
            }

            AudioManager.EnsureInstance().StartBlender();

            yield return new WaitForSeconds(blendDuration);

            AudioManager.EnsureInstance().StopBlender();

            if (blenderAnimator != null)
            {
                blenderAnimator.Stop();
            }

            isBlending = false;
            filledGlasses++;
            UpdateGlassesVisual();

            // Jambu kembali ke rak supaya pemain bisa membuat jus berikutnya.
            if (ingredient != null)
            {
                ingredient.ResetToOrigin();
                ingredient.gameObject.SetActive(true);
            }
        }

        public void OnJuiceGlassClicked(int index)
        {
            if (filledGlasses <= 0) return;

            Button sourceButton = (juiceGlasses != null && index >= 0 && index < juiceGlasses.Length)
                ? juiceGlasses[index]
                : null;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.JusJambu, sourceButton);
            if (served)
            {
                filledGlasses--;
                UpdateGlassesVisual();
            }
        }

        private void UpdateGlassesVisual()
        {
            if (juiceGlasses == null) return;

            for (int i = 0; i < juiceGlasses.Length; i++)
            {
                if (juiceGlasses[i] != null)
                {
                    juiceGlasses[i].gameObject.SetActive(i < filledGlasses);
                }
            }
        }

        private void ConfigureJuiceGlass(Button glass)
        {
            if (glass == null) return;

            var drag = glass.GetComponent<DraggableDish>();
            if (drag != null)
            {
                drag.Configure(MenuId.JusJambu,
                    onDeliver: dishId =>
                    {
                        filledGlasses = Mathf.Max(0, filledGlasses - 1);
                        UpdateGlassesVisual();
                    });
            }
        }

        /// <summary>Gelas jus yang sudah jadi bisa diseret ke tempat sampah.</summary>
        private void DiscardJuice()
        {
            filledGlasses = Mathf.Max(0, filledGlasses - 1);
            UpdateGlassesVisual();
        }

        private static void SetupDiscard(Button button, System.Action onDiscard)
        {
            if (button == null) return;

            DraggableDish drag = button.GetComponent<DraggableDish>();
            if (drag == null)
            {
                drag = button.gameObject.AddComponent<DraggableDish>();
            }

            drag.OnDiscard = onDiscard;
        }
    }
}
