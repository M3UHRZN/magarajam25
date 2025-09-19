using System;
using UnityEngine;

public class AudioSettingsManager : MonoBehaviour
{
    public static AudioSettingsManager Instance { get; private set; }

    private const string KeyMaster = "audio_master";
    private const string KeyMusic = "audio_music";
    private const string KeySfx = "audio_sfx";
    private const string KeyPlayerSfx = "audio_player_sfx";
    private const string KeyEnvironmentSfx = "audio_environment_sfx";
    private const string KeyUISfx = "audio_ui_sfx";

    [Range(0f,1f)] public float masterVolume = 1f;
    [Range(0f,1f)] public float musicVolume = 1f;
    [Range(0f,1f)] public float sfxVolume = 1f;
    
    [Header("SFX Categories")]
    [Range(0f,1f)] public float playerSfxVolume = 1f;
    [Range(0f,1f)] public float environmentSfxVolume = 1f;
    [Range(0f,1f)] public float uiSfxVolume = 1f;

    public event Action<float> OnMasterVolumeChanged;
    public event Action<float> OnMusicVolumeChanged;
    public event Action<float> OnSfxVolumeChanged;
    public event Action<float> OnPlayerSfxVolumeChanged;
    public event Action<float> OnEnvironmentSfxVolumeChanged;
    public event Action<float> OnUISfxVolumeChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        masterVolume = PlayerPrefs.GetFloat(KeyMaster, 1f);
        musicVolume  = PlayerPrefs.GetFloat(KeyMusic, 1f);
        sfxVolume    = PlayerPrefs.GetFloat(KeySfx, 1f);
        playerSfxVolume = PlayerPrefs.GetFloat(KeyPlayerSfx, 1f);
        environmentSfxVolume = PlayerPrefs.GetFloat(KeyEnvironmentSfx, 1f);
        uiSfxVolume = PlayerPrefs.GetFloat(KeyUISfx, 1f);
    }

    public void SetMaster(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyMaster, masterVolume);
        PlayerPrefs.Save();
        OnMasterVolumeChanged?.Invoke(masterVolume);
    }

    public void SetMusic(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyMusic, musicVolume);
        PlayerPrefs.Save();
        OnMusicVolumeChanged?.Invoke(musicVolume);
    }

    public void SetSfx(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeySfx, sfxVolume);
        PlayerPrefs.Save();
        OnSfxVolumeChanged?.Invoke(sfxVolume);
    }

    public void SetPlayerSfx(float value)
    {
        playerSfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyPlayerSfx, playerSfxVolume);
        PlayerPrefs.Save();
        OnPlayerSfxVolumeChanged?.Invoke(playerSfxVolume);
    }

    public void SetEnvironmentSfx(float value)
    {
        environmentSfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyEnvironmentSfx, environmentSfxVolume);
        PlayerPrefs.Save();
        OnEnvironmentSfxVolumeChanged?.Invoke(environmentSfxVolume);
    }

    public void SetUISfx(float value)
    {
        uiSfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KeyUISfx, uiSfxVolume);
        PlayerPrefs.Save();
        OnUISfxVolumeChanged?.Invoke(uiSfxVolume);
    }
}


