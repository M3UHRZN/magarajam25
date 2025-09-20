using UnityEngine;

/// <summary>
/// Diyalog tetikleyici - herhangi bir objeye atanabilir
/// Player yaklaştığında diyalogu başlatır
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private DialogueData dialogueData;
    [SerializeField] private int dialogueIndex = 0; // Hangi diyalog çalınacak
    
    [Header("Trigger Settings")]
    [SerializeField] private float triggerRadius = 2f;
    [SerializeField] private LayerMask playerLayer = 1;
    [SerializeField] private bool autoTrigger = true;
    
    [Header("UI Settings")]
    [SerializeField] private Vector3 balloonOffset = new Vector3(0, 2f, 0); // Baloncuğun objeye göre pozisyonu
    
    [Header("Debug")]
    [SerializeField] private bool showTriggerRadius = true;
    
    // Components
    private DialogueManager dialogueManager;
    private Collider2D triggerCollider;
    
    // State
    private bool hasTriggered = false;
    private bool isPlayerInRange = false;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupTrigger();
    }
    
    private void Start()
    {
        // DialogueManager'ı bul
        dialogueManager = FindFirstObjectByType<DialogueManager>();
        if (dialogueManager == null)
        {
            Debug.LogError("🔧 DialogueTrigger: DialogueManager bulunamadı!");
        }
        
        // Diyalog verisi kontrolü
        if (dialogueData == null)
        {
            Debug.LogError($"🔧 DialogueTrigger: Diyalog verisi atanmamış! GameObject: {gameObject.name}");
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!autoTrigger) return;
        
        if (IsPlayer(other))
        {
            isPlayerInRange = true;
            TriggerDialogue();
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            isPlayerInRange = false;
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupTrigger()
    {
        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
            
            // Collider boyutunu trigger radius'a göre ayarla
            if (triggerCollider is CircleCollider2D circleCollider)
            {
                circleCollider.radius = triggerRadius;
            }
            else if (triggerCollider is BoxCollider2D boxCollider)
            {
                boxCollider.size = Vector2.one * triggerRadius * 2f;
            }
        }
    }
    
    #endregion
    
    #region Dialogue Logic
    
    /// <summary>
    /// Diyalogu tetikle
    /// </summary>
    public void TriggerDialogue()
    {
        if (hasTriggered && dialogueData != null && dialogueData.playOnlyOnce)
        {
            Debug.Log($"🔧 Dialogue already played: {dialogueData.dialogueName}");
            return;
        }
        
        if (dialogueManager == null || dialogueData == null)
        {
            Debug.LogError("🔧 DialogueTrigger: Manager veya data eksik!");
            return;
        }
        
        if (!dialogueData.IsValid())
        {
            Debug.LogError($"🔧 DialogueTrigger: Geçersiz diyalog verisi - {dialogueData.dialogueName}");
            return;
        }
        
        // Baloncuk pozisyonunu hesapla
        Vector3 balloonPosition = transform.position + balloonOffset;
        
        // Diyalogu başlat
        bool started = dialogueManager.StartDialogue(dialogueData, dialogueIndex, balloonPosition, this);
        
        if (started)
        {
            hasTriggered = true;
            Debug.Log($"🔧 Dialogue triggered: {dialogueData.dialogueName}");
            
            // Eğer ayarlanmışsa objeyi yok et
            if (dialogueData.destroyAfterPlay)
            {
                Destroy(gameObject, 1f); // 1 saniye bekle sonra yok et
            }
        }
    }
    
    /// <summary>
    /// Manuel diyalog tetikleme
    /// </summary>
    [ContextMenu("Trigger Dialogue")]
    public void ManualTrigger()
    {
        TriggerDialogue();
    }
    
    #endregion
    
    #region Utility
    
    private bool IsPlayer(Collider2D other)
    {
        // Layer kontrolü
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            return true;
        }
        
        // PlayerController kontrolü
        if (other.GetComponent<PlayerController>() != null)
        {
            return true;
        }
        
        return false;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Diyalog verisini al
    /// </summary>
    public DialogueData GetDialogueData()
    {
        return dialogueData;
    }
    
    /// <summary>
    /// Diyalog tetiklenmiş mi?
    /// </summary>
    public bool HasTriggered()
    {
        return hasTriggered;
    }
    
    /// <summary>
    /// Player menzilde mi?
    /// </summary>
    public bool IsPlayerInRange()
    {
        return isPlayerInRange;
    }
    
    /// <summary>
    /// Diyalog verisini ayarla
    /// </summary>
    public void SetDialogueData(DialogueData newDialogueData, int index = 0)
    {
        dialogueData = newDialogueData;
        dialogueIndex = index;
        hasTriggered = false; // Reset
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (showTriggerRadius)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
            
            // Baloncuk pozisyonunu göster
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + balloonOffset, 0.3f);
        }
    }
    
    #endregion
}
