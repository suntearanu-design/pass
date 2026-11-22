using UnityEngine;
using UnityEngine.UI;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Animasi blender 3 frame: diam -> bergerak kiri -> bergerak kanan.
    /// Dipakai saat jambu sedang diblender, lalu kembali ke frame diam.
    /// </summary>
    public class BlenderAnimator : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private Image blenderImage;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite leftSprite;
        [SerializeField] private Sprite rightSprite;

        [Header("Timing")]
        [SerializeField] private float frameDuration = 0.12f;

        private bool playing;
        private float timer;
        private int frame;

        private void Awake()
        {
            if (blenderImage == null)
            {
                blenderImage = GetComponent<Image>();
            }
        }

        private void OnDisable()
        {
            Stop();
        }

        public void Play()
        {
            playing = true;
            timer = 0f;
            frame = 0;
            ApplyFrame();
        }

        public void Stop()
        {
            playing = false;
            timer = 0f;
            frame = 0;
            if (blenderImage != null && idleSprite != null)
            {
                blenderImage.sprite = idleSprite;
            }
        }

        private void Update()
        {
            if (!playing)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer < frameDuration)
            {
                return;
            }

            timer -= frameDuration;
            frame = (frame + 1) % 3;
            ApplyFrame();
        }

        private void ApplyFrame()
        {
            if (blenderImage == null)
            {
                return;
            }

            switch (frame)
            {
                case 1:
                    if (leftSprite != null) blenderImage.sprite = leftSprite;
                    break;
                case 2:
                    if (rightSprite != null) blenderImage.sprite = rightSprite;
                    break;
                default:
                    if (idleSprite != null) blenderImage.sprite = idleSprite;
                    break;
            }
        }
    }
}
