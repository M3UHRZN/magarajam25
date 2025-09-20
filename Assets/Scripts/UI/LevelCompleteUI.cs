using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// Seviye tamamlama UI'si - seviye bittiğinde gösterilir
/// </summary>
public class LevelCompleteUI : MonoBehaviour
{
    public static LevelCompleteUI Instance;
    
    [Header("UI Panels")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private CanvasGroup panelCanvasGroup;
    
    [Header("Text Elements")]
    [SerializeField] private TextMeshProUGUI levelCompleteText;
    [SerializeField] private TextMeshProUGUI congratulationsText;
    [SerializeField] private TextMeshProUGUI nextLevelText;
    
    [Header("Buttons")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button retryButton;
    
    [Header("Visual Effects")]
    [SerializeField] private Image backgroundOverlay;
    [SerializeField] private GameObject confettiEffect;
    [SerializeField] private AudioClip levelCompleteSound;
    [SerializeField] private AudioClip buttonClickSound;
    
    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float scaleAnimationDuration = 0.3f;
    [SerializeField] private float confettiDelay = 0.5f;
    
    // Components
    private AudioSource audioSource;
    
    // State
    private int completedLevel;
    private string nextSceneName;
    private bool isShowing = false;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        SetupComponents();
        SetupUI();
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
    
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        // Panel canvas group'u otomatik bul
        if (panelCanvasGroup == null && levelCompletePanel != null)
        {
            panelCanvasGroup = levelCompletePanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = levelCompletePanel.AddComponent<CanvasGroup>();
            }
        }
    }
    
    private void SetupUI()
    {
        // UI'yi başlangıçta gizle
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
        
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
        }
        
