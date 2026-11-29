using UnityEngine;

namespace MasakMasak.Gameplay
{
    public class Background : MonoBehaviour
    {
        [Header("Sprite")]
        [SerializeField] private Sprite backgroundSprite;

        [Header("Settings")]
        [SerializeField] private Vector2 size = new Vector2(16f, 9f);
        [SerializeField] private int sortingOrder = -100;

        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            EnsureRenderer();
            ApplySettings();
        }

        private void EnsureRenderer()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        private void ApplySettings()
        {
            spriteRenderer.drawMode = SpriteDrawMode.Simple;
            spriteRenderer.size = size;
            spriteRenderer.sortingOrder = sortingOrder;

            if (backgroundSprite != null)
            {
                spriteRenderer.sprite = backgroundSprite;
            }
            else
            {
                var loaded = Resources.Load<Sprite>("Backgrounds/background");
                if (loaded != null)
                {
                    spriteRenderer.sprite = loaded;
                }
            }

            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        public void SetSprite(Sprite sprite)
        {
            backgroundSprite = sprite;
            EnsureRenderer();
            ApplySettings();
        }

        public void SetSize(Vector2 size)
        {
            this.size = size;
            EnsureRenderer();
            ApplySettings();
        }
    }
}
