using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;

/// <summary>
/// Loading ekranı UI yöneticisi - progress bar, yükleme metni, animasyonlar
/// </summary>
public class LoadingUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private TextMeshProUGUI sceneNameText;
    [SerializeField] private Image backgroundImage;
    
    [Header("Loading Messages")]
    [SerializeField] private string[] loadingMessages = {
        "Yükleniyor...",
        "Hazırlanıyor...",
        "Neredeyse hazır...",
        "Son dokunuşlar...",
        "Tamamlandı!"
    };
    
    [Header("Animation Settings")]
    [SerializeField] private float messageChangeInterval = 1f;
    [SerializeField] private float progressBarAnimationSpeed = 2f;
    [SerializeField] private bool useProgressBarAnimation = true;
    [SerializeField] private bool useTextAnimation = true;
    
    [Header("Visual Effects")]
    [SerializeField] private bool useFadeIn = true;
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private bool useProgressBarGlow = true;
    [SerializeField] private Color progressBarGlowColor = Color.cyan;
    
    // State
    private bool isActive = false;
    private float currentProgress = 0f;
    private int currentMessageIndex = 0;
    private Coroutine messageCoroutine;
    private Tween progressBarTween;
    private Tween glowTween;
    
    private void Start()
    {
        // Başlangıçta gizle
        SetVisibility(false);
        
        // Progress bar ayarları
        if (progressBar != null)
        {
            progressBar.value = 0f;
            progressBar.minValue = 0f;
            progressBar.maxValue = 1f;
        }
        
        // Loading text'i ayarla
        if (loadingText != null && loadingMessages.Length > 0)
        {
            loadingText.text = loadingMessages[0];
        }
    }
    
    private void OnDestroy()
    {
        // Coroutine ve Tween'leri temizle
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }
        progressBarTween?.Kill();
        glowTween?.Kill();
    }
    
    /// <summary>
    /// Loading UI'yi başlatır
    /// </summary>
    public void StartLoading(string sceneName)
    {
        if (isActive) return;
        
        Debug.Log($"🔧 LoadingUI: Loading başlatıldı - {sceneName}");
        
        isActive = true;
        currentProgress = 0f;
        currentMessageIndex = 0;
        
        // UI'yi göster
        SetVisibility(true);
        
        // Sahne adını göster
        if (sceneNameText != null)
        {
            sceneNameText.text = $"Yükleniyor: {sceneName}";
        }
        
        // Fade in animasyonu
        if (useFadeIn)
        {
            StartFadeInAnimation();
        }
        
        // Progress bar animasyonu
        if (useProgressBarAnimation)
        {
            StartProgressBarAnimation();
        }
        
        // Mesaj değiştirme animasyonu
        if (useTextAnimation)
        {
            StartMessageAnimation();
        }
        
        // Progress bar glow efekti
        if (useProgressBarGlow)
        {
            StartGlowEffect();
        }
    }
    
    /// <summary>
    /// Progress'i günceller
    /// </summary>
    public void UpdateProgress(float progress)
    {
        if (!isActive) return;
        
        currentProgress = Mathf.Clamp01(progress);
        
        // Progress bar'ı güncelle
        if (progressBar != null)
        {
            if (useProgressBarAnimation)
            {
                // Yumuşak animasyon ile güncelle
                progressBarTween?.Kill();
                progressBarTween = progressBar.DOValue(currentProgress, 0.3f).SetEase(Ease.OutQuad);
            }
            else
            {
                // Direkt güncelle
                progressBar.value = currentProgress;
            }
        }
        
        // Progress text'i güncelle
        if (progressText != null)
        {
            progressText.text = $"{Mathf.RoundToInt(currentProgress * 100)}%";
        }
        
        // Mesaj indeksini progress'e göre güncelle
        UpdateMessageByProgress();
    }
    
    /// <summary>
    /// Loading UI'yi durdurur
    /// </summary>
    public void StopLoading()
    {
        if (!isActive) return;
        
        Debug.Log("🔧 LoadingUI: Loading durduruldu");
        
        isActive = false;
        
        // Animasyonları durdur
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }
        progressBarTween?.Kill();
        glowTween?.Kill();
        
        // UI'yi gizle
        SetVisibility(false);
    }
    
    /// <summary>
    /// UI görünürlüğünü ayarlar
    /// </summary>
    private void SetVisibility(bool visible)
    {
        gameObject.SetActive(visible);
    }
    
    /// <summary>
    /// Fade in animasyonu başlatır
    /// </summary>
    private void StartFadeInAnimation()
    {
        if (backgroundImage != null)
        {
            backgroundImage.color = new Color(backgroundImage.color.r, backgroundImage.color.g, backgroundImage.color.b, 0f);
            backgroundImage.DOFade(1f, fadeInDuration);
        }
        
        // Diğer UI elementleri için de fade in
        if (progressBar != null)
        {
            CanvasGroup progressGroup = progressBar.GetComponent<CanvasGroup>();
            if (progressGroup == null)
            {
                progressGroup = progressBar.gameObject.AddComponent<CanvasGroup>();
            }
            progressGroup.alpha = 0f;
            progressGroup.DOFade(1f, fadeInDuration);
        }
        
        if (loadingText != null)
        {
            CanvasGroup textGroup = loadingText.GetComponent<CanvasGroup>();
            if (textGroup == null)
            {
                textGroup = loadingText.gameObject.AddComponent<CanvasGroup>();
            }
            textGroup.alpha = 0f;
            textGroup.DOFade(1f, fadeInDuration);
        }
    }
    
    /// <summary>
    /// Progress bar animasyonu başlatır
    /// </summary>
    private void StartProgressBarAnimation()
    {
        if (progressBar == null) return;
        
        // Progress bar'ı 0'dan başlat
        progressBar.value = 0f;
    }
    
    /// <summary>
    /// Mesaj değiştirme animasyonu başlatır
    /// </summary>
    private void StartMessageAnimation()
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }
        messageCoroutine = StartCoroutine(MessageAnimationCoroutine());
    }
    
    /// <summary>
    /// Mesaj animasyonu coroutine'i
    /// </summary>
    private IEnumerator MessageAnimationCoroutine()
    {
        while (isActive)
        {
            yield return new WaitForSeconds(messageChangeInterval);
            
            if (isActive && loadingMessages.Length > 0)
            {
                currentMessageIndex = (currentMessageIndex + 1) % loadingMessages.Length;
                
                if (loadingText != null)
                {
                    // Fade out
                    loadingText.DOFade(0f, 0.2f).OnComplete(() => {
                        // Metni değiştir
                        loadingText.text = loadingMessages[currentMessageIndex];
                        // Fade in
                        loadingText.DOFade(1f, 0.2f);
                    });
                }
            }
        }
    }
    
    /// <summary>
    /// Progress'e göre mesaj indeksini günceller
    /// </summary>
    private void UpdateMessageByProgress()
    {
        if (loadingMessages.Length == 0) return;
        
        int targetIndex = Mathf.FloorToInt(currentProgress * loadingMessages.Length);
        targetIndex = Mathf.Clamp(targetIndex, 0, loadingMessages.Length - 1);
        
        if (targetIndex != currentMessageIndex)
        {
            currentMessageIndex = targetIndex;
            
            if (loadingText != null)
            {
                loadingText.text = loadingMessages[currentMessageIndex];
            }
        }
    }
    
    /// <summary>
    /// Progress bar glow efekti başlatır
    /// </summary>
    private void StartGlowEffect()
    {
        if (progressBar == null) return;
        
        Image progressFill = progressBar.fillRect.GetComponent<Image>();
        if (progressFill == null) return;
        
        // Glow animasyonu
        glowTween = progressFill.DOColor(progressBarGlowColor, 1f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    /// <summary>
    /// Loading mesajlarını ayarlar
    /// </summary>
    public void SetLoadingMessages(string[] messages)
    {
        loadingMessages = messages;
    }
    
    /// <summary>
    /// Mesaj değiştirme aralığını ayarlar
    /// </summary>
    public void SetMessageChangeInterval(float interval)
    {
        messageChangeInterval = Mathf.Max(0.1f, interval);
    }
    
    /// <summary>
    /// Progress bar animasyon hızını ayarlar
    /// </summary>
    public void SetProgressBarAnimationSpeed(float speed)
    {
        progressBarAnimationSpeed = Mathf.Max(0.1f, speed);
    }
}
