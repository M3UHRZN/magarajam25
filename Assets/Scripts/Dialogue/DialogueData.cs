using UnityEngine;

/// <summary>
/// Diyalog veri yapısı - ScriptableObject
/// Elior ve Sim arasındaki konuşmalar için
/// </summary>
[CreateAssetMenu(fileName = "New Dialogue", menuName = "Game/Dialogue")]
public class DialogueData : ScriptableObject
{
    [Header("Dialogue Information")]
    [Tooltip("Diyalogun adı/başlığı")]
    public string dialogueName;
    
    [Tooltip("Diyalog ID'si")]
    public string dialogueID;
    
    [Header("Dialogue Lines")]
    [Tooltip("Konuşma satırları")]
    public DialogueLine[] dialogueLines;
    
    [Header("Settings")]
    [Tooltip("Bu diyalog sadece bir kez mi oynanacak?")]
    public bool playOnlyOnce = true;
    
    [Tooltip("Diyalog tetiklendikten sonra obje yok edilsin mi?")]
    public bool destroyAfterPlay = false;
    
    [Header("Player Control")]
    [Tooltip("Diyalog sırasında oyuncu hareketi dursun mu? (hareket + zıplama)")]
    public bool pausePlayerMovement = false;
    
    #region Public Methods
    
    /// <summary>
    /// Diyalogun geçerli olup olmadığını kontrol et
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(dialogueName) && 
               dialogueLines != null && 
               dialogueLines.Length > 0;
    }
    
    /// <summary>
    /// Diyalog satır sayısını al
    /// </summary>
    public int GetLineCount()
    {
        return dialogueLines?.Length ?? 0;
    }
    
    #endregion
}

/// <summary>
/// Tek bir diyalog satırı
/// </summary>
[System.Serializable]
public class DialogueLine
{
    [Header("Speaker")]
    [Tooltip("Konuşan karakter")]
    public DialogueSpeaker speaker;
    
    [Header("Content")]
    [Tooltip("Konuşma metni")]
    [TextArea(2, 6)]
    public string text;
    
    [Header("Audio")]
    [Tooltip("Bu satır için ses efekti")]
    public AudioClip voiceClip;
    
    [Tooltip("Ses seviyesi (0-1)")]
    [Range(0f, 1f)]
    public float volume = 1f;
    
    [Header("Timing")]
    [Tooltip("Bu satırın ekranda kalma süresi (saniye)")]
    public float displayDuration = 3f;
    
    [Tooltip("Daktilo efekti kullanılsın mı?")]
    public bool useTypewriterEffect = true;
    
    [Header("Visual")]
    [Tooltip("Bu satır için özel baloncuk pozisyonu (opsiyonel)")]
    public BalloonPosition balloonPosition = BalloonPosition.Auto;
}

/// <summary>
/// Konuşan karakterler
/// </summary>
public enum DialogueSpeaker
{
    Elior,
    Sim,
    Narrator
}

/// <summary>
/// Baloncuk pozisyon seçenekleri
/// </summary>
public enum BalloonPosition
{
    Auto,        // Konuşmacıya göre otomatik
    Front,       // Karakterin önünde
    Back,        // Karakterin arkasında
    Custom       // Manuel pozisyon
}
