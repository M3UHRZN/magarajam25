using UnityEngine;
using DG.Tweening;

/// <summary>
/// Bölüm geçiş trigger'ı - kapı, portal, alan gibi objeler için
/// Oyuncu trigger'a girdiğinde loading ile sonraki bölüme geçer
/// </summary>
public class LevelTransitionTrigger : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private string targetSceneName = "NextLevel";
    [SerializeField] private bool requirePlayerTag = true;
    [SerializeField] private string playerTag = "Player";
    
    [Header("Trigger Settings")]
    [SerializeField] private bool oneTimeUse = true; // Tek kullanımlık mı?
    [SerializeField] private float cooldownTime = 1f; // Tekrar kullanım için bekleme süresi
    [SerializeField] private bool showDebugInfo = true;
    
    [Header("Visual Effects")]
    [SerializeField] private bool useVisualEffects = true;
    [SerializeField] private GameObject glowEffect; // Parlama efekti
    [SerializeField] private Color glowColor = Color.cyan;
    [SerializeField] private float glowIntensity = 2f;
    [SerializeField] private float glowPulseSpeed = 1f;
    
    [Header("Audio")]
    [SerializeField] private bool playTransitionSound = true;
    [SerializeField] private string transitionSoundName = "portalEnter"; // SfxManager'da tanımlı ses
    
    [Header("Animation")]
    [SerializeField] private bool useScaleAnimation = true;
    [SerializeField] private float scaleAnimationDuration = 0.5f;
    [SerializeField] private Vector3 scaleAnimationTarget = new Vector3(1.2f, 1.2f, 1.2f);
    
    // State
    private bool hasBeenUsed = false;
    private bool isOnCooldown = false;
    private Collider2D triggerCollider;
    private SpriteRenderer spriteRenderer;
    private Tween glowTween;
    private Tween scaleTween;
    
    private void Awake()
    {
        // Component'leri al
        triggerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Trigger collider'ı ayarla
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
        else
        {
            Debug.LogWarning($"🔧 LevelTransitionTrigger: {gameObject.name} objesinde Collider2D bulunamadı!");
        }
    }
    
    private void Start()
    {
        // Görsel efektleri başlat
        if (useVisualEffects)
        {
            StartVisualEffects();
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} hazır - Hedef: {targetSceneName}");
        }
    }
    
    private void OnDestroy()
    {
        // Tween'leri temizle
        glowTween?.Kill();
        scaleTween?.Kill();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player kontrolü
        if (requirePlayerTag && !other.CompareTag(playerTag))
        {
            return;
        }
        
        // Kullanım kontrolü
        if (oneTimeUse && hasBeenUsed)
        {
            if (showDebugInfo)
            {
                Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} zaten kullanıldı!");
            }
            return;
        }
        
        // Cooldown kontrolü
        if (isOnCooldown)
        {
            if (showDebugInfo)
            {
                Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} cooldown'da!");
            }
            return;
        }
        
        // LoadingSceneManager kontrolü
        if (LoadingSceneManager.Instance == null)
        {
            Debug.LogError("🔧 LevelTransitionTrigger: LoadingSceneManager bulunamadı!");
            return;
        }
        
        // Zaten loading işlemi devam ediyor mu?
        if (LoadingSceneManager.Instance.IsLoading())
        {
            if (showDebugInfo)
            {
                Debug.Log("🔧 LevelTransitionTrigger: Zaten bir loading işlemi devam ediyor!");
            }
            return;
        }
        
        // Geçiş işlemini başlat
        StartTransition(other);
    }
    
    /// <summary>
    /// Geçiş işlemini başlatır
    /// </summary>
    private void StartTransition(Collider2D playerCollider)
    {
        if (showDebugInfo)
        {
            Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} - {targetSceneName} geçişi başlatılıyor!");
        }
        
        // Player hareketini durdur
        PlayerController playerController = playerCollider.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.SetMovementEnabled(false);
        }
        
        // Ses efekti çal
        if (playTransitionSound && SfxManager.Instance != null)
        {
            SfxManager.Instance.PlayEnvironmentSfx(transitionSoundName);
        }
        
        // Animasyon başlat
        if (useScaleAnimation)
        {
            StartScaleAnimation();
        }
        
        // Kullanım durumunu güncelle
        hasBeenUsed = true;
        isOnCooldown = true;
        
        // Cooldown timer'ı başlat
        if (cooldownTime > 0)
        {
            Invoke(nameof(ResetCooldown), cooldownTime);
        }
        
        // Loading işlemini başlat
        LoadingSceneManager.Instance.LoadSceneWithLoading(targetSceneName);
    }
    
    /// <summary>
    /// Görsel efektleri başlatır
    /// </summary>
    private void StartVisualEffects()
    {
        // Glow efekti
        if (glowEffect != null)
        {
            StartGlowEffect();
        }
        else if (spriteRenderer != null)
        {
            // Sprite renderer'da glow efekti
            StartSpriteGlowEffect();
        }
    }
    
    /// <summary>
    /// Glow objesi efekti başlatır
    /// </summary>
    private void StartGlowEffect()
    {
        if (glowEffect == null) return;
        
        SpriteRenderer glowRenderer = glowEffect.GetComponent<SpriteRenderer>();
        if (glowRenderer == null) return;
        
        // Glow rengini ayarla
        glowRenderer.color = glowColor;
        
        // Pulse animasyonu
        glowTween = glowRenderer.DOFade(0.3f, 1f / glowPulseSpeed)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    /// <summary>
    /// Sprite renderer glow efekti başlatır
    /// </summary>
    private void StartSpriteGlowEffect()
    {
        if (spriteRenderer == null) return;
        
        // Orijinal rengi sakla
        Color originalColor = spriteRenderer.color;
        
        // Glow animasyonu
        glowTween = spriteRenderer.DOColor(glowColor, 1f / glowPulseSpeed)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    /// <summary>
    /// Scale animasyonu başlatır
    /// </summary>
    private void StartScaleAnimation()
    {
        if (scaleTween != null)
        {
            scaleTween.Kill();
        }
        
        Vector3 originalScale = transform.localScale;
        
        // Scale animasyonu
        scaleTween = transform.DOScale(scaleAnimationTarget, scaleAnimationDuration)
            .SetEase(Ease.OutBack)
            .OnComplete(() => {
                // Orijinal scale'e dön
                transform.DOScale(originalScale, scaleAnimationDuration * 0.5f)
                    .SetEase(Ease.InBack);
            });
    }
    
    /// <summary>
    /// Cooldown'u sıfırlar
    /// </summary>
    private void ResetCooldown()
    {
        isOnCooldown = false;
        
        if (showDebugInfo)
        {
            Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} cooldown sıfırlandı");
        }
    }
    
    /// <summary>
    /// Trigger'ı yeniden aktif eder
    /// </summary>
    public void ResetTrigger()
    {
        hasBeenUsed = false;
        isOnCooldown = false;
        
        if (showDebugInfo)
        {
            Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} sıfırlandı");
        }
    }
    
    /// <summary>
    /// Hedef sahne adını değiştirir
    /// </summary>
    public void SetTargetScene(string sceneName)
    {
        targetSceneName = sceneName;
        
        if (showDebugInfo)
        {
            Debug.Log($"🔧 LevelTransitionTrigger: {gameObject.name} hedef sahne değiştirildi: {sceneName}");
        }
    }
    
    /// <summary>
    /// Görsel efektleri aç/kapat
    /// </summary>
    public void SetVisualEffects(bool enabled)
    {
        useVisualEffects = enabled;
        
        if (enabled)
        {
            StartVisualEffects();
        }
        else
        {
            // Efektleri durdur
            glowTween?.Kill();
            scaleTween?.Kill();
        }
    }
    
    /// <summary>
    /// Trigger kullanılabilir mi?
    /// </summary>
    public bool IsUsable()
    {
        return !hasBeenUsed && !isOnCooldown && !LoadingSceneManager.Instance.IsLoading();
    }
    
    /// <summary>
    /// Trigger durumunu döndürür
    /// </summary>
    public string GetTriggerStatus()
    {
        if (hasBeenUsed) return "Kullanıldı";
        if (isOnCooldown) return "Cooldown";
        if (LoadingSceneManager.Instance.IsLoading()) return "Loading";
        return "Hazır";
    }
}
