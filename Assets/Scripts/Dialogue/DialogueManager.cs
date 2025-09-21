using UnityEngine;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Diyalog sistemi ana yöneticisi - çoklu satır desteği
/// Tüm diyalogları koordine eder
/// </summary>
public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private DialogueUI dialogueUI;
    
    [Header("Audio Settings")]
    [SerializeField] private AudioSource dialogueAudioSource; // Diyalog sesleri için AudioSource
    [SerializeField] private bool playVoiceClips = true; // Ses efektleri çalınsın mı?
    [SerializeField] private bool playTextSounds = true; // Metin geçiş sesleri çalınsın mı?
    
    [Header("Settings")]
    [SerializeField] private bool pausePlayerMovement = false; // Diyalog sırasında oyuncu dursun mu?
    [SerializeField] private float dialogueSpacing = 1f; // Diyalog satırları arasındaki boşluk
    
    // Components
    private PlayerController playerController;
    
    // State
    private bool isDialogueActive = false;
    private DialogueData currentDialogue;
    private DialogueTrigger currentTrigger;
    private Coroutine dialogueCoroutine;
    
    // Played dialogues (tekrar oynanmasın diye)
    private HashSet<string> playedDialogues = new HashSet<string>();
    
    // Events
    public System.Action<DialogueData> OnDialogueStarted;
    public System.Action<DialogueData> OnDialogueEnded;
    public System.Action<DialogueLine> OnLineDisplayed;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupComponents();
    }
    
    private void Start()
    {
        // UI'yi gizle
        if (dialogueUI != null)
        {
            dialogueUI.HideDialogue();
        }
    }
    
    private void OnDestroy()
    {
        // Coroutine'leri temizle
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        // PlayerController'ı bul
        playerController = FindFirstObjectByType<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("🔧 DialogueManager: PlayerController bulunamadı!");
        }
        
        // UI'yi bul
        if (dialogueUI == null)
        {
            dialogueUI = FindFirstObjectByType<DialogueUI>();
            if (dialogueUI == null)
            {
                Debug.LogWarning("🔧 DialogueManager: DialogueUI bulunamadı!");
            }
        }
        
        // AudioSource'u ayarla
        if (dialogueAudioSource == null)
        {
            dialogueAudioSource = GetComponent<AudioSource>();
            if (dialogueAudioSource == null)
            {
                dialogueAudioSource = gameObject.AddComponent<AudioSource>();
                Debug.Log("🔧 DialogueManager: AudioSource eklendi");
            }
        }
        
        // AudioSource ayarları
        dialogueAudioSource.playOnAwake = false;
        dialogueAudioSource.loop = false;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Diyalogu başlat - tüm satırları çalar
    /// </summary>
    public bool StartDialogue(DialogueData dialogueData, int lineIndex, Vector3 balloonPosition, DialogueTrigger trigger)
    {
        if (dialogueData == null || !dialogueData.IsValid())
        {
            Debug.LogWarning("🔧 DialogueManager: Geçersiz diyalog verisi!");
            return false;
        }
        
        if (isDialogueActive)
        {
            Debug.Log("🔧 DialogueManager: Başka bir diyalog aktif!");
            return false;
        }
        
        // Eğer bu diyalog daha önce oynandıysa ve tek seferlik ise
        if (dialogueData.playOnlyOnce && playedDialogues.Contains(dialogueData.dialogueID))
        {
            Debug.Log($"🔧 DialogueManager: Diyalog zaten oynandı - {dialogueData.dialogueName}");
            return false;
        }
        
        // Diyalogu başlat
        currentDialogue = dialogueData;
        currentTrigger = trigger;
        isDialogueActive = true;
        
        // Player movement'ı durdur
        if (pausePlayerMovement)
        {
            SetPlayerMovementEnabled(false);
        }
        
        // Player pozisyonunu UI'ye ver (baloncuk pozisyonları için)
        if (dialogueUI != null)
        {
            dialogueUI.SetPlayerPosition(balloonPosition);
        }
        
        // Diyalog coroutine'ini başlat
        dialogueCoroutine = StartCoroutine(PlayDialogueSequence());
        
        // Oynanmış diyaloglar listesine ekle
        if (!playedDialogues.Contains(dialogueData.dialogueID))
        {
            playedDialogues.Add(dialogueData.dialogueID);
        }
        
        // Event'i tetikle
        OnDialogueStarted?.Invoke(dialogueData);
        
        Debug.Log($"🔧 DialogueManager: Diyalog başlatıldı - {dialogueData.dialogueName}");
        return true;
    }
    
    /// <summary>
    /// Diyalogu durdur
    /// </summary>
    public void StopDialogue()
    {
        if (!isDialogueActive) return;
        
        // Coroutine'i durdur
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }
        
        // UI'yi gizle
        if (dialogueUI != null)
        {
            dialogueUI.HideDialogue();
        }
        
        // Ses efektlerini durdur
        StopDialogueAudio();
        
        // Player movement'ı tekrar aktif et
        if (pausePlayerMovement)
        {
            SetPlayerMovementEnabled(true);
        }
        
        // Event'i tetikle
        OnDialogueEnded?.Invoke(currentDialogue);
        
        // State'i temizle
        isDialogueActive = false;
        currentDialogue = null;
        currentTrigger = null;
        
        Debug.Log("🔧 DialogueManager: Diyalog durduruldu");
    }
    
    /// <summary>
    /// Diyalog aktif mi?
    /// </summary>
    public bool IsDialogueActive()
    {
        return isDialogueActive;
    }
    
    /// <summary>
    /// Belirli bir diyalog oynandı mı?
    /// </summary>
    public bool HasDialoguePlayed(string dialogueID)
    {
        return playedDialogues.Contains(dialogueID);
    }
    
    /// <summary>
    /// Oynanmış diyalogları temizle
    /// </summary>
    public void ClearPlayedDialogues()
    {
        playedDialogues.Clear();
        Debug.Log("🔧 DialogueManager: Oynanmış diyaloglar temizlendi");
    }
    
    #endregion
    
    #region Private Methods
    
    /// <summary>
    /// Diyalog sırasını çal - tüm satırları sırayla
    /// </summary>
    private IEnumerator PlayDialogueSequence()
    {
        // Tüm satırları sırayla çal
        for (int i = 0; i < currentDialogue.dialogueLines.Length; i++)
        {
            DialogueLine line = currentDialogue.dialogueLines[i];
            
            Debug.Log($"🔧 Playing dialogue line {i + 1}/{currentDialogue.dialogueLines.Length}: {line.speaker} - {line.text}");
            
            // UI'yi göster
            if (dialogueUI != null)
            {
                dialogueUI.ShowDialogue(line);
            }
            
            // Ses efektlerini çal
            PlayDialogueAudio(line);
            
            // Event'i tetikle
            OnLineDisplayed?.Invoke(line);
            
            // Satırın süresince bekle
            yield return new WaitForSeconds(line.displayDuration);
            
            // Eğer son satır değilse kısa bir ara ver
            if (i < currentDialogue.dialogueLines.Length - 1)
            {
                // Baloncuğu gizle
                if (dialogueUI != null)
                {
                    dialogueUI.HideDialogue();
                }
                
                yield return new WaitForSeconds(dialogueSpacing);
            }
        }
        
        // Diyalogu bitir
        StopDialogue();
    }
    
    private void SetPlayerMovementEnabled(bool enabled)
    {
        if (playerController != null)
        {
            playerController.SetMovementEnabled(enabled);
        }
    }
    
    /// <summary>
    /// Diyalog satırı için ses efektlerini çal
    /// </summary>
    private void PlayDialogueAudio(DialogueLine line)
    {
        if (!playVoiceClips && !playTextSounds) return;
        
        // Konuşma sesi çal
        if (playVoiceClips && line.voiceClip != null)
        {
            PlayVoiceClip(line.voiceClip, line.volume);
        }
        
        // Metin geçiş sesi çal
        if (playTextSounds)
        {
            PlayTextSound(line.speaker);
        }
    }
    
    /// <summary>
    /// Konuşma sesini çal
    /// </summary>
    private void PlayVoiceClip(AudioClip voiceClip, float volume)
    {
        if (dialogueAudioSource != null && voiceClip != null)
        {
            dialogueAudioSource.clip = voiceClip;
            dialogueAudioSource.volume = volume;
            dialogueAudioSource.Play();
        }
    }
    
    /// <summary>
    /// Konuşmacıya göre metin geçiş sesi çal
    /// </summary>
    private void PlayTextSound(DialogueSpeaker speaker)
    {
        if (SfxManager.Instance == null) return;
        
        switch (speaker)
        {
            case DialogueSpeaker.Elior:
                // Elior için hafif metin geçiş sesi
                SfxManager.Instance.PlayEnvironmentSfx("Hafif Text Geçme Sesi");
                break;
                
            case DialogueSpeaker.Sim:
                // Sim (Robot) için robot konuşma sesi
                SfxManager.Instance.PlayEnvironmentSfx("Robot Konuşma Text");
                break;
                
            case DialogueSpeaker.Narrator:
                // Narrator için sağlam metin geçiş sesi
                SfxManager.Instance.PlayEnvironmentSfx("Sağlam Text Geçme Sesi");
                break;
        }
    }
    
    /// <summary>
    /// Diyalog seslerini durdur
    /// </summary>
    public void StopDialogueAudio()
    {
        if (dialogueAudioSource != null && dialogueAudioSource.isPlaying)
        {
            dialogueAudioSource.Stop();
        }
    }
    
    #endregion
    
    #region Debug
    
    [ContextMenu("Debug: Show Played Dialogues")]
    private void DebugShowPlayedDialogues()
    {
        Debug.Log($"🔧 DialogueManager: Oynanmış diyalog sayısı: {playedDialogues.Count}");
        foreach (string dialogueID in playedDialogues)
        {
            Debug.Log($"  - {dialogueID}");
        }
    }
    
    [ContextMenu("Debug: Clear Played Dialogues")]
    private void DebugClearPlayedDialogues()
    {
        ClearPlayedDialogues();
    }
    
    #endregion
}
