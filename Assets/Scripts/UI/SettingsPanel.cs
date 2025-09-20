using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPanel : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject background;
    public Button closeButton;
    
    [Header("Music Controls")]
    public Slider musicVolumeSlider;
    public TextMeshProUGUI volumeValueText;
    public Button musicToggleButton;
    public TextMeshProUGUI currentTrackText;
    public TextMeshProUGUI musicStatusText;
    public Sprite playIcon; // Start ikonunu temsil eder
    public Sprite stopIcon; // Stop ikonunu temsil eder
    
    [Header("General Audio")]
    public Slider masterVolumeSlider;
    public TextMeshProUGUI masterValueText;
    public Slider sfxVolumeSlider;
    public TextMeshProUGUI sfxValueText;
    
    [Header("Settings")]
    public bool startHidden = true;
    
    private MusicLibrary musicLibrary;
    private bool isPanelOpen = false;
    
    private void Start()
    {
        // Panel'i başlangıçta gizle
        if (startHidden)
        {
            SetPanelVisibility(false);
        }
        
        // Buton eventlerini bağla
        SetupButtonEvents();
        
        // Slider eventlerini bağla
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.AddListener(OnMasterSliderChanged);
        }
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }
    
    private void OnDestroy()
    {
        // Event listener'ları temizle
        if (closeButton != null)
            closeButton.onClick.RemoveListener(CloseSettings);
            
        if (musicToggleButton != null)
            musicToggleButton.onClick.RemoveListener(ToggleMusic);
            
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(OnMasterSliderChanged);
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxSliderChanged);
    }
    
    private void SetupButtonEvents()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseSettings);
            closeButton.onClick.AddListener(PlayUIButtonSound);
        }
            
        if (musicToggleButton != null)
        {
            musicToggleButton.onClick.AddListener(ToggleMusic);
            musicToggleButton.onClick.AddListener(PlayUIButtonSound);
        }
    }
    
    /// <summary>
    /// MusicLibrary referansını ayarlar
    /// </summary>
    public void SetMusicLibrary(MusicLibrary library)
    {
        musicLibrary = library;
        UpdateMusicUI();
    }
    
    /// <summary>
    /// Ayarlar panelini açar
    /// </summary>
    public void OpenSettings()
    {
        SetPanelVisibility(true);
        UpdateMusicUI();
        UpdateGeneralAudioUI();
    }
    
    /// <summary>
    /// Ayarlar panelini kapatır
    /// </summary>
    public void CloseSettings()
    {
        SetPanelVisibility(false);
    }
    
    /// <summary>
    /// Panel görünürlüğünü ayarlar
    /// </summary>
    private void SetPanelVisibility(bool visible)
    {
        isPanelOpen = visible;
        gameObject.SetActive(visible);
    }
    
    /// <summary>
    /// Müzik UI'ını günceller
    /// </summary>
    private void UpdateMusicUI()
    {
        if (musicLibrary == null) return;
        
        // Music volume (AudioSettingsManager varsa onu baz al)
        float musicVol = musicLibrary.musicVolume;
        if (AudioSettingsManager.Instance != null)
        {
            musicVol = AudioSettingsManager.Instance.musicVolume;
        }
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = musicVol;
        }
        if (volumeValueText != null)
        {
            volumeValueText.text = $"{Mathf.RoundToInt(musicVol * 100)}%";
        }
        
        // Müzik durumu text'ini güncelle
        if (musicStatusText != null)
        {
            musicStatusText.text = musicLibrary.IsPlaying() ? "Çalıyor" : "Durduruldu";
        }
        
        // Mevcut track text'ini güncelle
        if (currentTrackText != null)
        {
            currentTrackText.text = musicLibrary.GetCurrentMusicInfo();
        }
        
        // Toggle button ikonunu güncelle
        if (musicToggleButton != null)
        {
            if (musicToggleButton.image != null)
            {
                if (musicLibrary.IsPlaying() && stopIcon != null)
                {
                    musicToggleButton.image.sprite = stopIcon;
                }
                else if (!musicLibrary.IsPlaying() && playIcon != null)
                {
                    musicToggleButton.image.sprite = playIcon;
                }
            }
        }
    }
    
    /// <summary>
    /// Volume slider değiştiğinde çağrılır
    /// </summary>
    private void OnVolumeSliderChanged(float value)
    {
        Debug.Log($"🔊 SettingsPanel: Müzik ses seviyesi değişti: {value:F2}");
        
        // Music slider: AudioSettingsManager'a uygula (MusicLibrary otomatik güncellenecek)
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.SetMusic(value);
            Debug.Log($"🔊 SettingsPanel: AudioSettingsManager'a uygulandı: {value:F2}");
        }
        
        // Volume text'i güncelle
        if (volumeValueText != null)
        {
            volumeValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
        
        // UI'yi güncelle
        UpdateMusicUI();
    }
    
    private void OnMasterSliderChanged(float value)
    {
        if (AudioSettingsManager.Instance != null)
            AudioSettingsManager.Instance.SetMaster(value);
        if (masterValueText != null)
            masterValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }
    
    private void OnSfxSliderChanged(float value)
    {
        if (AudioSettingsManager.Instance != null)
            AudioSettingsManager.Instance.SetSfx(value);
        if (sfxValueText != null)
            sfxValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    private void UpdateGeneralAudioUI()
    {
        if (AudioSettingsManager.Instance == null) return;
        float master = AudioSettingsManager.Instance.masterVolume;
        float sfx = AudioSettingsManager.Instance.sfxVolume;
        if (masterVolumeSlider != null) masterVolumeSlider.value = master;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfx;
        if (masterValueText != null) masterValueText.text = $"{Mathf.RoundToInt(master * 100)}%";
        if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(sfx * 100)}%";
    }
    
    /// <summary>
    /// Müziği aç/kapat
    /// </summary>
    private void ToggleMusic()
    {
        if (musicLibrary != null)
        {
            musicLibrary.ToggleMusic();
            UpdateMusicUI();
        }
    }
    
    /// <summary>
    /// Panel açık mı kontrol eder
    /// </summary>
    public bool IsPanelOpen()
    {
        return isPanelOpen;
    }
    
    /// <summary>
    /// UI buton sesi çalar
    /// </summary>
    private void PlayUIButtonSound()
    {
        if (SfxManager.Instance != null)
        {
            SfxManager.Instance.PlayUISfx(0); // ButtonPress sesi (index 0)
        }
    }
    
    /// <summary>
    /// ESC tuşu ile paneli kapatma
    /// </summary>
    private void Update()
    {
        if (isPanelOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseSettings();
        }
    }
}
