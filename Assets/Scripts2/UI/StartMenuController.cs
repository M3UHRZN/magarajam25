using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [Header("Menu Buttons")]
    public UnityEngine.UI.Button startButton;
    public UnityEngine.UI.Button settingsButton;
    public UnityEngine.UI.Button exitButton;
    
    [Header("Settings")]
    public string gameSceneName = "StartMenu"; // Oyun sahnesinin adı
    
    private void Start()
    {
        // Buton eventlerini bağla
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
    }
    
    private void OnDestroy()
    {
        // Event listener'ları temizle
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
            
        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);
            
        if (exitButton != null)
            exitButton.onClick.RemoveListener(ExitGame);
    }
    
    /// <summary>
    /// Oyunu başlatır
    /// </summary>
    public void StartGame()
    {
        Debug.Log("Oyun başlatılıyor...");
        
        // Oyun sahnesine geç
        if (!string.IsNullOrEmpty(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogWarning("Game scene name boş! Lütfen StartMenuController'da gameSceneName'i ayarlayın.");
        }
    }
    
    /// <summary>
    /// Ayarlar menüsünü açar
    /// </summary>
    public void OpenSettings()
    {
        Debug.Log("Ayarlar açılıyor...");
        
        // Burada ayarlar menüsünü açabilirsiniz
        // Örnek: SettingsPanel.SetActive(true);
        
        // Şimdilik sadece log yazdırıyoruz
        // Gerçek implementasyon için ayarlar panelini aktif edebilirsiniz
    }
    
    /// <summary>
    /// Oyunu kapatır
    /// </summary>
    public void ExitGame()
    {
        Debug.Log("Oyun kapatılıyor...");
        
        #if UNITY_EDITOR
            // Unity Editor'da oynatma modunu durdur
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Build edilmiş oyunda uygulamayı kapat
            Application.Quit();
        #endif
    }
}
