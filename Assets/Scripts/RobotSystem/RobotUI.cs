using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Robot UI component'i - tek bir robot için sprite gösterimi
/// </summary>
public class RobotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image robotImage;
    [SerializeField] private TextMeshProUGUI robotIdText;
    
    [Header("Robot Sprites")]
    [SerializeField] private Sprite robotNoneSprite;           // Robot Yok
    [SerializeField] private Sprite robotCollectedSprite;      // Robot Var (Sahada Değil)
    [SerializeField] private Sprite robotDeployedSprite;       // Robot Sahada
    
    [Header("Settings")]
    [SerializeField] private int robotId = 0;
    [SerializeField] private bool showRobotId = true;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightColor = Color.yellow;
    
    // Robot Manager referansı
    private RobotManager robotManager;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // RobotManager'ı bul
        robotManager = FindFirstObjectByType<RobotManager>();
        
        // UI referanslarını otomatik bul
        if (robotImage == null)
            robotImage = GetComponent<Image>();
        
        if (robotIdText == null)
            robotIdText = GetComponentInChildren<TextMeshProUGUI>();
        
        // Robot ID'sini göster
        if (robotIdText != null && showRobotId)
        {
            robotIdText.text = robotId.ToString();
        }
        
        // İlk güncelleme
        UpdateRobotStatus();
    }
    
    private void Update()
    {
        // Robot durumunu sürekli kontrol et
        UpdateRobotStatus();
    }
    
    #endregion
    
    #region Robot Status Updates
    
    private void UpdateRobotStatus()
    {
        if (robotManager == null || robotImage == null) return;
        
        // Bu robot ID'sine sahip robot'un durumunu kontrol et
        RobotStatusType status = GetRobotStatus(robotId);
        
        // Sprite'ı güncelle
        Sprite targetSprite = GetRobotSprite(status);
        robotImage.sprite = targetSprite;
        
        // Renk güncellemesi (focus mode için)
        UpdateColor();
    }
    
    private RobotStatusType GetRobotStatus(int robotId)
    {
        if (robotManager == null) return RobotStatusType.None;
        
        // Robot'un toplanmış olup olmadığını kontrol et
        // Bu basit bir implementasyon - gerçek sistemde robot ID'lerine göre kontrol edilebilir
        int totalRobots = robotManager.GetTotalCollectedRobotCount();
        int deployedRobots = robotManager.GetDeployedRobotCount();
        
        if (robotId >= totalRobots)
        {
            return RobotStatusType.None; // Robot henüz toplanmamış
        }
        else if (robotId < deployedRobots)
        {
            return RobotStatusType.Deployed; // Robot sahada
        }
        else
        {
            return RobotStatusType.Collected; // Robot toplanmış ama sahada değil
        }
    }
    
    private Sprite GetRobotSprite(RobotStatusType status)
    {
        return status switch
        {
            RobotStatusType.None => robotNoneSprite,
            RobotStatusType.Collected => robotCollectedSprite,
            RobotStatusType.Deployed => robotDeployedSprite,
            _ => robotNoneSprite
        };
    }
    
    private void UpdateColor()
    {
        if (robotImage == null || robotManager == null) return;
        
        // Focus mode aktifse highlight göster
        bool focusActive = robotManager.GetFocusModeActive();
        robotImage.color = focusActive ? highlightColor : normalColor;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Robot ID'sini ayarla
    /// </summary>
    public void SetRobotId(int id)
    {
        robotId = id;
        
        if (robotIdText != null && showRobotId)
        {
            robotIdText.text = robotId.ToString();
        }
    }
    
    /// <summary>
    /// Robot durumunu manuel olarak ayarla
    /// </summary>
    public void SetRobotStatus(RobotStatusType status)
    {
        if (robotImage == null) return;
        
        Sprite targetSprite = GetRobotSprite(status);
        robotImage.sprite = targetSprite;
        UpdateColor();
    }
    
    /// <summary>
    /// Robot ID'sini al
    /// </summary>
    public int GetRobotId() => robotId;
    
    /// <summary>
    /// Robot sprite'larını ayarla
    /// </summary>
    public void SetRobotSprites(Sprite none, Sprite collected, Sprite deployed)
    {
        robotNoneSprite = none;
        robotCollectedSprite = collected;
        robotDeployedSprite = deployed;
        
        // Mevcut durumu güncelle
        UpdateRobotStatus();
    }
    
    #endregion
}