        // Buton eventlerini bağla
        SetupButtons();
    }
    
    private void SetupButtons()
    {
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(LoadNextLevel);
        }
        
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
        
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryLevel);
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Seviye tamamlama ekranını göster
    /// </summary>
    public void ShowLevelComplete(int levelIndex, string nextSceneName = "")
    {
        if (isShowing) return;
        
        completedLevel = levelIndex;
        this.nextSceneName = nextSceneName;
        
        // UI'yi göster
        ShowUI();
        
        // Animasyonları başlat
        StartCompletionSequence();
        
        Debug.Log($"🎉 LevelCompleteUI: Seviye {levelIndex} tamamlandı gösteriliyor");
    }
    
    /// <summary>
    /// Seviye tamamlama ekranını gizle
    /// </summary>
    public void HideLevelComplete()
    {
        if (!isShowing) return;
        
        HideUI();
        
        Debug.Log("🔧 LevelCompleteUI: Seviye tamamlama ekranı gizlendi");
    }
    
    #endregion
    
    #region UI Management
    
    private void ShowUI()
    {
        isShowing = true;
        
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
        
        // Player hareketini durdur
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.SetMovementEnabled(false);
        }
        
        // UI elementlerini güncelle
        UpdateUIElements();
    }
    
    private void HideUI()
    {
        isShowing = false;
        
        // Animasyon ile gizle
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.DOFade(0f, fadeInDuration).OnComplete(() =>
            {
                if (levelCompletePanel != null)
                {
                    levelCompletePanel.SetActive(false);
                }
            });
        }
        else if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
        
        // Player hareketini tekrar aktif et
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.SetMovementEnabled(true);
        }
    }
    
    private void UpdateUIElements()
    {
        // Seviye tamamlama metni
        if (levelCompleteText != null)
        {
            levelCompleteText.text = $"Seviye {completedLevel} Tamamlandı!";
        }
        
        // Tebrik metni
        if (congratulationsText != null)
        {
            string[] congratulations = {
                "Harika!",
                "Tebrikler!",
                "Mükemmel!",
                "Süper!",
                "Bravo!"
            };
            congratulationsText.text = congratulations[Random.Range(0, congratulations.Length)];
        }
        
        // Sonraki seviye butonu kontrolü
        bool hasNextLevel = !string.IsNullOrEmpty(nextSceneName);
        
        if (nextLevelButton != null)
        {
            nextLevelButton.interactable = hasNextLevel;
        }
        
        if (nextLevelText != null)
        {
            nextLevelText.text = hasNextLevel ? "Sonraki Seviye" : "Oyun Tamamlandı!";
        }
    }
    
    #endregion
    
    #region Animation Sequence
    
    private void StartCompletionSequence()
    {
        // Ses çal
        PlayCompletionSound();
        
        // Fade in animasyonu
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutQuad);
        }
        
        // Konfeti efekti (gecikmeli)
        if (confettiEffect != null)
        {
            Invoke(nameof(PlayConfettiEffect), confettiDelay);
        }
        
        // Buton animasyonları
        AnimateButtons();
    }
    
    private void PlayConfettiEffect()
    {
        if (confettiEffect != null)
        {
            GameObject confetti = Instantiate(confettiEffect, transform);
            Destroy(confetti, 5f); // 5 saniye sonra temizle
        }
    }
    
    private void AnimateButtons()
    {
        // Butonları sırayla animate et
        Button[] buttons = { nextLevelButton, mainMenuButton, retryButton };
        
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null)
            {
                buttons[i].transform.localScale = Vector3.zero;
                buttons[i].transform.DOScale(Vector3.one, scaleAnimationDuration)
                    .SetEase(Ease.OutBack)
                    .SetDelay(fadeInDuration + (i * 0.1f));
            }
        }
    }
    
    #endregion
    
    #region Button Actions
    
    /// <summary>
    /// Sonraki seviyeye geç
    /// </summary>
    public void LoadNextLevel()
    {
        PlayButtonSound();
        
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log($"Sonraki seviyeye geçiliyor: {nextSceneName}");
            
            // UI'yi gizle ve sahne değiştir
            HideUI();
            
            // Kısa bir gecikme ile sahne yükle
            DOVirtual.DelayedCall(0.5f, () =>
            {
                SceneManager.LoadScene(nextSceneName);
            });
        }
        else
        {
            Debug.LogWarning("Sonraki seviye adı belirtilmemiş!");
        }
    }
    
    /// <summary>
    /// Ana menüye dön
    /// </summary>
    public void ReturnToMainMenu()
    {
        PlayButtonSound();
        
        Debug.Log("Ana menüye dönülüyor...");
        
        // UI'yi gizle ve ana menüye dön
        HideUI();
        
        DOVirtual.DelayedCall(0.5f, () =>
        {
            SceneManager.LoadScene("StartMenu");
        });
    }
    
    /// <summary>
    /// Seviyeyi tekrar oyna
    /// </summary>
    public void RetryLevel()
    {
        PlayButtonSound();
        
        Debug.Log("Seviye tekrar oynanıyor...");
        
        // UI'yi gizle ve mevcut sahneyi yeniden yükle
        HideUI();
        
        DOVirtual.DelayedCall(0.5f, () =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });
    }
    
    #endregion
    
    #region Audio
    
    private void PlayCompletionSound()
    {
        if (audioSource != null && levelCompleteSound != null)
        {
            audioSource.PlayOneShot(levelCompleteSound);
        }
    }
    
    private void PlayButtonSound()
    {
        if (audioSource != null && buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
        }
        else if (SfxManager.Instance != null)
        {
            // Fallback olarak SfxManager kullan
            SfxManager.Instance.PlayUISfx(0);
        }
    }
    
    #endregion
    
    #region Public Getters
    
    /// <summary>
    /// UI gösteriliyor mu?
    /// </summary>
    public bool IsShowing()
    {
        return isShowing;
    }
    
    /// <summary>
    /// Tamamlanan seviye indeksi
    /// </summary>
    public int GetCompletedLevel()
    {
        return completedLevel;
    }
    
    #endregion
}
