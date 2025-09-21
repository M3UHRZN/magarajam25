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
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip inventoryOpenSound;
    [SerializeField] private AudioClip inventoryCloseSound;
    
    private bool isInventoryOpen = false;
    private RobotManager robotManager;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // RobotManager'ı bul
        robotManager = FindFirstObjectByType<RobotManager>();
        
        // AudioSource'u bul
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                // Player'ın AudioSource'unu kullan
                PlayerController playerController = FindFirstObjectByType<PlayerController>();
                if (playerController != null)
                {
                    audioSource = playerController.GetComponent<AudioSource>();
                }
            }
        }
        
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
            // Focus mode artık yok, bu kontrol kaldırıldı
            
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
            
            // Açılış sesi çal
            PlayInventorySound(inventoryOpenSound);
            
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
            
            // Kapanış sesi çal
            PlayInventorySound(inventoryCloseSound);
            
            Debug.Log("🔧 Inventory closed - Game resumed");
        }
    }
    
    #endregion
    
    #region Audio
    
    /// <summary>
    /// Envanter sesini çal
    /// </summary>
    private void PlayInventorySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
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
        // Focus mode artık yok, bu kontrol kaldırıldı
        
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
