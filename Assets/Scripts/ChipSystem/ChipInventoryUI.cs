using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Chip envanter UI sistemi - Sağdaki çanta bölümü
/// </summary>
public class ChipInventoryUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform chipContainer; // Vertical Layout Group'un parent'ı
    [SerializeField] private GameObject chipUIPrefab; // Chip UI prefab'ı
    [SerializeField] private ScrollRect scrollRect; // Scroll için
    
    [Header("Chip Slots")]
    [SerializeField] private ChipSlotUI[] chipSlots; // Sol taraftaki chip slot'ları
    
    // Chip UI'ları
    private List<GameObject> chipUIList = new List<GameObject>();
    private ChipCollector chipCollector;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        chipCollector = FindFirstObjectByType<ChipCollector>();
        
        if (chipContainer == null)
        {
            chipContainer = transform.Find("ChipContainer");
        }
        
        if (scrollRect == null)
        {
            scrollRect = GetComponent<ScrollRect>();
        }
    }
    
    private void Start()
    {
        UpdateInventoryDisplay();
    }
    
    private void OnEnable()
    {
        // Envanter açıldığında güncelle
        UpdateInventoryDisplay();
    }
    
    #endregion
    
    #region Inventory Display
    
    /// <summary>
    /// Envanter görünümünü güncelle
    /// </summary>
    public void UpdateInventoryDisplay()
    {
        if (chipCollector == null) return;
        
        // Mevcut chip UI'ları temizle
        ClearChipUIs();
        
        // Toplanan chipleri göster
        List<ChipData> collectedChips = chipCollector.GetCollectedChips();
        
        foreach (ChipData chipData in collectedChips)
        {
            CreateChipUI(chipData);
        }
        
        Debug.Log($"🔧 Inventory updated: {collectedChips.Count} chips displayed");
    }
    
    private void ClearChipUIs()
    {
        foreach (GameObject chipUI in chipUIList)
        {
            if (chipUI != null)
                DestroyImmediate(chipUI);
        }
        chipUIList.Clear();
    }
    
    private void CreateChipUI(ChipData chipData)
    {
        if (chipUIPrefab == null || chipContainer == null) return;
        
        GameObject chipUIObj = Instantiate(chipUIPrefab, chipContainer);
        ChipUI chipUI = chipUIObj.GetComponent<ChipUI>();
        
        if (chipUI == null)
        {
            chipUI = chipUIObj.AddComponent<ChipUI>();
        }
        
        chipUI.SetChipData(chipData);
        chipUIList.Add(chipUIObj);
        
        Debug.Log($"🔧 Chip UI created: {chipData.chipName}");
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Envanteri yenile
    /// </summary>
    public void RefreshInventory()
    {
        UpdateInventoryDisplay();
    }
    
    /// <summary>
    /// Chip slot'larını al
    /// </summary>
    public ChipSlotUI[] GetChipSlots()
    {
        return chipSlots;
    }
    
    #endregion
}