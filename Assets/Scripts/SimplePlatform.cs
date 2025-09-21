using UnityEngine;
using TMPro;

/// <summary>
/// Basit Platform - Robot sayısına göre çalışan platform sistemi
/// Belirli sayıda robot üstüne çıkarsa target platform kapanır
/// Sadece SetActive true/false yapar
/// </summary>
public class SimplePlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    [SerializeField] private int requiredRobotCount = 1;
    
    [Header("Platform Components")]
    [SerializeField] private GameObject targetPlatform; // SetActive yapılacak platform objesi
    [SerializeField] private SpriteRenderer platformSprite; // Ana platform sprite'ı
    [SerializeField] private Sprite noRobotSprite; // Robot yokken yeşil sprite
    [SerializeField] private Sprite enoughRobotSprite; // Yeterli robot varken kırmızı sprite
    [SerializeField] private TextMeshPro robotCountText; // Robot sayısı yazısı (opsiyonel)
    
    [Header("Detection")]
    [SerializeField] private float detectionRange = 3f;
    [SerializeField] private LayerMask robotLayerMask = 1;
    
    // Platform durumu
    private bool isOpen = false;
    private int currentRobotCount = 0;
    
    // Events
    public System.Action<bool> OnPlatformStateChanged;
    public System.Action<int> OnRobotCountChanged;
    
    private void Start()
    {
        // Robot sayısı yazısını göster (her daim açık)
        if (robotCountText != null)
        {
            robotCountText.gameObject.SetActive(true);
            UpdateRobotCountDisplay(0);
        }
        
        // Target platform'ı başlangıçta AÇIK yap
        if (targetPlatform != null)
        {
            targetPlatform.SetActive(true);
            isOpen = true; // Platform açık olarak işaretle
        }
        
        // Başlangıçta yeşil sprite göster (robot yok)
        UpdatePlatformSprite(0);
        
        Debug.Log($"🏗️ SimplePlatform initialized - Required Robots: {requiredRobotCount}, Platform: OPEN");
    }
    
    private void Update()
    {
        // Robot sayısını kontrol et
        CheckForRobots();
    }
    
    /// <summary>
    /// Platform ayarlarını günceller
    /// </summary>
    public void SetSettings(int requiredRobots)
    {
        requiredRobotCount = requiredRobots;
        
        Debug.Log($"🏗️ Platform {name}: Settings updated - Required: {requiredRobots}");
    }
    
    /// <summary>
    /// Platform yakınındaki robotları kontrol et
    /// </summary>
    private void CheckForRobots()
    {
        // Platform etrafında robot ara
        Vector3 checkPosition = transform.position;
        var nearbyRobots = Physics2D.OverlapCircleAll(checkPosition, detectionRange, robotLayerMask);
        
        int robotCount = 0;
        
        foreach (var collider in nearbyRobots)
        {
            Robot robot = collider.GetComponent<Robot>();
            if (robot != null && robot.IsDeployed())
            {
                robotCount++;
            }
        }
        
        // Robot sayısı değişti mi kontrol et
        if (robotCount != currentRobotCount)
        {
            currentRobotCount = robotCount;
            OnRobotCountChanged?.Invoke(robotCount);
            UpdateRobotCountDisplay(robotCount);
            UpdatePlatformSprite(robotCount); // Sprite'ı güncelle
            
            // Ters mantık: Robot sayısı yeterli değilse platform'u kapat
            if (robotCount >= requiredRobotCount && isOpen)
            {
                ClosePlatform(); // Robot var, platform'u kapat
            }
            else if (robotCount < requiredRobotCount && !isOpen)
            {
                OpenPlatform(); // Robot yok, platform'u aç
            }
        }
    }
    
    /// <summary>
    /// Platform'u aç (SetActive true) - Robot YOKKEN
    /// </summary>
    private void OpenPlatform()
    {
        if (isOpen) return;
        
        isOpen = true;
        
        // Target platform'ı aktif yap
        if (targetPlatform != null)
        {
            targetPlatform.SetActive(true);
            Debug.Log($"🚪 Platform {name} opened! (No robots detected: {currentRobotCount}/{requiredRobotCount})");
        }
        
        OnPlatformStateChanged?.Invoke(true);
    }
    
    /// <summary>
    /// Platform'u kapat (SetActive false) - Robot VARIKEN
    /// </summary>
    private void ClosePlatform()
    {
        if (!isOpen) return;
        
        isOpen = false;
        
        // Target platform'ı pasif yap
        if (targetPlatform != null)
        {
            targetPlatform.SetActive(false);
            Debug.Log($"🚪 Platform {name} closed! (Robots detected: {currentRobotCount}/{requiredRobotCount})");
        }
        
        OnPlatformStateChanged?.Invoke(false);
    }
    
    /// <summary>
    /// Robot sayısı yazısını güncelle
    /// </summary>
    private void UpdateRobotCountDisplay(int currentCount)
    {
        if (robotCountText != null)
        {
            robotCountText.text = $"{currentCount}/{requiredRobotCount}";
        }
    }
    
    /// <summary>
    /// Platform sprite'ını robot sayısına göre güncelle
    /// </summary>
    private void UpdatePlatformSprite(int robotCount)
    {
        if (platformSprite == null) return;
        
        if (robotCount >= requiredRobotCount)
        {
            // Yeterli robot var - kırmızı sprite
            if (enoughRobotSprite != null)
            {
                platformSprite.sprite = enoughRobotSprite;
                Debug.Log($"🔴 Platform {name}: Sprite changed to RED (enough robots: {robotCount}/{requiredRobotCount})");
            }
        }
        else
        {
            // Yeterli robot yok - yeşil sprite
            if (noRobotSprite != null)
            {
                platformSprite.sprite = noRobotSprite;
                Debug.Log($"🟢 Platform {name}: Sprite changed to GREEN (not enough robots: {robotCount}/{requiredRobotCount})");
            }
        }
    }
    
    /// <summary>
    /// Platform açık mı?
    /// </summary>
    public bool IsOpen() => isOpen;
    
    
    /// <summary>
    /// Platform yakınındaki robot sayısı
    /// </summary>
    public int GetRobotCount() => currentRobotCount;
    
    private void OnDrawGizmosSelected()
    {
        // Detection range'i göster
        Gizmos.color = Color.green;
        Vector3 checkPos = transform.position;
        Gizmos.DrawWireSphere(checkPos, detectionRange);
        
        // Platform durumunu göster
        Gizmos.color = isOpen ? Color.blue : Color.yellow;
        Gizmos.DrawWireCube(transform.position, Vector3.one);
        
        // Target platform'ı göster
        if (targetPlatform != null)
        {
            Gizmos.color = isOpen ? Color.cyan : Color.gray;
            Gizmos.DrawWireCube(targetPlatform.transform.position, Vector3.one * 0.8f);
        }
        
        // Robot sayısını göster
        if (Application.isPlaying)
        {
            Vector3 labelPos = transform.position + Vector3.up * 2f;
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(labelPos, $"{currentRobotCount}/{requiredRobotCount}");
            #endif
        }
    }
}
