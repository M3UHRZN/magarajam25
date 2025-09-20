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
        ChipSystem chipSystem = FindFirstObjectByType<ChipSystem>();
        if (chipSystem == null) return;
        
        // ChipSystem'e chip'i uygula/kaldır
        switch (chipData.chipType)
        {
            case ChipType.DoubleJump:
                ApplyDoubleJumpEffect(chipData, apply);
                break;
            case ChipType.GunEnhancement:
                ApplyGunEnhancementEffect(chipData, apply);
                break;
            case ChipType.RobotJumpBoost:
                ApplyRobotJumpBoostEffect(chipData, apply);
                break;
            case ChipType.RobotSpeedBoost:
                ApplyRobotSpeedBoostEffect(chipData, apply);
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
    
    private void ApplyGunEnhancementEffect(ChipData chipData, bool apply)
    {
        GunController gunController = FindFirstObjectByType<GunController>();
        if (gunController == null) return;
        
        if (apply)
        {
            // Orijinal değerleri al
            var originalValues = gunController.GetOriginalValues();
            
            // Multiplier'ları uygula (orijinal değerler üzerinden)
            gunController.SetPushForce(originalValues.pushForce * chipData.forceMultiplier);
            gunController.SetPullForce(originalValues.pullForce * chipData.forceMultiplier);
            gunController.SetGunRange(originalValues.gunRange * chipData.rangeMultiplier);
            gunController.SetEffectRadius(originalValues.effectRadius * chipData.rangeMultiplier);
            
            Debug.Log($"🔧 Gun Enhancement chip applied! Force: {chipData.forceMultiplier}x, Range: {chipData.rangeMultiplier}x");
        }
        else
        {
            // Orijinal değerlere geri döndür
            gunController.ResetToOriginalValues();
            
            Debug.Log($"🔧 Gun Enhancement chip removed!");
        }
    }
    
    private void ApplyRobotJumpBoostEffect(ChipData chipData, bool apply)
    {
        // Robot jump boost collider'larını aktif/pasif yap
        var robotJumpColliders = FindObjectsByType<RobotJumpBoostCollider>(FindObjectsSortMode.None);
        
        foreach (var collider in robotJumpColliders)
        {
            collider.SetEnabled(apply);
            if (apply)
            {
                collider.SetMultiplier(chipData.jumpForceMultiplier);
                collider.SetRadius(chipData.jumpColliderRadius);
            }
        }
        
        Debug.Log($"🔧 Robot Jump Boost chip {(apply ? "applied" : "removed")}! Multiplier: {chipData.jumpForceMultiplier}x");
    }
    
    private void ApplyRobotSpeedBoostEffect(ChipData chipData, bool apply)
    {
        // Robot speed boost collider'larını aktif/pasif yap
        var robotSpeedColliders = FindObjectsByType<RobotSpeedBoostCollider>(FindObjectsSortMode.None);
        
        foreach (var collider in robotSpeedColliders)
        {
            collider.SetEnabled(apply);
            if (apply)
            {
                collider.SetMultiplier(chipData.speedMultiplier);
                collider.SetRadius(chipData.speedColliderRadius);
            }
        }
        
        Debug.Log($"🔧 Robot Speed Boost chip {(apply ? "applied" : "removed")}! Multiplier: {chipData.speedMultiplier}x");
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
                if (isHighlighted)
                {
                    // Kilitli slot + highlight - kırmızı (chip bırakılamaz!)
                    slotImage.color = Color.red;
                }
                else
                {
                    // Kilitli slot - koyu gri
                    slotImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);
                }
            }
            else if (currentChip != null)
            {
                if (isHighlighted)
                {
                    // Dolu slot + highlight - turuncu (swap olabilir)
                    slotImage.color = new Color(1f, 0.5f, 0f, 1f);
                }
                else
                {
                    // Dolu slot - yeşil
                    slotImage.color = Color.green;
                }
            }
            else if (isHighlighted)
            {
                // Boş açık slot + highlight - sarı (chip bırakılabilir)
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
        
        int currentRobotCount = robotManager.GetCollectedRobotCount();
        
        // Slot index'e göre gerekli robot sayısını hesapla
        int requiredRobots = GetRequiredRobotCountForSlot(slotIndex);
        
        return currentRobotCount >= requiredRobots;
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
