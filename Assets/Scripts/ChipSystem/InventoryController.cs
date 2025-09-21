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
    private RobotManager robotManager;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // RobotManager'ı bul
        robotManager = FindFirstObjectByType<RobotManager>();
        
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
            // Focus mode aktifse envanter açılamaz
            if (robotManager != null && robotManager.GetFocusModeActive())
            {
                Debug.Log("❌ Cannot open inventory - Focus mode is active!");
                return;
            }
            
            OpenInventory();
        }
    }
    
    private void OpenInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(true);
            isInventoryOpen = true;
            
            // Oyunu dondur
            Time.timeScale = 0f;
            
            // Envanteri güncelle
            if (chipInventoryUI != null)
            {
                chipInventoryUI.RefreshInventory();
            }
            
            Debug.Log("🔧 Inventory opened - Game paused");
        }
    }
    
    private void CloseInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            isInventoryOpen = false;
            
            // Oyunu devam ettir
            Time.timeScale = 1f;
            
            Debug.Log("🔧 Inventory closed - Game resumed");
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
        // Focus mode aktifse envanter açılamaz
        if (robotManager != null && robotManager.GetFocusModeActive())
        {
            Debug.Log("❌ Cannot open inventory programmatically - Focus mode is active!");
            return;
        }
        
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
