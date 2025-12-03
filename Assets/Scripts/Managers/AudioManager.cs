using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý toàn bộ audio: BGM, SFX, volume controls
/// </summary>
public partial class AudioManager : MonoBehaviour
{
    #region Singleton
    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Audio Sources
    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private int sfxPoolSize = 10;
    
    private AudioSource[] sfxPool;
    private int currentSFXIndex = 0;
    #endregion

    #region Audio Clips
    [Header("Background Music")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip victoryStinger;
    [SerializeField] private AudioClip gameOverStinger;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip ballSpawnSFX;
    [SerializeField] private AudioClip ballDropSFX;
    [SerializeField] private AudioClip ballLandSFX;
    [SerializeField] private AudioClip[] mergeSFX; // Different for different values
    [SerializeField] private AudioClip comboSFX;
    [SerializeField] private AudioClip achievementSFX;
    [SerializeField] private AudioClip buttonClickSFX;
    [SerializeField] private AudioClip warningLoopSFX;
    #endregion

    #region Volume Settings
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 0.7f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    public float MasterVolume => masterVolume;
    public float BGMVolume => bgmVolume;
    public float SFXVolume => sfxVolume;
    #endregion

    #region Initialization
    private void Initialize()
    {
        // Create BGM source if not assigned
        if (bgmSource == null)
        {
            GameObject bgmObj = new GameObject("BGM_Source");
            bgmObj.transform.SetParent(transform);
            bgmSource = bgmObj.AddComponent<AudioSource>();
        }
        
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        
        // Create SFX pool
        sfxPool = new AudioSource[sfxPoolSize];
        
        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject sfxObj = new GameObject($"SFX_Pool_{i}");
            sfxObj.transform.SetParent(transform);
            sfxPool[i] = sfxObj.AddComponent<AudioSource>();
            sfxPool[i].playOnAwake = false;
        }
        
        // Load volume settings
        LoadVolumeSettings();
        
        Debug.Log("AudioManager initialized");
    }
    #endregion

    #region BGM Control
    public void PlayBGM(AudioClip clip, bool loop = true, float fadeTime = 1f)
    {
        if (clip == null) return;
        
        if (bgmSource.isPlaying)
        {
            StartCoroutine(CrossfadeBGM(clip, loop, fadeTime));
        }
        else
        {
            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.volume = bgmVolume * masterVolume;
            bgmSource.Play();
        }
    }

