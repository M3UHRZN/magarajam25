using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SfxVolumeApplier : MonoBehaviour
{
    public enum SfxCategory
    {
        Player,
        Environment,
        UI
    }

    [Header("SFX Category")]
    public SfxCategory sfxCategory = SfxCategory.Player;

    private AudioSource _audio;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
        Apply();
    }

    private void OnEnable()
    {
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.OnMasterVolumeChanged += OnVolumeChanged;
            AudioSettingsManager.Instance.OnSfxVolumeChanged += OnVolumeChanged;
            AudioSettingsManager.Instance.OnPlayerSfxVolumeChanged += OnVolumeChanged;
            AudioSettingsManager.Instance.OnEnvironmentSfxVolumeChanged += OnVolumeChanged;
            AudioSettingsManager.Instance.OnUISfxVolumeChanged += OnVolumeChanged;
        }
    }

    private void OnDisable()
    {
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.OnMasterVolumeChanged -= OnVolumeChanged;
            AudioSettingsManager.Instance.OnSfxVolumeChanged -= OnVolumeChanged;
            AudioSettingsManager.Instance.OnPlayerSfxVolumeChanged -= OnVolumeChanged;
            AudioSettingsManager.Instance.OnEnvironmentSfxVolumeChanged -= OnVolumeChanged;
            AudioSettingsManager.Instance.OnUISfxVolumeChanged -= OnVolumeChanged;
        }
    }

    private void OnVolumeChanged(float _)
    {
        Apply();
    }

    private void Apply()
    {
        if (AudioSettingsManager.Instance == null) return;
        
        float master = AudioSettingsManager.Instance.masterVolume;
        float sfx = AudioSettingsManager.Instance.sfxVolume;
        float categoryVolume = 1f;

        switch (sfxCategory)
        {
            case SfxCategory.Player:
                categoryVolume = AudioSettingsManager.Instance.playerSfxVolume;
                break;
            case SfxCategory.Environment:
                categoryVolume = AudioSettingsManager.Instance.environmentSfxVolume;
                break;
            case SfxCategory.UI:
                categoryVolume = AudioSettingsManager.Instance.uiSfxVolume;
                break;
        }

        _audio.volume = master * sfx * categoryVolume;
    }
}


