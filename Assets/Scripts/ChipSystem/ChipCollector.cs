using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Chip toplama sistemi - Chip'leri yerde toplar
/// </summary>
public class ChipCollector : MonoBehaviour
{
    [Header("Chip Collection")]
    [SerializeField] private float collectionRange = 2f;
    [SerializeField] private LayerMask chipLayer = 1;
    
    [Header("Visual Feedback")]
    [SerializeField] private GameObject collectionEffect;
    [SerializeField] private AudioClip collectionSound;
    
    [Header("Collected Chips")]
    [SerializeField] private List<ChipData> collectedChips = new List<ChipData>();
    
    // Components
    private ChipSystem chipSystem;
    private AudioSource audioSource;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        chipSystem = FindFirstObjectByType<ChipSystem>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    private void Update()
    {
        // E tuşuna basıldığında chip topla
        if (Input.GetKeyDown(KeyCode.E))
        {
            CollectNearbyChips();
        }
    }
    
    #endregion
    
    #region Chip Collection
    
    private void CollectNearbyChips()
    {
        // Yakındaki chip'leri bul
        Collider2D[] nearbyChips = Physics2D.OverlapCircleAll(transform.position, collectionRange, chipLayer);
        
        foreach (Collider2D chipCollider in nearbyChips)
        {
            ChipPickup chipPickup = chipCollider.GetComponent<ChipPickup>();
            if (chipPickup != null && chipPickup.CanCollect())
            {
                CollectChip(chipPickup);
            }
        }
    }
    
    private void CollectChip(ChipPickup chipPickup)
    {
        if (chipSystem == null)
        {
            Debug.LogError("ChipSystem not found!");
            return;
        }
        
        ChipData chipData = chipPickup.GetChipData();
        
        // Chip'i topla
        bool collected = chipSystem.CollectChip(chipData);
        
        if (collected)
        {
            // Local listeye de ekle
            if (!collectedChips.Contains(chipData))
            {
                collectedChips.Add(chipData);
                Debug.Log($"🔧 Chip added to collector: {chipData.chipName}");
            }
            
            // Görsel efekt
            if (collectionEffect != null)
            {
                Instantiate(collectionEffect, chipPickup.transform.position, Quaternion.identity);
            }
            
            // Ses efekti
            if (collectionSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(collectionSound);
            }
            
            // Pickup'ı destroy et
            Destroy(chipPickup.gameObject);
            
            Debug.Log($"🔧 Chip collected: {chipData.chipName}");
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Toplanan chipleri al
    /// </summary>
    public List<ChipData> GetCollectedChips()
    {
        return new List<ChipData>(collectedChips);
    }
    
    /// <summary>
    /// Toplanan chip sayısı
    /// </summary>
    public int GetCollectedChipCount()
    {
        return collectedChips.Count;
    }
    
    /// <summary>
    /// Belirli bir chip toplanmış mı?
    /// </summary>
    public bool HasChip(ChipData chipData)
    {
        return collectedChips.Contains(chipData);
    }
    
    /// <summary>
    /// Chip'i envanterden kaldır
    /// </summary>
    public void RemoveChipFromInventory(ChipData chipData)
    {
        if (collectedChips.Contains(chipData))
        {
            collectedChips.Remove(chipData);
            Debug.Log($"🔧 Chip removed from inventory: {chipData.chipName}");
        }
    }
    
    /// <summary>
    /// Chip'i envantere geri ekle
    /// </summary>
    public void AddChipBackToInventory(ChipData chipData)
    {
        if (!collectedChips.Contains(chipData))
        {
            collectedChips.Add(chipData);
            Debug.Log($"🔧 Chip added back to inventory: {chipData.chipName}");
            
            // UI'yi yenile - container'da görünmesi için
            RefreshInventoryUI();
        }
    }
    
    /// <summary>
    /// Inventory UI'yi yenile
    /// </summary>
    private void RefreshInventoryUI()
    {
        // Inventory UI'yi bul ve yenile
        var inventoryUI = FindFirstObjectByType<ChipInventoryUI>();
        if (inventoryUI != null)
        {
            inventoryUI.RefreshInventory();
        }
        
        Debug.Log("🔧 Inventory UI refreshed");
    }
    
    #endregion
    
    #region Visual Debug
    
    private void OnDrawGizmosSelected()
    {
        // Collection range'ini göster
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, collectionRange);
    }
    
    #endregion
}
