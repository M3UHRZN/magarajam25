using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Robot Panel Controller - Mevcut UI yapısına göre düzenlenmiş
/// RobotPanel -> Text -> Horizontal Layout Group -> 6 Image
/// </summary>
public class RobotPanelController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI robotCountText;
    [SerializeField] private HorizontalLayoutGroup robotLayoutGroup;
    [SerializeField] private Image[] robotImages = new Image[6]; // 6 adet robot image
    
    [Header("Robot Sprites")]
    [SerializeField] private Sprite robotNoneSprite;           // Robot Yok
    [SerializeField] private Sprite robotCollectedSprite;      // Robot Var (Sahada Değil)
    [SerializeField] private Sprite robotDeployedSprite;       // Robot Sahada
    
    [Header("Settings")]
    [SerializeField] private bool showRobotCount = true;
    [SerializeField] private string countTextFormat = "Robots: {0}";
    [SerializeField] private string deployedTextFormat = "Deployed: {0}";
    
    // Robot Manager referansı
    private RobotManager robotManager;
    private int lastTotalRobots = 0;
    private int lastDeployedRobots = 0;
    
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
        FindUIReferences();
        
        // Robot image'larına RobotUI script'lerini ekle
        SetupRobotImages();
        
        // İlk güncelleme
        UpdateRobotPanel();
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
        UpdateRobotPanel();
    }
    
    #endregion
    
    #region Setup
    
    private void FindUIReferences()
    {
        // Text referansını bul
        if (robotCountText == null)
            robotCountText = GetComponentInChildren<TextMeshProUGUI>();
        
        // Horizontal Layout Group'u bul
        if (robotLayoutGroup == null)
            robotLayoutGroup = GetComponentInChildren<HorizontalLayoutGroup>();
        
        // Robot image'larını otomatik bul
        if (robotLayoutGroup != null && robotImages[0] == null)
        {
            Image[] allImages = robotLayoutGroup.GetComponentsInChildren<Image>();
            
            // İlk 6 image'ı al (layout group'un kendisi hariç)
            int imageIndex = 0;
            for (int i = 0; i < allImages.Length && imageIndex < 6; i++)
            {
                if (allImages[i].gameObject != robotLayoutGroup.gameObject)
                {
                    robotImages[imageIndex] = allImages[i];
                    imageIndex++;
                }
            }
            
            Debug.Log($"🤖 RobotPanelController: Found {imageIndex} robot images");
        }
    }
    
    private void SetupRobotImages()
    {
        // Her robot image'ına RobotUI script'ini ekle
        for (int i = 0; i < robotImages.Length; i++)
        {
            if (robotImages[i] != null)
            {
                RobotUI robotUI = robotImages[i].GetComponent<RobotUI>();
                if (robotUI == null)
                {
                    robotUI = robotImages[i].gameObject.AddComponent<RobotUI>();
                }
                
                // Robot ID'sini ayarla
                robotUI.SetRobotId(i);
                
                // Sprite'ları ayarla
                robotUI.SetRobotSprites(robotNoneSprite, robotCollectedSprite, robotDeployedSprite);
                
                Debug.Log($"🤖 Robot {i} UI setup complete");
            }
        }
    }
    
    #endregion
    
    #region Event Handlers
    
    private void OnRobotCountChanged(int newCount)
    {
        UpdateRobotPanel();
    }
    
    private void OnFocusModeChanged(bool focusActive)
    {
        UpdateRobotPanel();
    }
    
    #endregion
    
    #region Robot Panel Updates
    
    private void UpdateRobotPanel()
    {
        if (robotManager == null) return;
        
        int totalRobots = robotManager.GetTotalCollectedRobotCount();
        int deployedRobots = robotManager.GetDeployedRobotCount();
        
        // Durum değişmediyse güncelleme yapma
        if (totalRobots == lastTotalRobots && deployedRobots == lastDeployedRobots)
            return;
        
        lastTotalRobots = totalRobots;
        lastDeployedRobots = deployedRobots;
        
        // Text'i güncelle
        UpdateRobotCountText(totalRobots, deployedRobots);
        
        // Robot image'larını güncelle
        UpdateRobotImages(totalRobots, deployedRobots);
    }
    
    private void UpdateRobotCountText(int totalRobots, int deployedRobots)
    {
        if (robotCountText == null || !showRobotCount) return;
        
        if (totalRobots == 0)
        {
            robotCountText.text = "Robots: 0";
        }
        else
        {
            robotCountText.text = string.Format(countTextFormat, totalRobots);
            
            // Deployed robot sayısını da göster
            if (deployedRobots > 0)
            {
                robotCountText.text += $"\n{string.Format(deployedTextFormat, deployedRobots)}";
            }
        }
    }
    
    private void UpdateRobotImages(int totalRobots, int deployedRobots)
    {
        for (int i = 0; i < robotImages.Length; i++)
        {
            if (robotImages[i] != null)
            {
                RobotStatusType status = GetRobotStatus(i, totalRobots, deployedRobots);
                Sprite targetSprite = GetRobotSprite(status);
                robotImages[i].sprite = targetSprite;
                
                // Focus mode highlight
                bool focusActive = robotManager.GetFocusModeActive();
                robotImages[i].color = focusActive ? Color.yellow : Color.white;
            }
        }
    }
    
    private RobotStatusType GetRobotStatus(int robotIndex, int totalRobots, int deployedRobots)
    {
        if (robotIndex >= totalRobots)
        {
            return RobotStatusType.None; // Robot henüz toplanmamış
        }
        else if (robotIndex < deployedRobots)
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
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Robot sprite'larını ayarla
    /// </summary>
    public void SetRobotSprites(Sprite none, Sprite collected, Sprite deployed)
    {
        robotNoneSprite = none;
        robotCollectedSprite = collected;
        robotDeployedSprite = deployed;
        
        // Tüm robot image'larını güncelle
        UpdateRobotImages(lastTotalRobots, lastDeployedRobots);
    }
    
    /// <summary>
    /// Text formatını ayarla
    /// </summary>
    public void SetTextFormat(string countFormat, string deployedFormat)
    {
        countTextFormat = countFormat;
        deployedTextFormat = deployedFormat;
    }
    
    /// <summary>
    /// Robot count text'ini göster/gizle
    /// </summary>
    public void SetShowRobotCount(bool show)
    {
        showRobotCount = show;
        if (robotCountText != null)
            robotCountText.gameObject.SetActive(show);
    }
    
    #endregion
}
