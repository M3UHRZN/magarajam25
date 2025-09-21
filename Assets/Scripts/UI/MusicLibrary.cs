using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class MusicTrack
{
    public string trackName;
    public AudioClip audioClip;
    public bool loop = true;
    [Range(0f, 1f)]
    public float volume = 1f;
}

public class MusicLibrary : MonoBehaviour
{
    public static MusicLibrary Instance { get; private set; }

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioMixerGroup musicMixerGroup;
    
    [Header("Music Tracks")]
    public MusicTrack[] musicTracks;
    
    [Header("Level Music")]
    public MusicTrack[] levelMusicTracks; // Seviye müzikleri
    public MusicTrack[] loadingMusicTracks; // Yükleme ekranı müzikleri
    
    [Header("Current Track")]
    public int currentTrackIndex = 0;
    public bool isPlaying = false;
    
    [Header("Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    public bool autoPlay = true;
    public bool dontDestroyOnLoad = true; // Sahne değişimlerinde korun
    
    [Header("Level Music Continuity")]
    public bool continueLevelMusicAcrossScenes = true; // Seviye müziklerini sahne geçişlerinde devam ettir
    public bool continueLoadingMusicAcrossScenes = false; // Yükleme müziklerini sahne geçişlerinde devam ettir
    
    // Music continuity tracking
    private bool isPlayingLevelMusic = false;
    private bool isPlayingLoadingMusic = false;
    private string lastLevelMusicName = "";
    private string lastLoadingMusicName = "";
    
    private void Awake()
    {
        // Singleton pattern - sahne değişimlerinde korun
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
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
        audioSource.loop = false; // Manuel kontrol için
        
        if (musicMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = musicMixerGroup;
        }
        
        // AudioSettingsManager'dan master volume değişikliklerini dinle
        if (AudioSettingsManager.Instance != null)
        {
            AudioSettingsManager.Instance.OnMasterVolumeChanged += OnMasterVolumeChanged;
            AudioSettingsManager.Instance.OnMusicVolumeChanged += OnMusicVolumeChanged;
        }
        
        // İlk müziği çal (sadece ilk kez başlatılıyorsa)
        if (autoPlay && musicTracks.Length > 0 && !isPlaying)
        {
            PlayTrack(0);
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
    }
    
    private void OnMasterVolumeChanged(float masterVol)
    {
        UpdateAudioSourceVolume();
    }
    
    private void OnMusicVolumeChanged(float musicVol)
    {
        UpdateAudioSourceVolume();
    }
    
    private void UpdateAudioSourceVolume()
    {
        if (audioSource == null || audioSource.clip == null) return;
        
        float masterVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.masterVolume : 1f;
        float musicVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.musicVolume : masterVolume;
        
        if (currentTrackIndex >= 0 && currentTrackIndex < musicTracks.Length)
        {
            MusicTrack currentTrack = musicTracks[currentTrackIndex];
            audioSource.volume = currentTrack.volume * masterVol * musicVol;
        }
    }
    
    /// <summary>
    /// Belirtilen indeksteki müziği çalar
    /// </summary>
    public void PlayTrack(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= musicTracks.Length)
        {
            Debug.LogWarning($"Geçersiz track indeksi: {trackIndex}");
            return;
        }
        
        MusicTrack track = musicTracks[trackIndex];
        if (track.audioClip == null)
        {
            Debug.LogWarning($"Track '{track.trackName}' için AudioClip bulunamadı!");
            return;
        }
        
        // Mevcut müziği durdur
        StopMusic();
        
        // Yeni müziği ayarla ve çal
        audioSource.clip = track.audioClip;
        audioSource.loop = track.loop;
        UpdateAudioSourceVolume(); // Master + Music volume'ları uygula
        audioSource.Play();
        
        currentTrackIndex = trackIndex;
        isPlaying = true;
        
        Debug.Log($"Müzik çalıyor: {track.trackName}");
    }
    
    /// <summary>
    /// Müziği durdurur
    /// </summary>
    public void StopMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        isPlaying = false;
        isPlayingLevelMusic = false;
        isPlayingLoadingMusic = false;
    }
    
    /// <summary>
    /// Müziği duraklatır/devam ettirir
    /// </summary>
    public void TogglePause()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            isPlaying = false;
        }
        else
        {
            audioSource.UnPause();
            isPlaying = true;
        }
    }
    
    /// <summary>
    /// Sonraki müziğe geçer
    /// </summary>
    public void NextTrack()
    {
        int nextIndex = (currentTrackIndex + 1) % musicTracks.Length;
        PlayTrack(nextIndex);
    }
    
    /// <summary>
    /// Önceki müziğe geçer
    /// </summary>
    public void PreviousTrack()
    {
        int prevIndex = (currentTrackIndex - 1 + musicTracks.Length) % musicTracks.Length;
        PlayTrack(prevIndex);
    }
    
    /// <summary>
    /// Master volume'u ayarlar
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        if (audioSource != null && audioSource.clip != null)
        {
            MusicTrack currentTrack = musicTracks[currentTrackIndex];
            audioSource.volume = currentTrack.volume * masterVolume;
        }
    }
    
    /// <summary>
    /// Müziği tamamen kapatır/açar
    /// </summary>
    public void ToggleMusic()
    {
        if (isPlaying)
        {
            StopMusic();
        }
        else if (musicTracks.Length > 0)
        {
            PlayTrack(currentTrackIndex);
        }
    }
    
    /// <summary>
    /// Belirtilen isimdeki müziği bulur ve çalar
    /// </summary>
    public void PlayTrackByName(string trackName)
    {
        for (int i = 0; i < musicTracks.Length; i++)
        {
            if (musicTracks[i].trackName == trackName)
            {
                PlayTrack(i);
                return;
            }
        }
        Debug.LogWarning($"'{trackName}' isimli müzik bulunamadı!");
    }
    
    /// <summary>
    /// Seviye müziğini çalar (index ile)
    /// </summary>
    public void PlayLevelMusic(int levelIndex)
    {
        if (levelMusicTracks != null && levelIndex >= 0 && levelIndex < levelMusicTracks.Length)
        {
            MusicTrack track = levelMusicTracks[levelIndex];
            if (track.audioClip != null)
            {
                // Eğer aynı seviye müziği çalıyorsa ve continuity aktifse, devam et
                if (continueLevelMusicAcrossScenes && isPlayingLevelMusic && 
                    lastLevelMusicName == track.trackName && audioSource.isPlaying)
                {
                    Debug.Log($"Seviye müziği devam ediyor: {track.trackName}");
                    return;
                }
                
                PlayMusicTrack(track);
                isPlayingLevelMusic = true;
                isPlayingLoadingMusic = false;
                lastLevelMusicName = track.trackName;
                Debug.Log($"Seviye müziği çalıyor: {track.trackName}");
            }
            else
            {
                Debug.LogWarning($"Seviye {levelIndex} için müzik dosyası bulunamadı!");
            }
        }
        else
        {
            Debug.LogWarning($"Geçersiz seviye indeksi: {levelIndex}");
        }
    }
    
    /// <summary>
    /// Yükleme ekranı müziğini çalar (index ile)
    /// </summary>
    public void PlayLoadingMusic(int loadingIndex)
    {
        if (loadingMusicTracks != null && loadingIndex >= 0 && loadingIndex < loadingMusicTracks.Length)
        {
            MusicTrack track = loadingMusicTracks[loadingIndex];
            if (track.audioClip != null)
            {
                // Eğer aynı yükleme müziği çalıyorsa ve continuity aktifse, devam et
                if (continueLoadingMusicAcrossScenes && isPlayingLoadingMusic && 
                    lastLoadingMusicName == track.trackName && audioSource.isPlaying)
                {
                    Debug.Log($"Yükleme müziği devam ediyor: {track.trackName}");
                    return;
                }
                
                PlayMusicTrack(track);
                isPlayingLoadingMusic = true;
                isPlayingLevelMusic = false;
                lastLoadingMusicName = track.trackName;
                Debug.Log($"Yükleme müziği çalıyor: {track.trackName}");
            }
            else
            {
                Debug.LogWarning($"Yükleme {loadingIndex} için müzik dosyası bulunamadı!");
            }
        }
        else
        {
            Debug.LogWarning($"Geçersiz yükleme indeksi: {loadingIndex}");
        }
    }
    
    /// <summary>
    /// Rastgele yükleme müziği çalar
    /// </summary>
    public void PlayRandomLoadingMusic()
    {
        if (loadingMusicTracks != null && loadingMusicTracks.Length > 0)
        {
            int randomIndex = Random.Range(0, loadingMusicTracks.Length);
            PlayLoadingMusic(randomIndex);
        }
        else
        {
            Debug.LogWarning("Yükleme müzikleri bulunamadı!");
        }
    }
    
    /// <summary>
    /// Seviye müziğini isimle çalar
    /// </summary>
    public void PlayLevelMusicByName(string levelName)
    {
        if (levelMusicTracks != null)
        {
            for (int i = 0; i < levelMusicTracks.Length; i++)
            {
                if (levelMusicTracks[i].trackName == levelName)
                {
                    PlayLevelMusic(i);
                    return;
                }
            }
        }
        Debug.LogWarning($"'{levelName}' isimli seviye müziği bulunamadı!");
    }
    
    /// <summary>
    /// Yükleme müziğini isimle çalar
    /// </summary>
    public void PlayLoadingMusicByName(string loadingName)
    {
        if (loadingMusicTracks != null)
        {
            for (int i = 0; i < loadingMusicTracks.Length; i++)
            {
                if (loadingMusicTracks[i].trackName == loadingName)
                {
                    PlayLoadingMusic(i);
                    return;
                }
            }
        }
        Debug.LogWarning($"'{loadingName}' isimli yükleme müziği bulunamadı!");
    }
    
    /// <summary>
    /// Müzik track'ini çalar (genel metod)
    /// </summary>
    private void PlayMusicTrack(MusicTrack track)
    {
        if (track.audioClip == null)
        {
            Debug.LogWarning($"Track '{track.trackName}' için AudioClip bulunamadı!");
            return;
        }
        
        // Mevcut müziği durdur
        StopMusic();
        
        // Yeni müziği ayarla ve çal
        audioSource.clip = track.audioClip;
        audioSource.loop = track.loop;
        
        // Volume hesapla
        float masterVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.masterVolume : 1f;
        float musicVol = AudioSettingsManager.Instance != null ? AudioSettingsManager.Instance.musicVolume : masterVolume;
        audioSource.volume = track.volume * masterVol * musicVol;
        
        audioSource.Play();
        isPlaying = true;
    }
    
    /// <summary>
    /// Şu an çalan müzik türünü döndürür
    /// </summary>
    public string GetCurrentMusicType()
    {
        if (!isPlaying || audioSource.clip == null) return "Müzik Yok";
        
        string clipName = audioSource.clip.name;
        
        // Hangi kategoride olduğunu kontrol et
        if (musicTracks != null)
        {
            foreach (var track in musicTracks)
            {
                if (track.audioClip != null && track.audioClip.name == clipName)
                    return "Ana Müzik";
            }
        }
        
        if (levelMusicTracks != null)
        {
            foreach (var track in levelMusicTracks)
            {
                if (track.audioClip != null && track.audioClip.name == clipName)
                    return "Seviye Müziği";
            }
        }
        
        if (loadingMusicTracks != null)
        {
            foreach (var track in loadingMusicTracks)
            {
                if (track.audioClip != null && track.audioClip.name == clipName)
                    return "Yükleme Müziği";
            }
        }
        
        return "Bilinmeyen";
    }
    
    /// <summary>
    /// Müzik continuity durumunu kontrol eder
    /// </summary>
    public bool IsMusicContinuing()
    {
        return (continueLevelMusicAcrossScenes && isPlayingLevelMusic) || 
               (continueLoadingMusicAcrossScenes && isPlayingLoadingMusic);
    }
    
    /// <summary>
    /// Müzik continuity ayarlarını günceller
    /// </summary>
    public void SetMusicContinuity(bool levelMusic, bool loadingMusic)
    {
        continueLevelMusicAcrossScenes = levelMusic;
        continueLoadingMusicAcrossScenes = loadingMusic;
        Debug.Log($"Müzik continuity ayarlandı - Seviye: {levelMusic}, Yükleme: {loadingMusic}");
    }
    
    /// <summary>
    /// Şu an çalan müzik türünü döndürür (detaylı)
    /// </summary>
    public string GetCurrentMusicTypeDetailed()
    {
        if (!isPlaying || audioSource.clip == null) return "Müzik Yok";
        
        string baseType = GetCurrentMusicType();
        string continuity = IsMusicContinuing() ? " (Devam Ediyor)" : " (Yeni Başladı)";
        
        return baseType + continuity;
    }
}
