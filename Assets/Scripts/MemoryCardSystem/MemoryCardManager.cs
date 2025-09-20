using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// Hafıza kartı sistemi ana yöneticisi
/// Kart toplama, görüntüleme ve oyuncu kontrolü yönetimi
/// </summary>
public class MemoryCardManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private MemoryCardUI cardUI;
    
    [Header("Input Settings")]
    [SerializeField] private InputAction closeCardAction;
    
    [Header("Collection Settings")]
    [SerializeField] private bool allowDuplicateCards = false;
    [SerializeField] private int maxCardsPerSession = 10;
    
    // Components
    private PlayerController playerController;
    
    // State
    private List<MemoryCardData> collectedCards = new List<MemoryCardData>();
    private bool isCardOpen = false;
    
    // Events
    public System.Action<MemoryCardData> OnCardCollected;
    public System.Action<MemoryCardData> OnCardShown;
    public System.Action OnCardClosed;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupComponents();
        SetupInput();
    }
    
    private void Start()
    {
        // UI'yi gizle
        if (cardUI != null)
        {
            cardUI.HideCard();
        }
    }
    
    private void OnEnable()
    {
        EnableInput();
    }
    
    private void OnDisable()
    {
        DisableInput();
    }
    
    private void OnDestroy()
    {
        DisableInput();
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        // PlayerController'ı bul
        playerController = FindFirstObjectByType<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("🔧 MemoryCardManager: PlayerController bulunamadı!");
        }
        
        // UI'yi bul
        if (cardUI == null)
        {
            cardUI = FindFirstObjectByType<MemoryCardUI>();
            if (cardUI == null)
            {
                Debug.LogWarning("🔧 MemoryCardManager: MemoryCardUI bulunamadı!");
            }
        }
    }
    
    private void SetupInput()
    {
        // ESC tuşu ile kart kapatma
        closeCardAction = new InputAction("CloseCard", InputActionType.Button, "<Keyboard>/escape");
        closeCardAction.performed += OnCloseCardPressed;
    }
    
    private void EnableInput()
    {
        closeCardAction?.Enable();
    }
    
    private void DisableInput()
    {
        closeCardAction?.Disable();
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Hafıza kartını topla ve göster
    /// </summary>
    public bool CollectCard(MemoryCardData cardData)
    {
        if (cardData == null)
        {
            Debug.LogWarning("🔧 MemoryCardManager: Geçersiz kart verisi!");
            return false;
        }
        
        if (!cardData.IsValid())
        {
            Debug.LogWarning($"🔧 MemoryCardManager: Kart geçersiz - {cardData.cardName}");
            return false;
        }
        
        // Duplicate kontrolü
        if (!allowDuplicateCards && collectedCards.Contains(cardData))
        {
            Debug.Log($"🔧 MemoryCardManager: Kart zaten toplanmış - {cardData.cardName}");
            return false;
        }
        
        // Maksimum kart kontrolü
        if (collectedCards.Count >= maxCardsPerSession)
        {
            Debug.LogWarning($"🔧 MemoryCardManager: Maksimum kart sayısına ulaşıldı ({maxCardsPerSession})");
            return false;
        }
        
        // Kartı listeye ekle
        if (!collectedCards.Contains(cardData))
        {
            collectedCards.Add(cardData);
        }
        
        // Kayıt sistemini güncelle
        SaveManager.SaveMemoryCardsCollected(collectedCards.Count);
        
        // Kartı göster
        ShowCard(cardData);
        
        // Event'i tetikle
        OnCardCollected?.Invoke(cardData);
        
        Debug.Log($"🔧 MemoryCardManager: Kart toplandı - {cardData.cardName} (Toplam: {collectedCards.Count})");
        return true;
    }
    
    /// <summary>
    /// Kartı göster
    /// </summary>
    public void ShowCard(MemoryCardData cardData)
    {
        if (cardData == null || cardUI == null) return;
        
        isCardOpen = true;
        
        // Player movement'ı durdur
        SetPlayerMovementEnabled(false);
        
        // UI'yi göster
        cardUI.ShowCard(cardData);
        
        // Event'i tetikle
        OnCardShown?.Invoke(cardData);
        
        Debug.Log($"🔧 MemoryCardManager: Kart gösteriliyor - {cardData.cardName}");
    }
    
    /// <summary>
    /// Kartı kapat
    /// </summary>
    public void CloseCard()
    {
        if (!isCardOpen || cardUI == null) return;
        
        isCardOpen = false;
        
        // Player movement'ı tekrar aktif et
        SetPlayerMovementEnabled(true);
        
        // UI'yi gizle
        cardUI.HideCard();
        
        // Event'i tetikle
        OnCardClosed?.Invoke();
        
        Debug.Log("🔧 MemoryCardManager: Kart kapatıldı");
    }
    
    /// <summary>
    /// Kart açık mı?
    /// </summary>
    public bool IsCardOpen()
    {
        return isCardOpen;
    }
    
    /// <summary>
    /// Toplanan kart sayısı
    /// </summary>
    public int GetCollectedCardCount()
    {
        return collectedCards.Count;
    }
    
    /// <summary>
    /// Toplanan kartları al
    /// </summary>
    public List<MemoryCardData> GetCollectedCards()
    {
        return new List<MemoryCardData>(collectedCards);
    }
    
    /// <summary>
    /// Belirli bir kart toplanmış mı?
    /// </summary>
    public bool HasCard(MemoryCardData cardData)
    {
        return collectedCards.Contains(cardData);
    }
    
    #endregion
    
    #region Private Methods
    
    private void SetPlayerMovementEnabled(bool enabled)
    {
        if (playerController != null)
        {
            playerController.SetMovementEnabled(enabled);
        }
    }
    
    #endregion
    
    #region Input Events
    
    private void OnCloseCardPressed(InputAction.CallbackContext context)
    {
        if (isCardOpen)
        {
            CloseCard();
        }
    }
    
    #endregion
    
    #region Debug
    
    [ContextMenu("Debug: Show Card Count")]
    private void DebugShowCardCount()
    {
        Debug.Log($"🔧 MemoryCardManager: Toplanan kart sayısı: {collectedCards.Count}");
        foreach (var card in collectedCards)
        {
            Debug.Log($"  - {card.cardName}");
        }
    }
    
    #endregion
}
