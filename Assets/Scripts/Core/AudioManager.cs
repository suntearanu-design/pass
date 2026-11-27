using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MasakMasak.Core
{
    /// <summary>
    /// Mengelola BGM, ambient backsound, SFX, dan master volume lintas scene.
    /// Otomatis dibuat sebelum scene pertama dimuat dan memuat klip dari Resources/Audio.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const string MasterVolumePrefKey = "MasterVolume";
        private const float DefaultMasterVolume = 0.8f;

        public static AudioManager Instance { get; private set; }

        private AudioSource bgmSource;
        private AudioSource ambientSource;
        private AudioSource sfxSource;
        private readonly Dictionary<string, AudioSource> loopSources = new Dictionary<string, AudioSource>();

        // BGM Clips
        private AudioClip bgmAwalan;
        private AudioClip bgmMainGame;

        // Ambient & SFX Clips
        private AudioClip backsoundClip;
        private AudioClip blenderClip;
        private AudioClip coinClip;
        private AudioClip custCeweClip;
        private AudioClip custCowoClip;
        private AudioClip masakClip;
        private AudioClip mendidihClip;
        private AudioClip timerClip;

        public float MasterVolume { get; private set; } = DefaultMasterVolume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static AudioManager EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject go = new GameObject("AudioManager");
            Instance = go.AddComponent<AudioManager>();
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

            SetupSources();
            LoadClips();

            MasterVolume = PlayerPrefs.GetFloat(MasterVolumePrefKey, DefaultMasterVolume);
            AudioListener.volume = MasterVolume;

            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplySceneAudio(SceneManager.GetActiveScene().name);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                Instance = null;
            }
        }

        private void SetupSources()
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = 0.55f;

            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
            ambientSource.volume = 0.25f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = 1.0f;
        }

        private void LoadClips()
        {
            bgmAwalan = Resources.Load<AudioClip>("Audio/BGM/BGM_Awalan");
            bgmMainGame = Resources.Load<AudioClip>("Audio/BGM/BGM_MainGame");

            backsoundClip = Resources.Load<AudioClip>("Audio/SFX/backsound");
            blenderClip = Resources.Load<AudioClip>("Audio/SFX/blender");
            coinClip = Resources.Load<AudioClip>("Audio/SFX/coin");
            custCeweClip = Resources.Load<AudioClip>("Audio/SFX/cust_cewe");
            custCowoClip = Resources.Load<AudioClip>("Audio/SFX/cust_cowo");
            masakClip = Resources.Load<AudioClip>("Audio/SFX/masak");
            mendidihClip = Resources.Load<AudioClip>("Audio/SFX/mendidih");
            timerClip = Resources.Load<AudioClip>("Audio/SFX/timer");
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StopAllLoopingSFX();
            ApplySceneAudio(scene.name);
        }

        private void ApplySceneAudio(string sceneName)
        {
            if (sceneName == GameScenes.GameplayScene)
            {
                PlayBGM(bgmMainGame, 0.5f);
                PlayAmbient(backsoundClip, 0.22f);
            }
            else if (sceneName == GameScenes.MainMenuScene || sceneName == GameScenes.LevelSelectScene)
            {
                PlayBGM(bgmAwalan, 0.55f);
                StopAmbient();
            }
        }

        public void SetMasterVolume(float volume)
        {
            MasterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = MasterVolume;
            PlayerPrefs.SetFloat(MasterVolumePrefKey, MasterVolume);
            PlayerPrefs.Save();
        }

        public void PlayBGM(AudioClip clip, float volume = 0.55f)
        {
            if (clip == null || bgmSource == null) return;

            bgmSource.volume = volume;
            if (bgmSource.clip == clip && bgmSource.isPlaying)
            {
                return;
            }

            bgmSource.clip = clip;
            bgmSource.Play();
        }

        public void PlayAmbient(AudioClip clip, float volume = 0.25f)
        {
            if (clip == null || ambientSource == null) return;

            ambientSource.volume = volume;
            if (ambientSource.clip == clip && ambientSource.isPlaying)
            {
                return;
            }

            ambientSource.clip = clip;
            ambientSource.Play();
        }

        public void StopAmbient()
        {
            if (ambientSource != null && ambientSource.isPlaying)
            {
                ambientSource.Stop();
            }
        }

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayLoopingSFX(string key, AudioClip clip, float volume = 0.85f)
        {
            if (string.IsNullOrEmpty(key) || clip == null) return;

            if (!loopSources.TryGetValue(key, out AudioSource source) || source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.loop = true;
                source.playOnAwake = false;
                loopSources[key] = source;
            }

            source.volume = volume;
            if (source.clip == clip && source.isPlaying)
            {
                return;
            }

            source.clip = clip;
            source.Play();
        }

        public void StopLoopingSFX(string key)
        {
            if (string.IsNullOrEmpty(key)) return;

            if (loopSources.TryGetValue(key, out AudioSource source) && source != null && source.isPlaying)
            {
                source.Stop();
            }
        }

        public void StopAllLoopingSFX()
        {
            foreach (var kvp in loopSources)
            {
                if (kvp.Value != null && kvp.Value.isPlaying)
                {
                    kvp.Value.Stop();
                }
            }
        }

        // --- Convenience helpers for gameplay events ---

        public void PlayCoin() => PlaySFX(coinClip, 0.9f);

        public void PlayCustomerVoice(bool? isFemale = null)
        {
            bool female = isFemale ?? (Random.value < 0.5f);
            AudioClip clip = female ? custCeweClip : custCowoClip;
            if (clip == null) clip = female ? custCowoClip : custCeweClip;
            PlaySFX(clip, 0.9f);
        }

        public void StartBlender() => PlayLoopingSFX("blender", blenderClip, 0.85f);
        public void StopBlender() => StopLoopingSFX("blender");

        public void StartCooking() => PlayLoopingSFX("stove_masak", masakClip, 0.8f);
        public void StopCooking() => StopLoopingSFX("stove_masak");

        public void StartBoiling() => PlayLoopingSFX("stove_mendidih", mendidihClip, 0.8f);
        public void StopBoiling() => StopLoopingSFX("stove_mendidih");

        public void StartTimerWarning() => PlayLoopingSFX("timer", timerClip, 0.75f);
        public void StopTimerWarning() => StopLoopingSFX("timer");
    }
}
