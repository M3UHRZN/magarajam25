using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// Sürüklenebilir chip UI component'i
/// </summary>
public class ChipUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI References")]
    [SerializeField] private Image chipIconImage;
    [SerializeField] private TextMeshProUGUI chipNameText;
    [SerializeField] private Image backgroundImage;
    
    [Header("Chip Sprites")]
    [SerializeField] private Sprite doubleJumpChipSprite;
    [SerializeField] private Sprite gunEnhancementChipSprite;
    [SerializeField] private Sprite robotJumpBoostChipSprite;
    [SerializeField] private Sprite robotSpeedBoostChipSprite;
    [SerializeField] private Sprite accessiblePlatformChipSprite;
    
    [Header("Drag Settings")]
    [SerializeField] private float dragScale = 1.2f;
    [SerializeField] private Canvas dragCanvas;
    
    // Chip verisi
    private ChipData chipData;
    private Transform originalParent;
    private Vector3 originalPosition;
    private Vector3 originalScale;
    private CanvasGroup canvasGroup;
    private bool isDragging = false;
    
    // Events
    public System.Action<ChipUI> OnChipDragStarted;
    public System.Action<ChipUI> OnChipDragEnded;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // UI referanslarını otomatik bul
        if (chipIconImage == null)
            chipIconImage = transform.Find("Icon")?.GetComponent<Image>();
        
        if (chipNameText == null)
            chipNameText = GetComponentInChildren<TextMeshProUGUI>();
        
        if (backgroundImage == null)
            backgroundImage = GetComponent<Image>();
        
        if (dragCanvas == null)
            dragCanvas = GetComponentInParent<Canvas>();
        
        // CanvasGroup ekle (drag sırasında transparency için)
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }
    
    #endregion
    
    #region Drag & Drop
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (chipData == null) return;
        
        isDragging = true;
        
        // Orijinal pozisyonu kaydet
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        originalScale = transform.localScale;
        
        // Drag ayarları
        transform.SetParent(dragCanvas.transform);
        transform.localScale = Vector3.one * dragScale;
        canvasGroup.alpha = 0.8f;
        canvasGroup.blocksRaycasts = false;
        
        OnChipDragStarted?.Invoke(this);
        
        Debug.Log($"🔧 Started dragging chip: {chipData.chipName}");
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        // Mouse pozisyonunu takip et
        transform.position = eventData.position;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        isDragging = false;
        
        // Drag ayarlarını sıfırla
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        transform.localScale = originalScale;
        
        // Drop target kontrolü
        GameObject dropTarget = eventData.pointerCurrentRaycast.gameObject;
        
        if (dropTarget != null)
        {
            // Chip slot'a mı bırakıldı?
            ChipSlotUI chipSlot = dropTarget.GetComponent<ChipSlotUI>();
            if (chipSlot != null)
            {
                // Slot açık mı kontrol et
                if (chipSlot.IsActive && chipSlot.IsSlotUnlocked())
                {
                    // Açık slot'a chip'i yerleştir
                    PlaceChipInSlot(chipSlot);
                    return;
                }
                else
                {
                    // Kilitli slot'a bırakıldı - orijinal pozisyona dön
                    Debug.Log($"🔧 Cannot place chip in locked slot - returning to container");
                    ReturnToOriginalPosition();
                    OnChipDragEnded?.Invoke(this);
                    return;
                }
            }
        }
        
        // Geçerli bir drop target yoksa orijinal pozisyona dön
        ReturnToOriginalPosition();
        
        OnChipDragEnded?.Invoke(this);
        
        Debug.Log($"🔧 Ended dragging chip: {chipData.chipName}");
    }
    
    #endregion
    
    #region Chip Management
    
    /// <summary>
    /// Chip verisini ayarla
    /// </summary>
    public void SetChipData(ChipData data)
    {
        chipData = data;
        UpdateChipVisuals();
    }
    
    /// <summary>
    /// Chip verisini al
    /// </summary>
    public ChipData GetChipData()
    {
        return chipData;
    }
    
    /// <summary>
    /// Chip'i slot'a yerleştir (swap desteği ile)
    /// </summary>
    public void PlaceChipInSlot(ChipSlotUI chipSlot)
    {
        // Güvenlik kontrolleri
        if (chipSlot == null || chipData == null) return;
        if (this == null) return;
        
        // GameObject referansını önceden al
        GameObject currentGameObject = null;
        try
        {
            currentGameObject = this.gameObject;
        }
        catch
        {
            Debug.LogWarning("ChipUI gameObject already destroyed");
            return;
        }
        
        if (currentGameObject == null) return;
        
        // Chip'i slot'a yerleştir ve önceki chip'i al
        ChipData previousChip = chipSlot.PlaceChip(chipData);
        
        // Envanterden bu chip'i kaldır (destroy'dan önce!)
        RemoveFromInventory();
        
        // Eğer önceki chip varsa, onu envantere ekle
        if (previousChip != null)
        {
            AddChipToInventory(previousChip);
        }
        
        // Chip adını sakla (destroy'dan önce)
        string chipName = chipData != null ? chipData.chipName : "Unknown";
        
        // Bu UI'yi destroy et (container'da görünmemesi için)
        if (currentGameObject != null)
        {
            Destroy(currentGameObject);
        }
        
        Debug.Log($"🔧 Chip placed in slot: {chipName}");
    }
    
    /// <summary>
    /// Chip'i envanterden kaldır
    /// </summary>
    private void RemoveFromInventory()
    {
        ChipCollector chipCollector = FindFirstObjectByType<ChipCollector>();
        if (chipCollector != null)
        {
            chipCollector.RemoveChipFromInventory(chipData);
        }
    }
    
    /// <summary>
    /// Chip'i envantere ekle
    /// </summary>
    private void AddChipToInventory(ChipData chipData)
    {
        ChipCollector chipCollector = FindFirstObjectByType<ChipCollector>();
        if (chipCollector != null)
        {
            chipCollector.AddChipBackToInventory(chipData);
        }
    }
    
    /// <summary>
    /// Orijinal pozisyona dön
    /// </summary>
    public void ReturnToOriginalPosition()
    {
        transform.SetParent(originalParent);
        transform.localPosition = originalPosition;
        transform.localScale = originalScale;
    }
    
    #endregion
    
    #region Visual Updates
    
    private void UpdateChipVisuals()
    {
        if (chipData == null) return;
        
        // Chip sprite'ını güncelle (artık sadece sprite var, logo yok)
        if (chipIconImage != null)
        {
            chipIconImage.sprite = GetChipSprite(chipData.chipType);
        }
        
        // Chip adını gizle (artık sprite'da gösteriliyor)
        if (chipNameText != null)
        {
            chipNameText.gameObject.SetActive(false);
        }
        
        // Background'u şeffaf yap (artık sprite'da gösteriliyor)
        if (backgroundImage != null)
        {
            backgroundImage.color = new Color(1f, 1f, 1f, 0f); // Şeffaf
        }
    }
    
    /// <summary>
    /// Chip türüne göre uygun chip sprite'ını döndürür
    /// </summary>
    private Sprite GetChipSprite(ChipType chipType)
    {
        switch (chipType)
        {
            case ChipType.DoubleJump:
                return doubleJumpChipSprite;
            case ChipType.GunEnhancement:
                return gunEnhancementChipSprite;
            case ChipType.RobotJumpBoost:
                return robotJumpBoostChipSprite;
            case ChipType.RobotSpeedBoost:
                return robotSpeedBoostChipSprite;
            case ChipType.AccessiblePlatform:
                return accessiblePlatformChipSprite;
            default:
                return doubleJumpChipSprite; // Fallback
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Chip aktif mi?
    /// </summary>
    public bool IsActive => chipData != null;
    
    /// <summary>
    /// Chip türü
    /// </summary>
    public ChipType ChipType => chipData?.chipType ?? ChipType.DoubleJump;
    
    /// <summary>
    /// Sürükleniyor mu?
    /// </summary>
    public bool IsDragging => isDragging;
    
    #endregion
}
