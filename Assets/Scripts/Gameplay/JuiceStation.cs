using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
                }
            }

            UpdateGlassesVisual();
        }

        public void OnGuavaClicked()
        {
            if (isBlending) return;
            if (filledGlasses >= (juiceGlasses != null ? juiceGlasses.Length : 3)) return;

            StartCoroutine(BlendRoutine());
        }

        private IEnumerator BlendRoutine()
        {
            isBlending = true;
            if (blenderAnimator != null)
            {
                blenderAnimator.Play();
            }

            yield return new WaitForSeconds(blendDuration);

            if (blenderAnimator != null)
            {
                blenderAnimator.Stop();
            }

            isBlending = false;
            filledGlasses++;
            UpdateGlassesVisual();
        }

        public void OnJuiceGlassClicked(int index)
        {
            if (filledGlasses <= 0) return;

            bool served = RestaurantGameManager.Instance.TryServeDish(MenuId.JusJambu);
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
    }
}
