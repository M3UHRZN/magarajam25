using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Seviye sonu tetikleyicisi - oyuncu bu alana girdiğinde seviye tamamlanır
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelEndTrigger : MonoBehaviour
{
    [Header("Level Settings")]
    [Tooltip("Bu seviyenin indeksi (1, 2, 3, vs.)")]
    public int currentLevelIndex = 1;
    
    [Tooltip("Sonraki seviyenin sahne adı (boş bırakılırsa ana menüye döner)")]
    public string nextLevelSceneName = "";
    
    [Tooltip("Ana menü sahne adı")]
    public string mainMenuSceneName = "StartMenu";
    
    [Header("Visual Settings")]
    [Tooltip("Tetikleyici görünür mü? (Debug için)")]
    public bool showGizmos = true;
    
    [Tooltip("Tetikleyici rengi")]
    public Color gizmoColor = Color.green;
    
    [Header("Audio")]
    [Tooltip("Seviye tamamlama sesi")]
    public AudioClip levelCompleteSound;
    
    // Components
    private AudioSource audioSource;
    private Collider2D triggerCollider;
    
    // State
    private bool levelCompleted = false;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupComponents();
        SetupCollider();
    }
    
    private void Start()
    {
        // AudioSource ekle
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        triggerCollider = GetComponent<Collider2D>();
    }
    
    private void SetupCollider()
    {
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }
    
    #endregion
    
    #region Trigger Events
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player kontrolü
        if (other.CompareTag("Player") && !levelCompleted)
        {
            PlayerController playerController = other.GetComponent<PlayerController>();
            if (playerController != null)
            {
                CompleteLevel();
            }
        }
    }
    
    #endregion
    
    #region Level Completion
    
    /// <summary>
    /// Seviyeyi tamamla
    /// </summary>
    private void CompleteLevel()
    {
        if (levelCompleted) return;
        
        levelCompleted = true;
        
        // Ses çal
        PlayCompletionSound();
        
        // Player hareketini durdur
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.SetMovementEnabled(false);
        }
        
        // Seviye sonu UI'sini göster
        ShowLevelCompleteUI();
        
        // Kayıt sistemini güncelle
        SaveLevelProgress();
        
        Debug.Log($"🎉 Seviye {currentLevelIndex} tamamlandı!");
    }
    
    private void PlayCompletionSound()
    {
        if (audioSource != null && levelCompleteSound != null)
        {
            audioSource.PlayOneShot(levelCompleteSound);
        }
    }
    
    private void ShowLevelCompleteUI()
    {
        // LevelCompleteUI'yi bul ve göster
        LevelCompleteUI levelCompleteUI = FindFirstObjectByType<LevelCompleteUI>();
        if (levelCompleteUI != null)
        {
            levelCompleteUI.ShowLevelComplete(currentLevelIndex, nextLevelSceneName);
        }
        else
        {
            Debug.LogWarning("LevelCompleteUI bulunamadı! Direkt sonraki seviyeye geçiliyor...");
            // UI yoksa direkt sonraki seviyeye geç
            StartCoroutine(LoadNextLevelAfterDelay(2f));
        }
    }
    
    private void SaveLevelProgress()
    {
        // Seviyeyi tamamlandı olarak işaretle
        SaveManager.SaveLevelProgress(currentLevelIndex);
        
        // Sonraki seviyeyi aç
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            SaveManager.SetHighestUnlockedLevel(currentLevelIndex + 1);
        }
    }
    
    #endregion
    
    #region Scene Loading
    
    private System.Collections.IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadNextLevel();
    }
    
    /// <summary>
    /// Sonraki seviyeye geç
    /// </summary>
    public void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            Debug.Log($"Sonraki seviyeye geçiliyor: {nextLevelSceneName}");
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            Debug.Log("Ana menüye dönülüyor...");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
    
    /// <summary>
    /// Ana menüye dön
    /// </summary>
    public void ReturnToMainMenu()
    {
        Debug.Log("Ana menüye dönülüyor...");
        SceneManager.LoadScene(mainMenuSceneName);
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Gizmos.color = gizmoColor;
        
        // Collider'ın şekline göre gizmo çiz
        if (triggerCollider is BoxCollider2D boxCollider)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(boxCollider.offset, boxCollider.size);
        }
        else if (triggerCollider is CircleCollider2D circleCollider)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireSphere(circleCollider.offset, circleCollider.radius);
        }
        else
        {
            // Varsayılan kutu
            Gizmos.DrawWireCube(transform.position, Vector3.one);
        }
        
        // Seviye bilgisi yazısı
        Gizmos.matrix = Matrix4x4.identity;
        Vector3 labelPos = transform.position + Vector3.up * 2f;
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(labelPos, $"Level End\nLevel {currentLevelIndex}");
        #endif
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Seviye tamamlandı mı?
    /// </summary>
    public bool IsLevelCompleted()
    {
        return levelCompleted;
    }
    
    /// <summary>
    /// Seviye bilgilerini al
    /// </summary>
    public (int levelIndex, string nextScene) GetLevelInfo()
    {
        return (currentLevelIndex, nextLevelSceneName);
    }
    
    #endregion
}
