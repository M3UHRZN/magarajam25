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
        if (!isActive || !IsSlotUnlocked()) return;
        
        // Sürüklenen objeyi kontrol et
        GameObject draggedObject = eventData.pointerDrag;
        if (draggedObject == null) return;
        
        // Chip component'ini kontrol et
        ChipUI chipUI = draggedObject.GetComponent<ChipUI>();
        if (chipUI == null) return;
        
        // Chip'i slot'a yerleştir
        PlaceChip(chipUI.GetChipData());
        
        // ChipUI'yi slot'a taşı
        chipUI.transform.SetParent(transform);
        chipUI.transform.localPosition = Vector3.zero;
        chipUI.transform.localScale = Vector3.one;
        
        Debug.Log($"🔧 Chip '{chipUI.GetChipData().chipName}' placed in slot {slotIndex}");
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isActive) return;
        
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
    /// Slot'a chip yerleştir
    /// </summary>
    public void PlaceChip(ChipData chipData)
    {
        if (currentChip != null)
        {
            // Eski chip'i kaldır
            RemoveChip();
        }
        
        currentChip = chipData;
        UpdateSlotVisuals();
        
        // ChipSystem'e chip'i uygula
        ApplyChipToSystem(chipData, true);
        
        OnChipPlaced?.Invoke(this, chipData);
        
        Debug.Log($"🔧 Chip '{chipData.chipName}' placed in slot {slotIndex}");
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
        ChipSystem chipSystem = FindFirstObjectByType<ChipSystem>();
        if (chipSystem == null) return;
        
        // ChipSystem'e chip'i uygula/kaldır
        switch (chipData.chipType)
        {
            case ChipType.DoubleJump:
                ApplyDoubleJumpEffect(chipData, apply);
                break;
            case ChipType.SpeedBoost:
                ApplySpeedBoostEffect(chipData, apply);
                break;
            case ChipType.HealthBoost:
                ApplyHealthBoostEffect(chipData, apply);
                break;
            case ChipType.RobotCount:
                ApplyRobotCountEffect(chipData, apply);
                break;
            case ChipType.PlatformActivation:
                ApplyPlatformActivationEffect(chipData, apply);
                break;
        }
    }
    
    private void ApplyDoubleJumpEffect(ChipData chipData, bool apply)
    {
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController == null) 
        {
            Debug.LogError("❌ PlayerController not found!");
            return;
        }
        
        if (apply)
        {
            playerController.SetDoubleJumpAvailable(chipData.allowDoubleJump);
            Debug.Log($"🔧 Double Jump chip APPLIED! Force: {chipData.doubleJumpForce}, Available: {chipData.allowDoubleJump}");
        }
        else
        {
            playerController.SetDoubleJumpAvailable(false);
            Debug.Log($"🔧 Double Jump chip REMOVED!");
        }
    }
    
    private void ApplySpeedBoostEffect(ChipData chipData, bool apply)
    {
        if (apply)
        {
            Debug.Log($"🔧 Speed Boost chip applied! Multiplier: {chipData.speedMultiplier}x");
        }
        else
        {
            Debug.Log($"🔧 Speed Boost chip removed!");
        }
    }
    
    private void ApplyHealthBoostEffect(ChipData chipData, bool apply)
    {
        if (apply)
        {
            Debug.Log($"🔧 Health Boost chip applied! Increase: +{chipData.healthIncrease}");
        }
        else
        {
            Debug.Log($"🔧 Health Boost chip removed!");
        }
    }
    
    private void ApplyRobotCountEffect(ChipData chipData, bool apply)
    {
        if (apply)
        {
            Debug.Log($"🔧 Robot Count chip applied! Additional: +{chipData.additionalRobotCount}");
        }
        else
        {
            Debug.Log($"🔧 Robot Count chip removed!");
        }
    }
    
    private void ApplyPlatformActivationEffect(ChipData chipData, bool apply)
    {
        if (apply)
        {
            Debug.Log($"🔧 Platform Activation chip applied! Range: {chipData.platformActivationRange}m");
        }
        else
        {
            Debug.Log($"🔧 Platform Activation chip removed!");
        }
    }
    
    #endregion
    
    #region Visual Updates
    
    private void UpdateSlotVisuals()
    {
        // Slot rengini güncelle
        if (slotImage != null)
        {
            if (!IsSlotUnlocked())
            {
                // Kilitli slot - koyu gri
                slotImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            }
            else if (currentChip != null)
            {
                // Dolu slot - yeşil
                slotImage.color = Color.green;
            }
            else if (isHighlighted)
            {
                // Highlight - sarı
                slotImage.color = Color.yellow;
            }
            else
            {
                // Boş açık slot - beyaz
                slotImage.color = Color.white;
            }
        }
        
        // Chip icon'unu güncelle
        if (chipIconImage != null)
        {
            if (currentChip != null)
            {
                chipIconImage.sprite = currentChip.GetChipIcon();
                chipIconImage.gameObject.SetActive(true);
            }
            else
            {
                chipIconImage.gameObject.SetActive(false);
            }
        }
        
        // Chip adını güncelle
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
        
        // Boş slot göstergesini güncelle
        if (emptySlotIndicator != null)
        {
            emptySlotIndicator.SetActive(currentChip == null);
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
        
        // Eğer slot kilitlendiyse ve içinde chip varsa, chip'i kaldır
        if (!wasUnlocked && currentChip != null)
        {
            RemoveChip();
        }
        
        UpdateSlotVisuals();
    }
    
    private bool IsSlotUnlocked()
    {
        RobotManager robotManager = FindFirstObjectByType<RobotManager>();
        if (robotManager == null) return false;
        
        int currentRobotCount = robotManager.GetCollectedRobotCount();
        return currentRobotCount >= requiredRobotCount;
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
