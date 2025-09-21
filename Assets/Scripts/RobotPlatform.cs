using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Robot sayısına göre açılan platform sistemi.
/// Belirtilen sayıda robot platform üzerindeyken aktif olur.
/// </summary>
public class RobotPlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    [SerializeField] private int requiredRobotCount = 2;
    [SerializeField] private string robotTag = "Robot";
    
    [Header("Platform Objects")]
    [SerializeField] private GameObject platformObject; // Açılıp kapanacak platform
    [SerializeField] private Collider2D platformTrigger; // Robot algılama alanı
    [SerializeField] private TextMeshPro countText; // "0 / 2" gösterecek text (3D TextMeshPro)
    [SerializeField] private SpriteRenderer platformSprite; // Ana platform sprite'ı
    [SerializeField] private Sprite noRobotSprite; // Robot yokken yeşil sprite
    [SerializeField] private Sprite enoughRobotSprite; // Yeterli robot varken kırmızı sprite
    
    // Platform durumu
    private bool isPlatformActive = false;
    private List<Robot> robotsOnPlatform = new List<Robot>();
    
    // Events
    public System.Action<bool> OnPlatformStateChanged;
    public System.Action<int> OnRobotCountChanged;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Platform trigger'ı otomatik ayarla
        if (platformTrigger == null)
        {
            platformTrigger = GetComponent<Collider2D>();
            if (platformTrigger == null)
            {
                // BoxCollider2D ekle
                platformTrigger = gameObject.AddComponent<BoxCollider2D>();
                platformTrigger.isTrigger = true;
                Debug.Log($"🔧 Platform trigger created: {platformTrigger.name}, IsTrigger: {platformTrigger.isTrigger}");
            }
        }
        
        // Trigger'ın doğru ayarlandığından emin ol
        if (platformTrigger != null)
        {
            platformTrigger.isTrigger = true;
            Debug.Log($"🔧 Platform trigger configured: {platformTrigger.name}, IsTrigger: {platformTrigger.isTrigger}, Size: {platformTrigger.bounds.size}");
        }
        
        // Platform object'i ayarla
        if (platformObject == null)
        {
            platformObject = transform.Find("Platform")?.gameObject;
            if (platformObject == null)
            {
                // Alt obje oluştur
                GameObject platform = new GameObject("Platform");
                platform.transform.SetParent(transform);
                platform.transform.localPosition = Vector3.zero;
                platformObject = platform;
            }
        }
        
        // Count text'i ayarla (3D TextMeshPro)
        if (countText == null)
        {
            countText = GetComponentInChildren<TextMeshPro>();
            if (countText == null)
            {
                Debug.LogWarning("TextMeshPro component not found! Please add a 3D TextMeshPro as child object.");
            }
        }
        
        // Başlangıçta platform kapalı
        SetPlatformActive(false);
    }
    
    private void Start()
    {
        UpdateCountDisplay();
        UpdatePlatformSprite(0); // Başlangıçta yeşil sprite göster
    }
    
    private void Update()
    {
        // Robot sayısını kontrol et
        CheckRobotCount();
    }
    
    #endregion
    
    #region Robot Detection
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"🔍 Something entered trigger: {other.name}, Tag: {other.tag}, Layer: {other.gameObject.layer}");
        
        // Robot tag'ini kontrol et
        if (other.CompareTag(robotTag))
        {
            Debug.Log($"✅ Robot tag matched! Looking for Robot component...");
            Robot robot = other.GetComponent<Robot>();
            if (robot != null)
            {
                if (!robotsOnPlatform.Contains(robot))
                {
                    robotsOnPlatform.Add(robot);
                    Debug.Log($"🤖 Robot {robot.GetRobotId()} entered platform. Total: {robotsOnPlatform.Count}");
                    UpdateCountDisplay();
                }
                else
                {
                    Debug.Log($"⚠️ Robot {robot.GetRobotId()} already on platform!");
                }
            }
            else
            {
                Debug.LogError($"❌ No Robot component found on {other.name}!");
            }
        }
        else
        {
            Debug.Log($"❌ Tag mismatch! Expected: {robotTag}, Got: {other.tag}");
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"🔍 Something left trigger: {other.name}, Tag: {other.tag}");
        
        // Robot tag'ini kontrol et
        if (other.CompareTag(robotTag))
        {
            Robot robot = other.GetComponent<Robot>();
            if (robot != null && robotsOnPlatform.Contains(robot))
            {
                robotsOnPlatform.Remove(robot);
                Debug.Log($"🤖 Robot {robot.GetRobotId()} left platform. Total: {robotsOnPlatform.Count}");
                UpdateCountDisplay();
            }
        }
    }
    
    #endregion
    
    #region Platform Logic
    
    private void CheckRobotCount()
    {
        bool shouldBeActive = robotsOnPlatform.Count >= requiredRobotCount;
        
        if (shouldBeActive != isPlatformActive)
        {
            SetPlatformActive(shouldBeActive);
        }
    }
    
    private void SetPlatformActive(bool active)
    {
        isPlatformActive = active;
        
        // Platform object'ini aktif/pasif yap
        if (platformObject != null)
        {
            platformObject.SetActive(active);
        }
        
        
        // Event'i tetikle
        OnPlatformStateChanged?.Invoke(active);
        
        Debug.Log($"Platform {(active ? "ACTIVATED" : "DEACTIVATED")} - Robots: {robotsOnPlatform.Count}/{requiredRobotCount}");
    }
    
    private void UpdateCountDisplay()
    {
        if (countText != null)
        {
            countText.text = $"{robotsOnPlatform.Count} / {requiredRobotCount}";
        }
        
        // Sprite'ı güncelle
        UpdatePlatformSprite(robotsOnPlatform.Count);
        
        OnRobotCountChanged?.Invoke(robotsOnPlatform.Count);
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
                Debug.Log($"🔴 RobotPlatform {name}: Sprite changed to RED (enough robots: {robotCount}/{requiredRobotCount})");
            }
        }
        else
        {
            // Yeterli robot yok - yeşil sprite
            if (noRobotSprite != null)
            {
                platformSprite.sprite = noRobotSprite;
                Debug.Log($"🟢 RobotPlatform {name}: Sprite changed to GREEN (not enough robots: {robotCount}/{requiredRobotCount})");
            }
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Platform aktif mi?
    /// </summary>
    public bool IsPlatformActive => isPlatformActive;
    
    /// <summary>
    /// Platform üzerindeki robot sayısı
    /// </summary>
    public int RobotCountOnPlatform => robotsOnPlatform.Count;
    
    /// <summary>
    /// Gerekli robot sayısı
    /// </summary>
    public int RequiredRobotCount => requiredRobotCount;
    
    /// <summary>
    /// Gerekli robot sayısını değiştir
    /// </summary>
    public void SetRequiredRobotCount(int count)
    {
        requiredRobotCount = count;
        UpdateCountDisplay();
        CheckRobotCount();
    }
    
    /// <summary>
    /// Platform'u manuel olarak aktif/pasif yap
    /// </summary>
    public void SetPlatformActiveManually(bool active)
    {
        SetPlatformActive(active);
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Platform alanını göster
        Gizmos.color = isPlatformActive ? Color.green : Color.red;
        Gizmos.DrawWireCube(transform.position, platformTrigger.bounds.size);
        
        // Robot sayısını göster
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.5f);
    }
    
    #endregion
}
