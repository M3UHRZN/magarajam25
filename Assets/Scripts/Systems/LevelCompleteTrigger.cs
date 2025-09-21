using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Seviye tamamlama trigger'ı - Player bu alana girdiğinde seviye tamamlanır
/// Bir sonraki seviyeyi yükler ve save sistemini günceller
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelCompleteTrigger : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int currentLevelIndex = 1; // Mevcut seviye numarası (1'den başlar)
    [SerializeField] private string nextLevelSceneName = ""; // Sonraki seviye sahne adı
    [SerializeField] private bool useAutoNextLevel = true; // Otomatik sonraki seviye yükleme
    
    [Header("Trigger Settings")]
    [SerializeField] private LayerMask playerLayerMask = 1;
    [SerializeField] private bool requireAllRobots = false; // Tüm robotların da gelmesini iste
    [SerializeField] private int requiredRobotCount = 0; // Gerekli robot sayısı
    
    [Header("UI Settings")]
    [SerializeField] private bool showCompletionUI = true;
    [SerializeField] private bool showLoadingUI = true; // LoadingUI göster
    [SerializeField] private GameObject loadingCanvas; // Loading canvas referansı
    [SerializeField] private float delayBeforeNextLevel = 5f; // Sonraki seviyeye geçmeden önce bekleme süresi
    
    [Header("Debug")]
    [SerializeField] private bool showDebug = true;
    [SerializeField] private bool showTriggerArea = true;
    
    // Components
    private Collider2D triggerCollider;
    private RobotManager robotManager;
    
    // State
    private bool hasTriggered = false;
    private bool isPlayerInTrigger = false;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupTrigger();
    }
    
    private void Start()
    {
        // RobotManager'ı bul
        robotManager = FindFirstObjectByType<RobotManager>();
        
        // Eğer otomatik sonraki seviye kullanılıyorsa, sahne adını otomatik belirle
        if (useAutoNextLevel && string.IsNullOrEmpty(nextLevelSceneName))
        {
            SetNextLevelAutomatically();
        }
        
        Debug.Log($"🎯 LevelCompleteTrigger {name} initialized - Level: {currentLevelIndex}, Next: {nextLevelSceneName}");
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        
        if (IsPlayer(other))
        {
            isPlayerInTrigger = true;
            CheckLevelCompletion();
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            isPlayerInTrigger = false;
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupTrigger()
    {
        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
        else
        {
            Debug.LogError($"❌ LevelCompleteTrigger {name}: No Collider2D found!");
        }
    }
    
    private void SetNextLevelAutomatically()
    {
        // PlayPanelController'dan seviye listesini al
        var playPanel = FindFirstObjectByType<PlayPanelController>();
        if (playPanel != null)
        {
            // Reflection ile levelSceneNames dizisini al
            var field = typeof(PlayPanelController).GetField("levelSceneNames", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (field != null)
            {
                string[] levelScenes = field.GetValue(playPanel) as string[];
                if (levelScenes != null && currentLevelIndex <= levelScenes.Length)
                {
                    nextLevelSceneName = levelScenes[currentLevelIndex]; // currentLevelIndex bir sonraki seviye
                    Debug.Log($"🎯 Auto-set next level: {nextLevelSceneName}");
                }
            }
        }
    }
    
    #endregion
    
    #region Level Completion Logic
    
    private void CheckLevelCompletion()
    {
        if (hasTriggered) return;
        
        // Robot sayısı kontrolü
        if (requireAllRobots && robotManager != null)
        {
            int currentRobotCount = robotManager.GetDeployedRobotCount();
            if (currentRobotCount < requiredRobotCount)
            {
                if (showDebug)
                {
                    Debug.Log($"🎯 Level completion blocked - Need {requiredRobotCount} robots, have {currentRobotCount}");
                }
                return;
            }
        }
        
        // Seviyeyi tamamla
        CompleteLevel();
    }
    
    private void CompleteLevel()
    {
        if (hasTriggered) return;
        
        hasTriggered = true;
        
        if (showDebug)
        {
            Debug.Log($"🎯 Level {currentLevelIndex} completed!");
        }
        
        // Save sistemini güncelle
        int nextLevelIndex = currentLevelIndex + 1;
        SaveManager.SetHighestUnlockedLevel(nextLevelIndex);
        
        // UI göster (eğer aktifse)
        if (showCompletionUI)
        {
            ShowCompletionUI();
        }
        
        // Sonraki seviyeye geç
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            Invoke(nameof(LoadNextLevel), delayBeforeNextLevel);
        }
        else
        {
            Debug.LogWarning($"🎯 No next level scene set for level {currentLevelIndex}");
        }
    }
    
    private void ShowCompletionUI()
    {
        if (showLoadingUI)
        {
            // LoadingUI.Instance kullan
            if (LoadingUI.Instance != null)
            {
                LoadingUI.Instance.ShowLoading($"Seviye {currentLevelIndex} Tamamlandı!");
            }
            // Fallback: Canvas referansı varsa onu kullan
            else if (loadingCanvas != null)
            {
                loadingCanvas.SetActive(true);
            }
        }
        
        if (showCompletionUI)
        {
            Debug.Log($"🎉 Seviye {currentLevelIndex} Tamamlandı! Sonraki seviyeye geçiliyor...");
        }
    }
    
    private void LoadNextLevel()
    {
        if (showDebug)
        {
            Debug.Log($"🎯 Loading next level: {nextLevelSceneName}");
        }
        
        // LoadingUI'yi gizle
        if (showLoadingUI)
        {
            if (LoadingUI.Instance != null)
            {
                LoadingUI.Instance.HideLoading();
            }
            // Fallback: Canvas referansı varsa onu kullan
            else if (loadingCanvas != null)
            {
                loadingCanvas.SetActive(false);
            }
        }
        
        // Seviye müziği başlat (eğer MusicLibrary varsa)
        if (MusicLibrary.Instance != null)
        {
            // Sahne adına göre seviye müziği seç
            if (nextLevelSceneName.Contains("Level1") || nextLevelSceneName.Contains("Seviye1"))
            {
                MusicLibrary.Instance.PlayLevelMusic(0);
            }
            else if (nextLevelSceneName.Contains("Level2") || nextLevelSceneName.Contains("Seviye2"))
            {
                MusicLibrary.Instance.PlayLevelMusic(1);
            }
            else if (nextLevelSceneName.Contains("Level3") || nextLevelSceneName.Contains("Seviye3"))
            {
                MusicLibrary.Instance.PlayLevelMusic(2);
            }
            else
            {
                MusicLibrary.Instance.PlayLevelMusic(0);
            }
            
            if (showDebug)
            {
                Debug.Log($"🎵 Müzik durumu: {MusicLibrary.Instance.GetCurrentMusicTypeDetailed()}");
            }
        }
        
        // Sahneyi yükle
        SceneManager.LoadScene(nextLevelSceneName);
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Manuel olarak seviyeyi tamamla
    /// </summary>
    [ContextMenu("Complete Level")]
    public void ManualCompleteLevel()
    {
        if (!hasTriggered)
        {
            CompleteLevel();
        }
    }
    
    /// <summary>
    /// Seviye ayarlarını güncelle
    /// </summary>
    public void SetLevelSettings(int levelIndex, string nextSceneName)
    {
        currentLevelIndex = levelIndex;
        nextLevelSceneName = nextSceneName;
    }
    
    /// <summary>
    /// Robot gereksinimlerini ayarla
    /// </summary>
    public void SetRobotRequirements(bool requireAll, int requiredCount)
    {
        requireAllRobots = requireAll;
        requiredRobotCount = requiredCount;
    }
    
    #endregion
    
    #region Utility
    
    private bool IsPlayer(Collider2D other)
    {
        // Layer kontrolü
        if ((playerLayerMask.value & (1 << other.gameObject.layer)) == 0)
        {
            return false;
        }
        
        // PlayerController kontrolü
        if (other.GetComponent<PlayerController>() != null)
        {
            return true;
        }
        
        return false;
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (showTriggerArea && triggerCollider != null)
        {
            Gizmos.color = hasTriggered ? Color.red : Color.green;
            
            if (triggerCollider is BoxCollider2D boxCollider)
            {
                Gizmos.DrawWireCube(transform.position + (Vector3)boxCollider.offset, boxCollider.size);
            }
            else if (triggerCollider is CircleCollider2D circleCollider)
            {
                Gizmos.DrawWireSphere(transform.position + (Vector3)circleCollider.offset, circleCollider.radius);
            }
        }
    }
    
    #endregion
}
