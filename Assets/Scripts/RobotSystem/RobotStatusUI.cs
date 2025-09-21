using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Robot durumu için sprite sistemi
/// 3 farklı durum: Robot Yok, Robot Var (Sahada Değil), Robot Sahada
/// </summary>
public class RobotStatusUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image robotStatusImage;
    [SerializeField] private TextMeshProUGUI robotCountText;
    [SerializeField] private GameObject robotStatusPanel;
    
    [Header("Robot Status Sprites")]
    [SerializeField] private Sprite robotNoneSprite;           // Robot Yok
    [SerializeField] private Sprite robotCollectedSprite;      // Robot Var (Sahada Değil)
    [SerializeField] private Sprite robotDeployedSprite;       // Robot Sahada
    
    [Header("Settings")]
    [SerializeField] private bool showRobotCount = true;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightColor = Color.yellow;
    
    // Robot Manager referansı
    private RobotManager robotManager;
    private int lastRobotCount = 0;
    private int lastDeployedCount = 0;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // RobotManager'ı bul
        robotManager = FindFirstObjectByType<RobotManager>();
        
        // Event'leri bağla
        if (robotManager != null)
        {
            robotManager.OnRobotCountChanged += OnRobotCountChanged;
            robotManager.OnFocusModeChanged += OnFocusModeChanged;
        }
        
        // UI referanslarını otomatik bul
        if (robotStatusImage == null)
            robotStatusImage = GetComponent<Image>();
        
        if (robotCountText == null)
            robotCountText = GetComponentInChildren<TextMeshProUGUI>();
        
        if (robotStatusPanel == null)
            robotStatusPanel = gameObject;
        
        // İlk güncelleme
        UpdateRobotStatus();
    }
    
    private void OnDestroy()
    {
        // Event'leri temizle
        if (robotManager != null)
        {
            robotManager.OnRobotCountChanged -= OnRobotCountChanged;
            robotManager.OnFocusModeChanged -= OnFocusModeChanged;
        }
    }
    
    private void Update()
    {
        // Robot durumlarını sürekli kontrol et
        UpdateRobotStatus();
    }
    
    #endregion
    
    #region Event Handlers
    
    private void OnRobotCountChanged(int newCount)
    {
        UpdateRobotStatus();
    }
    
    private void OnFocusModeChanged(bool focusActive)
    {
        UpdateRobotStatus();
    }
    
    #endregion
    
    #region Robot Status Updates
    
    private void UpdateRobotStatus()
    {
        if (robotManager == null) return;
        
        int totalRobots = robotManager.GetTotalCollectedRobotCount();
        int deployedRobots = robotManager.GetDeployedRobotCount();
        
        // Durum değişmediyse güncelleme yapma
        if (totalRobots == lastRobotCount && deployedRobots == lastDeployedCount)
            return;
        
        lastRobotCount = totalRobots;
        lastDeployedCount = deployedRobots;
        
        // Sprite'ı güncelle
        UpdateRobotSprite(totalRobots, deployedRobots);
        
        // Text'i güncelle
        UpdateRobotCountText(totalRobots, deployedRobots);
        
        // Highlight durumunu güncelle
        UpdateHighlight();
    }
    
    private void UpdateRobotSprite(int totalRobots, int deployedRobots)
    {
        if (robotStatusImage == null) return;
        
        Sprite targetSprite = GetRobotStatusSprite(totalRobots, deployedRobots);
        robotStatusImage.sprite = targetSprite;
    }
    
    private Sprite GetRobotStatusSprite(int totalRobots, int deployedRobots)
    {
        if (totalRobots == 0)
        {
            // Robot Yok
            return robotNoneSprite;
        }
        else if (deployedRobots > 0)
        {
            // Robot Sahada
            return robotDeployedSprite;
        }
        else
        {
            // Robot Var (Sahada Değil)
            return robotCollectedSprite;
        }
    }
    
    private void UpdateRobotCountText(int totalRobots, int deployedRobots)
    {
        if (robotCountText == null || !showRobotCount) return;
        
        if (totalRobots == 0)
        {
            robotCountText.text = "";
        }
        else
        {
            robotCountText.text = $"{totalRobots}";
            
            // Deployed robot sayısını da göster
            if (deployedRobots > 0)
            {
                robotCountText.text += $"\n({deployedRobots} sahada)";
            }
        }
    }
    
    private void UpdateHighlight()
    {
        if (robotManager == null || robotStatusImage == null) return;
        
        // Focus mode aktifse highlight göster
        bool focusActive = robotManager.GetFocusModeActive();
        robotStatusImage.color = focusActive ? highlightColor : normalColor;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Robot durumu sprite'ını manuel olarak ayarla
    /// </summary>
    public void SetRobotStatusSprite(RobotStatusType statusType)
    {
        if (robotStatusImage == null) return;
        
        Sprite targetSprite = statusType switch
        {
            RobotStatusType.None => robotNoneSprite,
            RobotStatusType.Collected => robotCollectedSprite,
            RobotStatusType.Deployed => robotDeployedSprite,
            _ => robotNoneSprite
        };
        
        robotStatusImage.sprite = targetSprite;
    }
    
    /// <summary>
    /// Robot sayısını manuel olarak ayarla
    /// </summary>
    public void SetRobotCount(int totalRobots, int deployedRobots = 0)
    {
        UpdateRobotSprite(totalRobots, deployedRobots);
        UpdateRobotCountText(totalRobots, deployedRobots);
    }
    
    #endregion
}
