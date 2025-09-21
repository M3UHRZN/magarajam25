using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Chip slot UI component for drag & drop
/// </summary>
public class ChipSlotUI : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Slot Settings")]
    [SerializeField] private int slotIndex = 0;
    [SerializeField] private bool isActive = true;
    [SerializeField] private int requiredRobotCount = 0; // Bu slot için gerekli robot sayısı
    
    [Header("UI References")]
    [SerializeField] private Image slotImage;
    [SerializeField] private Image chipIconImage;
    [SerializeField] private TextMeshProUGUI chipNameText;
    [SerializeField] private GameObject emptySlotIndicator;
    
    [Header("Slot Sprites")]
    [SerializeField] private Sprite chipSlotLockedSprite;        // Chipsiz (Kilitli)
    [SerializeField] private Sprite chipSlotUnlockedSprite;      // Chipsiz (Kilidi Açık)
    [SerializeField] private Sprite chipSlotDoubleJumpSprite;    // Double Jump Chipli
    [SerializeField] private Sprite chipSlotGunEnhancementSprite; // Gun Enhancement Chipli
    [SerializeField] private Sprite chipSlotRobotJumpBoostSprite; // Robot Jump Boost Chipli
    [SerializeField] private Sprite chipSlotRobotSpeedBoostSprite; // Robot Speed Boost Chipli
    [SerializeField] private Sprite chipSlotAccessiblePlatformSprite; // Accessible Platform Chipli
    
    [Header("Visual Feedback")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private Color occupiedColor = Color.green;
    
    // Slot durumu
    private ChipData currentChip = null;
    private bool isHighlighted = false;
    
    // Events
    public System.Action<ChipSlotUI, ChipData> OnChipPlaced;
    public System.Action<ChipSlotUI, ChipData> OnChipRemoved;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // UI referanslarını otomatik bul
        if (slotImage == null)
            slotImage = GetComponent<Image>();
        
        if (chipIconImage == null)
            chipIconImage = transform.Find("ChipIcon")?.GetComponent<Image>();
        
        if (chipNameText == null)
            chipNameText = GetComponentInChildren<TextMeshProUGUI>();
        
        if (emptySlotIndicator == null)
            emptySlotIndicator = transform.Find("EmptyIndicator")?.gameObject;
        
        // Slot kilidini güncelle
        UpdateSlotLock();
        UpdateSlotVisuals();
    }
    
    private void Start()
    {
        // Robot sayısı değiştiğinde slot'u güncelle
        InvokeRepeating(nameof(UpdateSlotLock), 0f, 0.5f);
    }
    
    #endregion
    
    #region Drag & Drop
    
    public void OnDrop(PointerEventData eventData)
    {
        // Sürüklenen objeyi kontrol et
        GameObject draggedObject = eventData.pointerDrag;
        if (draggedObject == null) return;
        
        // Chip component'ini kontrol et
        ChipUI chipUI = draggedObject.GetComponent<ChipUI>();
        if (chipUI == null) return;
        
        // Slot aktif ve açık mı kontrol et
        if (!isActive || !IsSlotUnlocked())
        {
            // Kilitli slot'a chip atıldı - chip'i orijinal pozisyonuna geri döndür
            if (chipUI != null)
            {
                chipUI.ReturnToOriginalPosition();
            }
            Debug.Log($"🔧 Cannot place chip in locked slot {slotIndex} - returning to container");
            return;
        }
        
        // ChipUI'nin PlaceChipInSlot metodunu çağır (bu swap sistemini de halledecek)
        chipUI.PlaceChipInSlot(this);
        
        Debug.Log($"🔧 Chip '{chipUI.GetChipData().chipName}' placed in slot {slotIndex}");
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Kilitli slot'larda da highlight göster (kırmızı renkte)
        isHighlighted = true;
        UpdateSlotVisuals();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        isHighlighted = false;
        UpdateSlotVisuals();
    }
    
    #endregion
    
    #region Chip Management
    
    /// <summary>
    /// Slot'a chip yerleştir (swap desteği ile)
    /// </summary>
    public ChipData PlaceChip(ChipData chipData)
    {
        ChipData previousChip = currentChip; // Store previous chip for swap
        
        if (currentChip != null)
        {
            // Eski chip'in efektini kaldır
            ApplyChipToSystem(currentChip, false);
        }
        
        currentChip = chipData;
        UpdateSlotVisuals();
        
        // ChipSystem'e yeni chip'i uygula
        ApplyChipToSystem(chipData, true);
        
        OnChipPlaced?.Invoke(this, chipData);
        
        Debug.Log($"🔧 Chip '{chipData.chipName}' placed in slot {slotIndex}");
        
        // Return previous chip for potential swap
        return previousChip;
    }
    
    /// <summary>
    /// Slot'tan chip'i kaldır
    /// </summary>
    public void RemoveChip()
    {
        if (currentChip == null) return;
        
        ChipData removedChip = currentChip;
        
        // ChipSystem'den chip'i kaldır
        ApplyChipToSystem(removedChip, false);
        
        // Chip'i envantere geri ekle
        AddChipBackToInventory(removedChip);
        
        // Slot'taki ChipUI'yi bul ve aktif et
        ChipUI chipUI = GetComponentInChildren<ChipUI>();
        if (chipUI != null)
        {
            chipUI.gameObject.SetActive(true);
            chipUI.ReturnToOriginalPosition();
        }
        
        currentChip = null;
        UpdateSlotVisuals();
        
        OnChipRemoved?.Invoke(this, removedChip);
        
        Debug.Log($"🔧 Chip '{removedChip.chipName}' removed from slot {slotIndex}");
    }
    
    /// <summary>
    /// Chip'i envantere geri ekle
    /// </summary>
    private void AddChipBackToInventory(ChipData chipData)
    {
        ChipCollector chipCollector = FindFirstObjectByType<ChipCollector>();
        if (chipCollector != null)
        {
            chipCollector.AddChipBackToInventory(chipData);
        }
    }
    
    /// <summary>
    /// Slot'u temizle
    /// </summary>
    public void ClearSlot()
    {
        currentChip = null;
        UpdateSlotVisuals();
    }
    
    #endregion
    
    #region Chip System Integration
    
    private void ApplyChipToSystem(ChipData chipData, bool apply)
    {
        Debug.Log($"🔧 ApplyChipToSystem called for chip: {chipData.chipName}, Type: {chipData.chipType}, Apply: {apply}");
        
        ChipSystem chipSystem = FindFirstObjectByType<ChipSystem>();
        if (chipSystem == null) 
        {
            Debug.LogError("❌ ChipSystem not found!");
            return;
        }
        
        // ChipSystem'e chip'i uygula/kaldır
        chipSystem.ApplyChipEffects(chipData, apply);
    }
    
    #endregion
    
    #region Visual Updates
    
    private void UpdateSlotVisuals()
    {
        // Slot sprite'ını güncelle
        if (slotImage != null)
        {
            if (!IsSlotUnlocked())
            {
                // Chipsiz (Kilitli) - kilitli slot sprite'ı
                slotImage.sprite = chipSlotLockedSprite;
                slotImage.color = isHighlighted ? new Color(1f, 0.8f, 0.8f, 1f) : Color.white; // Hafif kırmızımsı highlight
            }
            else if (currentChip != null)
            {
                // Spesifik Chipli - chip türüne göre sprite
                Sprite chipSlotSprite = GetChipSlotSprite(currentChip.chipType);
                slotImage.sprite = chipSlotSprite;
                slotImage.color = isHighlighted ? new Color(1f, 1f, 0.8f, 1f) : Color.white; // Hafif sarımsı highlight
            }
            else
            {
                // Chipsiz (Kilidi Açık) - açık slot sprite'ı
                slotImage.sprite = chipSlotUnlockedSprite;
                slotImage.color = isHighlighted ? new Color(1f, 1f, 0.8f, 1f) : Color.white; // Hafif sarımsı highlight
            }
        }
        
        // Chip icon'unu gizle (artık sprite'da gösteriliyor)
        if (chipIconImage != null)
        {
            chipIconImage.gameObject.SetActive(false);
        }
        
        // Chip adını güncelle (opsiyonel - istersen gizleyebiliriz)
        if (chipNameText != null)
        {
            if (currentChip != null)
            {
                chipNameText.text = currentChip.chipName;
                chipNameText.gameObject.SetActive(true);
            }
            else
            {
                chipNameText.gameObject.SetActive(false);
            }
        }
        
        // Boş slot göstergesini gizle (artık sprite'da gösteriliyor)
        if (emptySlotIndicator != null)
        {
            emptySlotIndicator.SetActive(false);
        }
    }
    
    /// <summary>
    /// Chip türüne göre uygun slot sprite'ını döndürür
    /// </summary>
    private Sprite GetChipSlotSprite(ChipType chipType)
    {
        switch (chipType)
        {
            case ChipType.DoubleJump:
                return chipSlotDoubleJumpSprite;
            case ChipType.GunEnhancement:
                return chipSlotGunEnhancementSprite;
            case ChipType.RobotJumpBoost:
                return chipSlotRobotJumpBoostSprite;
            case ChipType.RobotSpeedBoost:
                return chipSlotRobotSpeedBoostSprite;
            case ChipType.AccessiblePlatform:
                return chipSlotAccessiblePlatformSprite;
            default:
                return chipSlotUnlockedSprite; // Fallback olarak açık slot sprite'ı
        }
    }
    
    #endregion
    
    #region Slot Lock System
    
    private void UpdateSlotLock()
    {
        bool wasUnlocked = IsSlotUnlocked();
        isActive = wasUnlocked;
        
        // Debug için robot sayısını logla
        RobotManager robotManager = FindFirstObjectByType<RobotManager>();
        if (robotManager != null)
        {
            int currentRobotCount = robotManager.GetCollectedRobotCount();
            if (currentRobotCount != 0) // Sadece robot varsa logla
            {
                Debug.Log($"🔧 Slot {slotIndex}: Required={requiredRobotCount}, Current={currentRobotCount}, Unlocked={wasUnlocked}");
            }
        }
        
        // Eğer slot kilitlendiyse ve içinde chip varsa, chip'i kaldırma - sadece pasif yap
        // Chip slot'ta kalır ama aktif olmaz
        if (!wasUnlocked && currentChip != null)
        {
            // Chip'in efektini kaldır ama chip'i slot'ta bırak
            ApplyChipToSystem(currentChip, false);
            Debug.Log($"🔧 Slot {slotIndex} locked - chip '{currentChip.chipName}' effects disabled");
        }
        else if (wasUnlocked && currentChip != null)
        {
            // Slot açıldıysa ve chip varsa, chip'in efektini aktif et
            ApplyChipToSystem(currentChip, true);
            Debug.Log($"🔧 Slot {slotIndex} unlocked - chip '{currentChip.chipName}' effects enabled");
        }
        
        UpdateSlotVisuals();
    }
    
    public bool IsSlotUnlocked()
    {
        RobotManager robotManager = FindFirstObjectByType<RobotManager>();
        if (robotManager == null) return false;
        
        // Toplam toplanan robot sayısını kullan (spawn/deploy durumundan bağımsız)
        int totalRobotCount = robotManager.GetTotalCollectedRobotCount();
        
        // Slot index'e göre gerekli robot sayısını hesapla
        int requiredRobots = GetRequiredRobotCountForSlot(slotIndex);
        
        Debug.Log($"🔧 Slot {slotIndex}: Total robots: {totalRobotCount}, Required: {requiredRobots}, Unlocked: {totalRobotCount >= requiredRobots}");
        
        return totalRobotCount >= requiredRobots;
    }
    
    /// <summary>
    /// Slot index'e göre gerekli robot sayısını hesapla
    /// </summary>
    private int GetRequiredRobotCountForSlot(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return 2; // 1. slot - 2 robot
            case 1: return 4; // 2. slot - 4 robot
            case 2: return 6; // 3. slot - 6 robot
            default: return 999; // Diğer slot'lar - çok yüksek sayı (kilitli)
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Slot'ta chip var mı?
    /// </summary>
    public bool HasChip => currentChip != null;
    
    /// <summary>
    /// Mevcut chip
    /// </summary>
    public ChipData CurrentChip => currentChip;
    
    /// <summary>
    /// Slot index
    /// </summary>
    public int SlotIndex => slotIndex;
    
    /// <summary>
    /// Slot aktif mi?
    /// </summary>
    public bool IsActive => isActive;
    
    /// <summary>
    /// Slot'u aktif/pasif yap
    /// </summary>
    public void SetActive(bool active)
    {
        isActive = active;
        UpdateSlotVisuals();
    }
    
    #endregion
}
