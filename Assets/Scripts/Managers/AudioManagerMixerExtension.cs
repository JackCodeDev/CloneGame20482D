using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Extension partial class cho AudioManager để support AudioMixer
/// Add AudioMixer functionality without modifying original AudioManager
/// </summary>
public partial class AudioManager
{
    #region Audio Mixer Fields
    [Header("Audio Mixer (Optional)")]
    [Tooltip("Main AudioMixer asset - leave empty if not using mixer")]
    [SerializeField] private AudioMixer audioMixer;
    
    [Tooltip("BGM mixer group")]
    [SerializeField] private AudioMixerGroup bgmMixerGroup;
    
    [Tooltip("SFX mixer group")]
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    
    [Tooltip("Use AudioMixer for volume control instead of AudioSource.volume")]
    [SerializeField] private bool useAudioMixer = false;
    
    // Exposed parameter names (must match AudioMixer exposed parameters)
    private const string MASTER_VOLUME_PARAM = "MasterVolume";
    private const string BGM_VOLUME_PARAM = "BGMVolume";
    private const string SFX_VOLUME_PARAM = "SFXVolume";
    
    public bool UsingAudioMixer => useAudioMixer && audioMixer != null;
    #endregion

    #region Audio Mixer Initialization
    /// <summary>
    /// Call this in AudioManager.Start() or Awake()
    /// </summary>
    private void InitializeAudioMixer()
    {
        if (!useAudioMixer || audioMixer == null)
        {
            Debug.Log("AudioMixer not enabled or not assigned");
            return;
        }
        
        // Assign mixer groups to audio sources
        AssignMixerGroups();
        
        // Apply saved volumes to mixer
        ApplyVolumesToMixer();
        
        Debug.Log("AudioMixer initialized and assigned to AudioSources");
    }

    private void AssignMixerGroups()
    {
        // Assign BGM source to BGM group
        if (bgmSource != null && bgmMixerGroup != null)
        {
            bgmSource.outputAudioMixerGroup = bgmMixerGroup;
            Debug.Log("BGM AudioSource assigned to mixer group");
        }
        
        // Assign SFX pool to SFX group
        if (sfxPool != null && sfxMixerGroup != null)
        {
            foreach (var sfxSource in sfxPool)
            {
                if (sfxSource != null)
                {
                    sfxSource.outputAudioMixerGroup = sfxMixerGroup;
                }
            }
            Debug.Log($"SFX AudioSources ({sfxPool.Length}) assigned to mixer group");
        }
    }

    private void ApplyVolumesToMixer()
    {
        if (audioMixer == null) return;
        
        // Apply current volumes to mixer
        SetMixerVolume(MASTER_VOLUME_PARAM, masterVolume);
        SetMixerVolume(BGM_VOLUME_PARAM, bgmVolume);
        SetMixerVolume(SFX_VOLUME_PARAM, sfxVolume);
    }
    #endregion

    #region Audio Mixer Volume Control
    /// <summary>
    /// Set volume via AudioMixer (if using mixer)
    /// Otherwise fallback to AudioSource.volume
    /// </summary>
    private void SetMixerVolume(string paramName, float linearVolume)
    {
        if (!UsingAudioMixer) return;
        
        float dB = LinearVolumeToDecibels(linearVolume);
        audioMixer.SetFloat(paramName, dB);
    }

    /// <summary>
    /// Get volume from AudioMixer
    /// </summary>
    private float GetMixerVolume(string paramName)
    {
        if (!UsingAudioMixer) return 0f;
        
        float dB;
        if (audioMixer.GetFloat(paramName, out dB))
        {
            return DecibelsToLinearVolume(dB);
        }
        
        return 0f;
    }

    /// <summary>
    /// Convert linear volume (0-1) to decibels (-80 to 0)
    /// </summary>
    private float LinearVolumeToDecibels(float linearVolume)
    {
        // Clamp to avoid log of zero
        linearVolume = Mathf.Clamp(linearVolume, 0.0001f, 1f);
        
        // Convert to dB: dB = 20 * log10(linear)
        float dB = 20f * Mathf.Log10(linearVolume);
        
        // Clamp to typical range
        return Mathf.Clamp(dB, -80f, 0f);
    }

    /// <summary>
    /// Convert decibels (-80 to 0) to linear volume (0-1)
    /// </summary>
    private float DecibelsToLinearVolume(float dB)
    {
        // Convert to linear: linear = 10^(dB/20)
        return Mathf.Pow(10f, dB / 20f);
    }
    #endregion

    #region Enhanced Volume Methods (Mixer-aware)
    /// <summary>
    /// Enhanced SetMasterVolume with AudioMixer support
    /// Call this instead of the original method if using mixer
    /// </summary>
    public void SetMasterVolumeWithMixer(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        
        if (UsingAudioMixer)
        {
            SetMixerVolume(MASTER_VOLUME_PARAM, masterVolume);
        }
        else
        {
            // Fallback to original method
            UpdateAllVolumes();
        }
        
        SaveVolumeSettings();
    }

    /// <summary>
    /// Enhanced SetBGMVolume with AudioMixer support
    /// </summary>
    public void SetBGMVolumeWithMixer(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        
        if (UsingAudioMixer)
        {
            SetMixerVolume(BGM_VOLUME_PARAM, bgmVolume);
        }
        else
        {
            // Fallback to original method
            UpdateBGMVolume();
        }
        
        SaveVolumeSettings();
    }

    /// <summary>
    /// Enhanced SetSFXVolume with AudioMixer support
    /// </summary>
    public void SetSFXVolumeWithMixer(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        
        if (UsingAudioMixer)
        {
            SetMixerVolume(SFX_VOLUME_PARAM, sfxVolume);
        }
        // SFX volume is applied per-sound in original implementation
        
        SaveVolumeSettings();
    }
    #endregion

    #region Debug Helpers
    #if UNITY_EDITOR
    [ContextMenu("Test Mixer Volume - Master 50%")]
    private void DebugTestMixerMaster()
    {
        if (UsingAudioMixer)
        {
            SetMixerVolume(MASTER_VOLUME_PARAM, 0.5f);
            Debug.Log("Set Master volume to 50% via mixer");
        }
        else
        {
            Debug.LogWarning("AudioMixer not enabled");
        }
    }

    [ContextMenu("Test Mixer Volume - BGM 25%")]
    private void DebugTestMixerBGM()
    {
        if (UsingAudioMixer)
        {
            SetMixerVolume(BGM_VOLUME_PARAM, 0.25f);
            Debug.Log("Set BGM volume to 25% via mixer");
        }
        else
        {
            Debug.LogWarning("AudioMixer not enabled");
        }
    }

    [ContextMenu("Print Mixer Volumes")]
    private void DebugPrintMixerVolumes()
    {
        if (!UsingAudioMixer)
        {
            Debug.LogWarning("AudioMixer not enabled");
            return;
        }
        
        float masterVol = GetMixerVolume(MASTER_VOLUME_PARAM);
        float bgmVol = GetMixerVolume(BGM_VOLUME_PARAM);
        float sfxVol = GetMixerVolume(SFX_VOLUME_PARAM);
        
        Debug.Log($"Mixer Volumes - Master: {masterVol:F2}, BGM: {bgmVol:F2}, SFX: {sfxVol:F2}");
    }
    #endif
    #endregion
}
