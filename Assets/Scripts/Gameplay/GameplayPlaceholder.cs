using UnityEngine;
using MasakMasak.Core;

namespace MasakMasak.Gameplay
{
    public class GameplayPlaceholder : MonoBehaviour
    {
        [Header("Background")]
        [SerializeField] private bool autoCreateBackground = true;
        [SerializeField] private Sprite backgroundSprite;
        [SerializeField] private Vector2 backgroundSize = new Vector2(16f, 9f);

        private void Awake()
        {
            if (autoCreateBackground)
            {
                EnsureBackground();
            }
        }

        private void EnsureBackground()
        {
            var existing = FindObjectOfType<Background>();
            if (existing != null)
            {
                if (backgroundSprite != null)
                {
                    existing.SetSprite(backgroundSprite);
                }
                existing.SetSize(backgroundSize);
                return;
            }

            var go = new GameObject("Background");
            var bg = go.AddComponent<Background>();
            bg.SetSprite(backgroundSprite);
            bg.SetSize(backgroundSize);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                GameScenes.LoadMainMenu();
            }
        }
    }
}
