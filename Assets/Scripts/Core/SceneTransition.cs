using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MasakMasak.Core
{
    /// <summary>
    /// Mengelola animasi transisi (fade) saat berpindah antar scene.
    /// Otomatis dibuat sebelum scene pertama dimuat dan bertahan lintas scene.
    /// </summary>
    public class SceneTransition : MonoBehaviour
    {
        public static SceneTransition Instance { get; private set; }

        private const float DefaultFadeOutDuration = 0.25f;
        private const float DefaultFadeInDuration = 0.28f;
        private static readonly Color OverlayColor = new Color(0.07f, 0.05f, 0.06f, 1f);

        private CanvasGroup canvasGroup;
        private Image overlayImage;
        private bool isTransitioning;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static SceneTransition EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject go = new GameObject("SceneTransition");
            Instance = go.AddComponent<SceneTransition>();
            DontDestroyOnLoad(go);
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupOverlay();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void SetupOverlay()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            GameObject panel = new GameObject("TransitionOverlay", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);

            RectTransform rt = (RectTransform)panel.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            overlayImage = panel.GetComponent<Image>();
            overlayImage.color = OverlayColor;
            overlayImage.raycastTarget = true;
        }

        public static void LoadScene(string sceneName)
        {
            SceneTransition transition = EnsureInstance();
            transition.StartTransition(sceneName);
        }

        private void StartTransition(string sceneName)
        {
            if (isTransitioning || string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            StartCoroutine(TransitionRoutine(sceneName));
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            isTransitioning = true;
            canvasGroup.blocksRaycasts = true;

            yield return FadeRoutine(0f, 1f, DefaultFadeOutDuration);

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName);
            if (loadOp != null)
            {
                while (!loadOp.isDone)
                {
                    yield return null;
                }
            }

            yield return FadeRoutine(1f, 0f, DefaultFadeInDuration);

            canvasGroup.blocksRaycasts = false;
            isTransitioning = false;
        }

        private IEnumerator FadeRoutine(float fromAlpha, float toAlpha, float duration)
        {
            float elapsed = 0f;
            float safeDuration = Mathf.Max(duration, 0.001f);
            canvasGroup.alpha = fromAlpha;

            while (elapsed < safeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / safeDuration);
                canvasGroup.alpha = Mathf.SmoothStep(fromAlpha, toAlpha, t);
                yield return null;
            }

            canvasGroup.alpha = toAlpha;
        }
    }
}
