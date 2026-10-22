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

        private SpriteRenderer renderer;

        private void Awake()
        {
            EnsureRenderer();
            ApplySettings();
        }

        private void EnsureRenderer()
        {
            renderer = GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        private void ApplySettings()
        {
            renderer.drawMode = SpriteDrawMode.Simple;
            renderer.size = size;
            renderer.sortingOrder = sortingOrder;

            if (backgroundSprite != null)
            {
                renderer.sprite = backgroundSprite;
            }
            else
            {
                var loaded = Resources.Load<Sprite>("Backgrounds/background");
                if (loaded != null)
                {
                    renderer.sprite = loaded;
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
