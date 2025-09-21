using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Pause panel kontrolü - ESC tuşu ile açar/kapatır
/// Ana menüye dönüş, restart ve çıkış butonları içerir
/// </summary>
public class PausePanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    
    [Header("Settings")]
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
    [SerializeField] private string mainMenuSceneName = "StartMenu";
    
    private bool isPaused = false;
    private PlayerController playerController;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        // PlayerController'ı bul
        playerController = FindFirstObjectByType<PlayerController>();
        
        // Panel'i başlangıçta kapat
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        
        // Button event'lerini bağla
        SetupButtons();
    }
    
    private void Update()
    {
        // ESC tuşuna basıldığında pause panel'i aç/kapat
        if (Input.GetKeyDown(pauseKey))
        {
            TogglePause();
        }
    }
    
    #endregion
    
    #region Button Setup
    
    private void SetupButtons()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGameInternal);
            
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
            
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
            
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }
    
    #endregion
    
    #region Pause Management
    
    public void TogglePause()
    {
        Debug.Log($"🔄 TogglePause called - Current state: {(isPaused ? "Paused" : "Not Paused")}");
        
        if (isPaused)
        {
            Debug.Log("▶️ Resuming game...");
            ResumeGameInternal();
        }
        else
        {
            Debug.Log("⏸️ Pausing game...");
            PauseGame();
        }
    }
    
    private void PauseGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            isPaused = true;
            
            // Oyunu dondur
            Time.timeScale = 0f;
            
            // Player hareketini durdur
            if (playerController != null)
            {
                playerController.SetMovementEnabled(false);
            }
            
            Debug.Log("⏸️ Game paused");
        }
    }
    
    private void ResumeGameInternal()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            isPaused = false;
            
            // Oyunu devam ettir
            Time.timeScale = 1f;
            
            // Player hareketini tekrar etkinleştir
            if (playerController != null)
            {
                playerController.SetMovementEnabled(true);
            }
            
            Debug.Log("▶️ Game resumed");
        }
    }
    
    #endregion
    
    #region Button Actions
    
    /// <summary>
    /// Oyunu devam ettir (public interface)
    /// </summary>
    public void ResumeGame()
    {
        ResumeGameInternal();
    }
    
    /// <summary>
    /// Oyunu yeniden başlat
    /// </summary>
    public void RestartGame()
    {
        Debug.Log("🔄 Restarting game...");
        
        // Time scale'i sıfırla
        Time.timeScale = 1f;
        
        // Mevcut scene'i yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    /// <summary>
    /// Ana menüye dön
    /// </summary>
    public void GoToMainMenu()
    {
        Debug.Log("🏠 Going to main menu...");
        
        // Time scale'i sıfırla
        Time.timeScale = 1f;
        
        // Ana menü scene'ini yükle
        SceneManager.LoadScene(mainMenuSceneName);
    }
    
    /// <summary>
    /// Oyundan çık
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("🚪 Quitting game...");
        
        #if UNITY_EDITOR
            // Editor'da oynatmayı durdur
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Build'de uygulamayı kapat
            Application.Quit();
        #endif
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Pause panel açık mı?
    /// </summary>
    public bool IsPaused => isPaused;
    
    /// <summary>
    /// Pause panel'i programatik olarak aç
    /// </summary>
    public void OpenPausePanel()
    {
        if (!isPaused)
            PauseGame();
    }
    
    /// <summary>
    /// Pause panel'i programatik olarak kapat
    /// </summary>
    public void ClosePausePanel()
    {
        if (isPaused)
            ResumeGameInternal();
    }
    
    #endregion
}
