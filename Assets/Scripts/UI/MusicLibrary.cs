using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Basit müzik yöneticisi - tek müzik dosyası oyun boyunca çalar
/// </summary>
public class MusicLibrary : MonoBehaviour
{
    public static MusicLibrary Instance { get; private set; }

    [Header("Audio Settings")]
    [Tooltip("Oyun boyunca çalacak müzik dosyası")]
    public AudioClip gameMusic;
    
    [Tooltip("AudioSource component")]
    public AudioSource audioSource;
    
    [Tooltip("Müzik mixer grubu (opsiyonel)")]
    public AudioMixerGroup musicMixerGroup;
    
    [Header("Settings")]
    [Range(0f, 1f)]
    [Tooltip("Müzik ses seviyesi")]
    public float musicVolume = 1f;
    
    [Tooltip("Oyun başladığında otomatik çal")]
    public bool autoPlay = true;
    
    [Tooltip("Sahne değişimlerinde müzik devam etsin")]
    public bool dontDestroyOnLoad = true;
    
    [Tooltip("Müzik döngüde çalsın")]
    public bool loop = false;
    
    // State
    private bool isPlaying = false;
    
    private void Awake()
    {
        // Singleton pattern - sahne değişimlerinde korun
        if (Instance != null && Instance != this)
        {
            // Eğer müzik çalıyorsa, yeni instance'ı yok et
            if (Instance.IsPlaying())
            {
                Debug.Log("🔧 MusicLibrary: Müzik zaten çalıyor, yeni instance yok ediliyor");
                Destroy(gameObject);
                return;
            }
            else
            {
                // Eski instance'ı yok et, yeni instance'ı kullan
                Destroy(Instance.gameObject);
            }
        }
        Instance = this;
        
        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
            Debug.Log("🔧 MusicLibrary: Sahne değişimlerinde korunacak");
        }
    }

    private void Start()
    {
        SetupAudioSource();
        
        // AudioSettingsManager'dan volume değişikliklerini dinle
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.OnMasterVolumeChanged += OnMasterVolumeChanged;
            AudioSettingsManager.Instance.OnMusicVolumeChanged += OnMusicVolumeChanged;
            Debug.Log("🔧 MusicLibrary: AudioSettingsManager event'leri bağlandı");
        }
        else
        {
            Debug.LogWarning("🔧 MusicLibrary: AudioSettingsManager bulunamadı!");
        }
        
        // Müziği çal
        if (autoPlay && gameMusic != null)
        {
            PlayMusic();
        }
    }
    
    private void Update()
    {
        // Müzik bittiğinde tekrar başlat
        if (isPlaying && audioSource != null && !audioSource.isPlaying && !loop)
        {
            Debug.Log("🔄 MusicLibrary: Müzik bitti, tekrar başlatılıyor");
            PlayMusic();
        }
        
        // Sahne değişimlerinde müziğin devam ettiğinden emin ol
        if (isPlaying && audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
        {
            Debug.Log("🔧 MusicLibrary: Müzik durmuş, yeniden başlatılıyor");
            audioSource.Play();
        }
    }
    
    private void OnDestroy()
    {
        // Event listener'ları temizle
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.OnMasterVolumeChanged -= OnMasterVolumeChanged;
            AudioSettingsManager.Instance.OnMusicVolumeChanged -= OnMusicVolumeChanged;
        }
        
        Debug.Log("🔧 MusicLibrary: Destroy edildi");
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        // Uygulama duraklatıldığında müziği duraklat
        if (pauseStatus)
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Pause();
                Debug.Log("⏸️ MusicLibrary: Uygulama duraklatıldı, müzik duraklatıldı");
            }
        }
        else
        {
            // Uygulama devam ettirildiğinde müziği devam ettir
            if (audioSource != null && isPlaying)
            {
                audioSource.UnPause();
                Debug.Log("▶️ MusicLibrary: Uygulama devam ettirildi, müzik devam ettirildi");
            }
        }
    }
    
    private void SetupAudioSource()
    {
        // AudioSource'u ayarla
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        
        // AudioSource ayarları
        audioSource.playOnAwake = false;
        audioSource.loop = loop;
        audioSource.clip = gameMusic;
        
        if (musicMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = musicMixerGroup;
        }
        
        UpdateAudioSourceVolume();
    }
    
    private void OnMasterVolumeChanged(float masterVol)
    {
        Debug.Log($"🔊 MusicLibrary: Master volume değişti: {masterVol:F2}");
        UpdateAudioSourceVolume();
    }
    
    private void OnMusicVolumeChanged(float musicVol)
    {
        Debug.Log($"🔊 MusicLibrary: Music volume değişti: {musicVol:F2}");
        UpdateAudioSourceVolume();
    }
    
    private void UpdateAudioSourceVolume()
    {
        if (audioSource == null) return;
        
        float masterVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.masterVolume : 1f;
        float musicVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.musicVolume : musicVolume;
        
        audioSource.volume = musicVol * masterVol;
        
        Debug.Log($"🔊 MusicLibrary: Volume güncellendi - Master: {masterVol:F2}, Music: {musicVol:F2}, Final: {audioSource.volume:F2}");
    }
    
    #region Public Interface
    
    /// <summary>
    /// Oyun müziğini çalar (baştan)
    /// </summary>
    public void PlayMusic()
    {
        if (gameMusic == null)
        {
            Debug.LogWarning("🔧 MusicLibrary: Oyun müziği atanmamış!");
            return;
        }
        
        if (audioSource == null)
        {
            SetupAudioSource();
        }
        
        // Müziği her seferinde baştan başlat
        audioSource.clip = gameMusic;
        audioSource.loop = loop; // false = döngüde çalma
        UpdateAudioSourceVolume();
        audioSource.Play();
        
        isPlaying = true;
        Debug.Log($"🎵 MusicLibrary: Oyun müziği baştan başlatıldı - {gameMusic.name}");
    }
    
    /// <summary>
    /// Müziği durdurur
    /// </summary>
    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        isPlaying = false;
        Debug.Log("🔇 MusicLibrary: Müzik durduruldu");
    }
    
    /// <summary>
    /// Müziği duraklatır/devam ettirir
    /// </summary>
    public void TogglePause()
    {
        if (audioSource == null) return;
        
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            isPlaying = false;
            Debug.Log("⏸️ MusicLibrary: Müzik duraklatıldı");
        }
        else
        {
            audioSource.UnPause();
            isPlaying = true;
            Debug.Log("▶️ MusicLibrary: Müzik devam ettirildi");
        }
    }
    
    /// <summary>
    /// Müziği aç/kapat
    /// </summary>
    public void ToggleMusic()
    {
        if (isPlaying)
        {
            StopMusic();
        }
        else if (gameMusic != null)
        {
            PlayMusic();
        }
    }
    
    /// <summary>
    /// Müzik ses seviyesini ayarla
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateAudioSourceVolume();
        Debug.Log($"🔊 MusicLibrary: Müzik ses seviyesi {musicVolume:F2} olarak ayarlandı");
    }
    
    /// <summary>
    /// Müzik çalıyor mu?
    /// </summary>
    public bool IsPlaying()
    {
        return isPlaying && audioSource != null && audioSource.isPlaying;
    }
    
    /// <summary>
    /// Mevcut müzik bilgisini al
    /// </summary>
    public string GetCurrentMusicInfo()
    {
        if (!IsPlaying() || gameMusic == null)
            return "Müzik çalmıyor";
        
        return $"Çalıyor: {gameMusic.name} (Loop: {loop}, Volume: {musicVolume:F2})";
    }
    
    #endregion
    
    #region Backward Compatibility (PlayPanelController için)
    
    /// <summary>
    /// Geriye uyumluluk için - seviye müziği çağrıldığında ana müziği çalar
    /// </summary>
    public void PlayLevelMusic(int levelIndex)
    {
        Debug.Log($"🔧 MusicLibrary: PlayLevelMusic({levelIndex}) çağrıldı - ana müzik çalınıyor");
        PlayMusic();
    }
    
    #endregion
}
