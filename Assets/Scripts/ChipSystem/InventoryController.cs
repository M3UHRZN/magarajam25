using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Envanter paneli kontrolü - I tuşu ile açar/kapatır
/// </summary>
public class InventoryController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Button closeButton;
    [SerializeField] private ChipInventoryUI chipInventoryUI;
    
    [Header("Settings")]
    [SerializeField] private KeyCode inventoryKey = KeyCode.I;
    
    private bool isInventoryOpen = false;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // Panel'i başlangıçta kapat
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
        
        // Close button event'ini bağla
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseInventory);
        }
    }
    
    private void Update()
    {
        // I tuşuna basıldığında envanteri aç/kapat
        if (Input.GetKeyDown(inventoryKey))
        {
            ToggleInventory();
        }
        
        // ESC tuşu ile kapat
        if (isInventoryOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInventory();
        }
    }
    
    #endregion
    
    #region Inventory Management
    
    private void ToggleInventory()
    {
        if (isInventoryOpen)
        {
            CloseInventory();
        }
        else
        {
            OpenInventory();
        }
    }
    
    private void OpenInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(true);
            isInventoryOpen = true;
            
            // Envanteri güncelle
            if (chipInventoryUI != null)
            {
                chipInventoryUI.RefreshInventory();
            }
            
            Debug.Log("🔧 Inventory opened");
        }
    }
    
    private void CloseInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            isInventoryOpen = false;
            Debug.Log("🔧 Inventory closed");
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Envanter açık mı?
    /// </summary>
    public bool IsInventoryOpen => isInventoryOpen;
    
    /// <summary>
    /// Envanteri programatik olarak aç
    /// </summary>
    public void OpenInventoryProgrammatically()
    {
        OpenInventory();
    }
    
    /// <summary>
    /// Envanteri programatik olarak kapat
    /// </summary>
    public void CloseInventoryProgrammatically()
    {
        CloseInventory();
    }
    
    #endregion
}
