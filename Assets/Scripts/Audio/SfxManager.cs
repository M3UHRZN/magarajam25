using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SfxClip
{
    public string name;
    public AudioClip clip;
}

[System.Serializable]
public class AudioSourceRule
{
    public AudioSource audioSource;
    public bool allowOverlap = true; // Sesler karışabilir mi?
    public float minPlayInterval = 0.1f; // Minimum çalma aralığı
}

public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance { get; private set; }

    [Header("SFX Databases")]
    public SfxClip[] playerSfxClips;
    public SfxClip[] environmentSfxClips;
    public SfxClip[] uiSfxClips;

    [Header("AudioSource Rules")]
    public AudioSourceRule[] playerAudioSourceRules; // Player için çoklu AudioSource + kurallar
    public AudioSource environmentAudioSource; // Environment için tek AudioSource
    public AudioSource uiAudioSource; // UI için tek AudioSource

    private Dictionary<string, AudioClip> playerSfxDatabase;
    private Dictionary<string, AudioClip> environmentSfxDatabase;
    private Dictionary<string, AudioClip> uiSfxDatabase;
    private Dictionary<AudioSource, float> lastPlayTimes = new Dictionary<AudioSource, float>();
    private int currentPlayerSourceIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        BuildSfxDatabases();
    }

    private void BuildSfxDatabases()
    {
        // Player SFX Database
        playerSfxDatabase = new Dictionary<string, AudioClip>();
        foreach (var sfxClip in playerSfxClips)
        {
            if (sfxClip.clip != null && !string.IsNullOrEmpty(sfxClip.name))
            {
                playerSfxDatabase[sfxClip.name] = sfxClip.clip;
            }
        }

        // Environment SFX Database
        environmentSfxDatabase = new Dictionary<string, AudioClip>();
        foreach (var sfxClip in environmentSfxClips)
        {
            if (sfxClip.clip != null && !string.IsNullOrEmpty(sfxClip.name))
            {
                environmentSfxDatabase[sfxClip.name] = sfxClip.clip;
            }
        }

        // UI SFX Database
        uiSfxDatabase = new Dictionary<string, AudioClip>();
        foreach (var sfxClip in uiSfxClips)
        {
            if (sfxClip.clip != null && !string.IsNullOrEmpty(sfxClip.name))
            {
                uiSfxDatabase[sfxClip.name] = sfxClip.clip;
            }
        }
    }

    // Player SFX çal
    public void PlayPlayerSfx(string sfxName)
    {
        if (playerSfxDatabase.ContainsKey(sfxName))
        {
            AudioClip clip = playerSfxDatabase[sfxName];
            PlayPlayerSfx(clip);
        }
        else
        {
            Debug.LogWarning($"Player SFX '{sfxName}' bulunamadı!");
        }
    }

    public void PlayPlayerSfx(int index)
    {
        if (index >= 0 && index < playerSfxClips.Length)
        {
            SfxClip sfxClip = playerSfxClips[index];
            if (sfxClip.clip != null)
            {
                PlayPlayerSfx(sfxClip.clip);
            }
        }
    }

    // Environment SFX çal
    public void PlayEnvironmentSfx(string sfxName)
    {
        if (environmentSfxDatabase.ContainsKey(sfxName))
        {
            AudioClip clip = environmentSfxDatabase[sfxName];
            PlaySfxWithRule(environmentAudioSource, clip, true, 0.1f);
        }
        else
        {
            Debug.LogWarning($"Environment SFX '{sfxName}' bulunamadı!");
        }
    }

    public void PlayEnvironmentSfx(int index)
    {
        if (index >= 0 && index < environmentSfxClips.Length)
        {
            SfxClip sfxClip = environmentSfxClips[index];
            if (sfxClip.clip != null)
            {
                PlaySfxWithRule(environmentAudioSource, sfxClip.clip, true, 0.1f);
            }
        }
    }

    // UI SFX çal
    public void PlayUISfx(string sfxName)
    {
        if (uiSfxDatabase.ContainsKey(sfxName))
        {
            AudioClip clip = uiSfxDatabase[sfxName];
            PlaySfxWithRule(uiAudioSource, clip, false, 0.1f);
        }
        else
        {
            Debug.LogWarning($"UI SFX '{sfxName}' bulunamadı!");
        }
    }

    public void PlayUISfx(int index)
    {
        if (index >= 0 && index < uiSfxClips.Length)
        {
            SfxClip sfxClip = uiSfxClips[index];
            if (sfxClip.clip != null)
            {
                PlaySfxWithRule(uiAudioSource, sfxClip.clip, false, 0.1f);
            }
        }
    }

    // Player SFX için akıllı çalma
    private void PlayPlayerSfx(AudioClip clip)
    {
        if (playerAudioSourceRules == null || playerAudioSourceRules.Length == 0)
        {
            Debug.LogWarning("Player AudioSource Rules boş!");
            return;
        }

        // Boş AudioSource bul
        AudioSourceRule availableRule = GetAvailablePlayerSource();
        if (availableRule != null)
        {
            PlaySfxWithRule(availableRule.audioSource, clip, availableRule.allowOverlap, availableRule.minPlayInterval);
        }
        else
        {
            // Hepsi doluysa sırayla kullan
            AudioSourceRule rule = playerAudioSourceRules[currentPlayerSourceIndex];
            PlaySfxWithRule(rule.audioSource, clip, rule.allowOverlap, rule.minPlayInterval);
            currentPlayerSourceIndex = (currentPlayerSourceIndex + 1) % playerAudioSourceRules.Length;
        }
    }

    // Boş Player AudioSource bul
    private AudioSourceRule GetAvailablePlayerSource()
    {
        foreach (var rule in playerAudioSourceRules)
        {
            if (rule.audioSource != null && !rule.audioSource.isPlaying)
            {
                return rule;
            }
        }
        return null;
    }

    // Kurallara göre ses çal
    private void PlaySfxWithRule(AudioSource source, AudioClip clip, bool allowOverlap, float minInterval)
    {
        if (source == null || clip == null) return;

        if (allowOverlap)
        {
            // Karışabilir - direkt çal
            source.clip = clip;
            source.Play();
        }
        else
        {
            // Karışmasın - aralık kontrolü yap
            if (lastPlayTimes.ContainsKey(source))
            {
                if (Time.time - lastPlayTimes[source] < minInterval)
                {
                    return; // Çok yakın, atla
                }
            }

            // Mevcut sesi durdur ve yenisini çal
            if (source.isPlaying)
            {
                source.Stop();
            }

            source.clip = clip;
            source.Play();
            lastPlayTimes[source] = Time.time;
        }
    }

    // Loop SFX metodları
    public void PlayPlayerSfxLoop(string sfxName)
    {
        if (playerSfxDatabase.ContainsKey(sfxName))
        {
            AudioClip clip = playerSfxDatabase[sfxName];
            PlayLoopSfx(environmentAudioSource, clip); // Loop için environment source kullan
        }
    }

    public void PlayEnvironmentSfxLoop(string sfxName)
    {
        if (environmentSfxDatabase.ContainsKey(sfxName))
        {
            AudioClip clip = environmentSfxDatabase[sfxName];
            PlayLoopSfx(environmentAudioSource, clip);
        }
    }

    public void StopSfxLoop(string sfxName)
    {
        // Tüm AudioSource'larda ara ve durdur
        foreach (var rule in playerAudioSourceRules)
        {
            if (rule.audioSource != null && rule.audioSource.clip != null)
            {
                if (GetSfxNameByClip(rule.audioSource.clip) == sfxName)
                {
                    rule.audioSource.Stop();
                }
            }
        }

        if (environmentAudioSource != null && environmentAudioSource.clip != null)
        {
            if (GetSfxNameByClip(environmentAudioSource.clip) == sfxName)
            {
                environmentAudioSource.Stop();
            }
        }
    }

    private void PlayLoopSfx(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.clip = clip;
            source.loop = true;
            source.Play();
        }
    }

    // Mesafe bazlı ses kontrolü
    public void SetSfxVolumeByDistance(string sfxName, float distance, float maxDistance = 10f)
    {
        float volume = Mathf.Clamp01(1f - (distance / maxDistance));

        // Tüm AudioSource'larda ara
        foreach (var rule in playerAudioSourceRules)
        {
            if (rule.audioSource != null && rule.audioSource.clip != null)
            {
                if (GetSfxNameByClip(rule.audioSource.clip) == sfxName)
                {
                    rule.audioSource.volume = volume;
                }
            }
        }

        if (environmentAudioSource != null && environmentAudioSource.clip != null)
        {
            if (GetSfxNameByClip(environmentAudioSource.clip) == sfxName)
            {
                environmentAudioSource.volume = volume;
            }
        }
    }

    // AudioClip'e göre SFX ismini bul
    private string GetSfxNameByClip(AudioClip clip)
    {
        // Player SFX'lerde ara
        foreach (var sfxClip in playerSfxClips)
        {
            if (sfxClip.clip == clip) return sfxClip.name;
        }

        // Environment SFX'lerde ara
        foreach (var sfxClip in environmentSfxClips)
        {
            if (sfxClip.clip == clip) return sfxClip.name;
        }

        // UI SFX'lerde ara
        foreach (var sfxClip in uiSfxClips)
        {
            if (sfxClip.clip == clip) return sfxClip.name;
        }

        return "";
    }

    // Geriye uyumluluk
    public void PlaySfx(string sfxName)
    {
        // Önce Player'da ara
        if (playerSfxDatabase.ContainsKey(sfxName))
        {
            PlayPlayerSfx(sfxName);
            return;
        }

        // Sonra Environment'da ara
        if (environmentSfxDatabase.ContainsKey(sfxName))
        {
            PlayEnvironmentSfx(sfxName);
            return;
        }

        // Son olarak UI'da ara
        if (uiSfxDatabase.ContainsKey(sfxName))
        {
            PlayUISfx(sfxName);
            return;
        }

        Debug.LogWarning($"SFX '{sfxName}' hiçbir kategoride bulunamadı!");
    }

    public void PlayButtonClick()
    {
        PlayUISfx("buttonClick");
    }
}