    private IEnumerator CrossfadeBGM(AudioClip newClip, bool loop, float fadeTime)
    {
        // Fade out
        float startVolume = bgmSource.volume;
        float elapsed = 0f;
        
        while (elapsed < fadeTime / 2f)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (fadeTime / 2f));
            yield return null;
        }
        
        // Switch clip
        bgmSource.Stop();
        bgmSource.clip = newClip;
        bgmSource.loop = loop;
        bgmSource.Play();
        
        // Fade in
        elapsed = 0f;
        float targetVolume = bgmVolume * masterVolume;
        
        while (elapsed < fadeTime / 2f)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / (fadeTime / 2f));
            yield return null;
        }
        
        bgmSource.volume = targetVolume;
    }

    public void StopBGM(float fadeTime = 1f)
    {
        if (fadeTime > 0f)
        {
            StartCoroutine(FadeOutBGM(fadeTime));
        }
        else
        {
            bgmSource.Stop();
        }
    }

    private IEnumerator FadeOutBGM(float fadeTime)
    {
        float startVolume = bgmSource.volume;
        float elapsed = 0f;
        
        while (elapsed < fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeTime);
            yield return null;
        }
        
        bgmSource.Stop();
    }

    public void PauseBGM()
    {
        bgmSource.Pause();
    }

    public void ResumeBGM()
    {
        bgmSource.UnPause();
    }
    #endregion

    #region SFX Control
    /// <summary>
    /// Play sound effect
    /// </summary>
    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        
        AudioSource source = GetNextSFXSource();
        source.clip = clip;
        source.volume = volume * sfxVolume * masterVolume;
        source.pitch = pitch;
        source.Play();
    }

    /// <summary>
    /// Play SFX by name (convenience method)
    /// </summary>
    public void PlaySFX(string clipName, float volume = 1f, float pitch = 1f)
    {
        AudioClip clip = GetClipByName(clipName);
        if (clip != null)
        {
            PlaySFX(clip, volume, pitch);
        }
    }

    /// <summary>
    /// Play merge sound với pitch based on value
    /// </summary>
    public void PlayMergeSound(int ballValue)
    {
        if (mergeSFX == null || mergeSFX.Length == 0) return;
        
        // Select merge sound based on value
        int index = GetMergeSoundIndex(ballValue);
        index = Mathf.Clamp(index, 0, mergeSFX.Length - 1);
        
        AudioClip clip = mergeSFX[index];
        
        // Pitch increases with value
        float pitch = 1f + (Mathf.Log(ballValue, 2) - 1) * 0.1f;
        pitch = Mathf.Clamp(pitch, 0.8f, 2f);
        
        PlaySFX(clip, 1f, pitch);
    }

    private int GetMergeSoundIndex(int value)
    {
        if (value <= 8) return 0;       // Small
        if (value <= 32) return 1;      // Medium
        if (value <= 128) return 2;     // Large
        if (value <= 512) return 3;     // Epic
        return 4;                        // Legendary
    }

    public void PlayImpactSound(float intensity)
    {
        if (ballLandSFX != null)
        {
            float volume = Mathf.Clamp01(intensity);
            float pitch = Random.Range(0.9f, 1.1f);
            PlaySFX(ballLandSFX, volume, pitch);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSFX, 0.5f);
    }

    private AudioSource GetNextSFXSource()
    {
        AudioSource source = sfxPool[currentSFXIndex];
        currentSFXIndex = (currentSFXIndex + 1) % sfxPoolSize;
        return source;
    }

    private AudioClip GetClipByName(string name)
    {
        switch (name)
        {
            case "BallSpawn": return ballSpawnSFX;
            case "BallDrop": return ballDropSFX;
            case "BallLand": return ballLandSFX;
            case "Combo": return comboSFX;
            case "Achievement": return achievementSFX;
            case "ButtonClick": return buttonClickSFX;
            default:
                Debug.LogWarning($"Audio clip '{name}' not found");
                return null;
        }
    }
    #endregion

    #region Volume Control
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
        SaveVolumeSettings();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        UpdateBGMVolume();
        SaveVolumeSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveVolumeSettings();
    }

    private void UpdateAllVolumes()
    {
        UpdateBGMVolume();
        // SFX volume applied when playing
    }

    private void UpdateBGMVolume()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume * masterVolume;
        }
    }
    #endregion

    #region Save/Load Settings
    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("BGMVolume", bgmVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
    }

    private void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        
        UpdateAllVolumes();
    }
    #endregion

    #region Game Events
    public void OnGameStart()
    {
        PlayBGM(gameplayMusic, true, 1f);
    }

    public void OnGamePause()
    {
        // Duck BGM volume
        StartCoroutine(DuckBGM(0.3f, 0.5f));
    }

    public void OnGameResume()
    {
        // Restore BGM volume
        StartCoroutine(DuckBGM(1f, 0.5f));
    }

    public void OnGameOver()
    {
        StopBGM(1f);
        
        if (gameOverStinger != null)
        {
            PlaySFX(gameOverStinger);
        }
    }

    public void OnVictory()
    {
        if (victoryStinger != null)
        {
            // Duck gameplay music
            StartCoroutine(DuckBGM(0.2f, 0.5f));
            
            // Play victory stinger
            PlaySFX(victoryStinger, 1f);
        }
    }

    private IEnumerator DuckBGM(float targetMultiplier, float duration)
    {
        float startVolume = bgmSource.volume;
        float targetVolume = bgmVolume * masterVolume * targetMultiplier;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }
        
        bgmSource.volume = targetVolume;
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Play Test SFX")]
    private void DebugPlayTestSFX()
    {
        PlayMergeSound(64);
    }

    [ContextMenu("Play BGM")]
    private void DebugPlayBGM()
    {
        if (gameplayMusic != null)
            PlayBGM(gameplayMusic);
    }

    [ContextMenu("Stop BGM")]
    private void DebugStopBGM()
    {
        StopBGM();
    }
    #endif
    #endregion
}
