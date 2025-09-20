using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Loading scene yöneticisi - bölümler arası geçiş ve yükleme ekranı
/// </summary>
public class LoadingSceneManager : MonoBehaviour
{
    public static LoadingSceneManager Instance { get; private set; }
    
    [Header("Loading Settings")]
    [SerializeField] private string loadingSceneName = "LoadingScene";
    [SerializeField] private float minimumLoadingTime = 2f; // Minimum yükleme süresi
    [SerializeField] private bool useFakeLoading = true; // Gerçek yükleme simülasyonu
    
    [Header("Loading UI")]
    [SerializeField] private LoadingUI loadingUI;
    
    [Header("Audio")]
    [SerializeField] private bool playLoadingMusic = true;
    [SerializeField] private int loadingMusicIndex = 0; // MusicLibrary'deki loading müziği indeksi
    
    // State
    private string targetSceneName;
    private bool isLoading = false;
    private Coroutine loadingCoroutine;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        // LoadingUI'yi bul
        if (loadingUI == null)
        {
            loadingUI = FindFirstObjectByType<LoadingUI>();
        }
    }
    
    /// <summary>
    /// Belirtilen sahneye loading ile geçiş yapar
    /// </summary>
    public void LoadSceneWithLoading(string sceneName)
    {
        if (isLoading)
        {
            Debug.LogWarning("🔧 LoadingSceneManager: Zaten bir yükleme işlemi devam ediyor!");
            return;
        }
        
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("🔧 LoadingSceneManager: Geçersiz sahne adı!");
            return;
        }
        
        Debug.Log($"🔧 LoadingSceneManager: {sceneName} sahnesine geçiş başlatılıyor...");
        
        targetSceneName = sceneName;
        isLoading = true;
        
        // Loading scene'e geç
        SceneManager.LoadScene(loadingSceneName);
    }
    
    /// <summary>
    /// Loading scene'de çağrılır - hedef sahneyi yükler
    /// </summary>
    public void StartLoadingTargetScene()
    {
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogError("🔧 LoadingSceneManager: Hedef sahne adı bulunamadı!");
            return;
        }
        
        Debug.Log($"🔧 LoadingSceneManager: {targetSceneName} yükleniyor...");
        
        // Loading müziği çal
        if (playLoadingMusic && MusicLibrary.Instance != null)
        {
            MusicLibrary.Instance.PlayLoadingMusic(loadingMusicIndex);
        }
        
        // Loading UI'yi başlat
        if (loadingUI != null)
        {
            loadingUI.StartLoading(targetSceneName);
        }
        
        // Yükleme işlemini başlat
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
        }
        loadingCoroutine = StartCoroutine(LoadTargetSceneCoroutine());
    }
    
    /// <summary>
    /// Hedef sahneyi yükler (coroutine)
    /// </summary>
    private IEnumerator LoadTargetSceneCoroutine()
    {
        float startTime = Time.time;
        
        // Async yükleme başlat
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);
        asyncLoad.allowSceneActivation = false; // Manuel kontrol
        
        // Progress güncelleme
        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f); // 0-1 arası
            
            // Loading UI'yi güncelle
            if (loadingUI != null)
            {
                loadingUI.UpdateProgress(progress);
            }
            
            // Minimum süre kontrolü
            float elapsedTime = Time.time - startTime;
            if (elapsedTime >= minimumLoadingTime && progress >= 0.9f)
            {
                // Yükleme tamamlandı, sahneyi aktif et
                asyncLoad.allowSceneActivation = true;
            }
            
            yield return null;
        }
        
        // Yükleme tamamlandı
        Debug.Log($"🔧 LoadingSceneManager: {targetSceneName} yüklendi!");
        
        // Seviye müziği başlat
        if (MusicLibrary.Instance != null)
        {
            StartLevelMusic(targetSceneName);
        }
        
        // SaveManager ile seviye kaydet
        SaveLevelProgress(targetSceneName);
        
        isLoading = false;
        targetSceneName = null;
    }
    
    /// <summary>
    /// Sahne adına göre seviye müziği başlatır
    /// </summary>
    private void StartLevelMusic(string sceneName)
    {
        if (MusicLibrary.Instance == null) return;
        
        // Sahne adına göre seviye müziği seç
        if (sceneName.Contains("Level1") || sceneName.Contains("Seviye1") || sceneName.Contains("SampleScene"))
        {
            MusicLibrary.Instance.PlayLevelMusic(0);
        }
        else if (sceneName.Contains("Level2") || sceneName.Contains("Seviye2"))
        {
            MusicLibrary.Instance.PlayLevelMusic(1);
        }
        else if (sceneName.Contains("Level3") || sceneName.Contains("Seviye3"))
        {
            MusicLibrary.Instance.PlayLevelMusic(2);
        }
        else
        {
            // Varsayılan seviye müziği
            MusicLibrary.Instance.PlayLevelMusic(0);
        }
        
        Debug.Log($"🔧 LoadingSceneManager: {sceneName} için seviye müziği başlatıldı");
    }
    
    /// <summary>
    /// Seviye ilerlemesini kaydeder
    /// </summary>
    private void SaveLevelProgress(string sceneName)
    {
        // Sahne adından seviye numarasını çıkar
        int levelNumber = ExtractLevelNumber(sceneName);
        
        if (levelNumber > 0)
        {
            SaveManager.SetHighestUnlockedLevel(levelNumber);
            Debug.Log($"🔧 LoadingSceneManager: Seviye {levelNumber} kaydedildi");
        }
    }
    
    /// <summary>
    /// Sahne adından seviye numarasını çıkarır
    /// </summary>
    private int ExtractLevelNumber(string sceneName)
    {
        // "Seviye 1", "Level1", "SampleScene" gibi isimlerden numara çıkar
        if (sceneName.Contains("SampleScene"))
        {
            return 1; // SampleScene = Seviye 1
        }
        
        // "Seviye X" formatı
        if (sceneName.Contains("Seviye"))
        {
            string[] parts = sceneName.Split(' ');
            if (parts.Length >= 2 && int.TryParse(parts[1], out int level))
            {
                return level;
            }
        }
        
        // "LevelX" formatı
        if (sceneName.Contains("Level"))
        {
            string levelPart = sceneName.Replace("Level", "");
            if (int.TryParse(levelPart, out int level))
            {
                return level;
            }
        }
        
        return 0; // Bulunamadı
    }
    
    /// <summary>
    /// Yükleme işlemi devam ediyor mu?
    /// </summary>
    public bool IsLoading()
    {
        return isLoading;
    }
    
    /// <summary>
    /// Hedef sahne adını döndürür
    /// </summary>
    public string GetTargetSceneName()
    {
        return targetSceneName;
    }
    
    /// <summary>
    /// Loading scene adını ayarlar
    /// </summary>
    public void SetLoadingSceneName(string sceneName)
    {
        loadingSceneName = sceneName;
    }
    
    /// <summary>
    /// Minimum yükleme süresini ayarlar
    /// </summary>
    public void SetMinimumLoadingTime(float time)
    {
        minimumLoadingTime = Mathf.Max(0.5f, time);
    }
}
