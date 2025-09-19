using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [Header("Menu Buttons")]
    public UnityEngine.UI.Button startButton;
    public TMPro.TextMeshProUGUI startButtonText;
    public UnityEngine.UI.Button settingsButton;
    public UnityEngine.UI.Button exitButton;
    
    [Header("Settings")]
    public string gameSceneName = "SampleScene"; // Oyun sahnesinin adı
    
    [Header("Music")]
    public MusicLibrary musicLibrary;
    
    [Header("Settings Panel")]
    public SettingsPanel settingsPanel;
    
    [Header("Play Panel")]
    public GameObject playPanel; // Oyna paneli (kapalı başlasın)

    private void Start()
    {
        // Buton eventlerini bağla
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
            
        // Müziği başlat
        if (musicLibrary != null)
        {
            musicLibrary.PlayTrack(0); // İlk müziği çal
        }
        
        // Settings panel'e music library referansını ver
        if (settingsPanel != null && musicLibrary != null)
        {
            settingsPanel.SetMusicLibrary(musicLibrary);
        }

        // Start buton metnini "Oyna" yap
        if (startButtonText != null)
        {
            startButtonText.text = "Oyna";
        }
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
        Debug.Log("Oyna paneli açılıyor...");
        if (playPanel != null)
        {
            playPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Ayarlar menüsünü açar
    /// </summary>
    public void OpenSettings()
    {
        Debug.Log("Ayarlar açılıyor...");
        
        if (settingsPanel != null)
        {
            settingsPanel.OpenSettings();
        }
        else
        {
            Debug.LogWarning("SettingsPanel referansı bulunamadı! Lütfen Inspector'da ayarlayın.");
        }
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
