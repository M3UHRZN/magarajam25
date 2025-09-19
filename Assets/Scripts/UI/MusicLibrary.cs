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
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioMixerGroup musicMixerGroup;
    
    [Header("Music Tracks")]
    public MusicTrack[] musicTracks;
    
    [Header("Current Track")]
    public int currentTrackIndex = 0;
    public bool isPlaying = false;
    
    [Header("Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    public bool autoPlay = true;
    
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
        
        // İlk müziği çal
        if (autoPlay && musicTracks.Length > 0)
        {
            PlayTrack(0);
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
        audioSource.volume = track.volume * masterVolume;
        audioSource.loop = track.loop;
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
}
