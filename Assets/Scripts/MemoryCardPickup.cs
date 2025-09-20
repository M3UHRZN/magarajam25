using UnityEngine;
using DG.Tweening;

/// <summary>
/// Yerdeki hafıza kartı pickup objesi
/// Oyuncu yaklaştığında otomatik olarak kartı toplar
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class MemoryCardPickup : MonoBehaviour
{
    [Header("Card Data")]
    [SerializeField] private MemoryCardData cardData;
    
    [Header("Collection Settings")]
    [SerializeField] private bool autoCollect = true;
    [SerializeField] private float collectRadius = 2f;
    [SerializeField] private LayerMask playerLayer = 1;
    
    [Header("Visual Effects")]
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float collectAnimationDuration = 0.5f;
    
    [Header("Animation")]
    [SerializeField] private bool floatAnimation = true;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatHeight = 0.3f;
    
    [Header("Debug")]
    [SerializeField] private bool showCollectRadius = true;
    
    // Components
    private MemoryCardManager cardManager;
    private AudioSource audioSource;
    private Collider2D pickupCollider;
    private SpriteRenderer spriteRenderer;
    
    // State
    private bool isCollected = false;
    private Vector3 startPosition;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupComponents();
        SetupCollider();
    }
    
    private void Start()
    {
        // Manager'ı bul
        cardManager = FindFirstObjectByType<MemoryCardManager>();
        if (cardManager == null)
        {
            Debug.LogError("🔧 MemoryCardPickup: MemoryCardManager bulunamadı!");
        }
        
        // Kart verisi kontrolü
        if (cardData == null)
        {
            Debug.LogError($"🔧 MemoryCardPickup: Kart verisi atanmamış! GameObject: {gameObject.name}");
        }
        
        startPosition = transform.position;
    }
    
    private void Update()
    {
        if (!isCollected && floatAnimation)
        {
            HandleFloatAnimation();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !autoCollect) return;
        
        // Player kontrolü
        if (IsPlayer(other))
        {
            CollectCard();
        }
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        // AudioSource ekle
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Collider referansı
        pickupCollider = GetComponent<Collider2D>();
        
        // SpriteRenderer referansı
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void SetupCollider()
    {
        if (pickupCollider != null)
        {
            pickupCollider.isTrigger = true;
            
            // Collider boyutunu collect radius'a göre ayarla
            if (pickupCollider is CircleCollider2D circleCollider)
            {
                circleCollider.radius = collectRadius;
            }
            else if (pickupCollider is BoxCollider2D boxCollider)
            {
                boxCollider.size = Vector2.one * collectRadius * 2f;
            }
        }
    }
    
    #endregion
    
    #region Collection Logic
    
    /// <summary>
    /// Kartı topla
    /// </summary>
    public void CollectCard()
    {
        if (isCollected) return;
        
        if (cardManager == null)
        {
            Debug.LogError("🔧 MemoryCardPickup: MemoryCardManager bulunamadı!");
            return;
        }
        
        if (cardData == null)
        {
            Debug.LogError("🔧 MemoryCardPickup: Kart verisi yok!");
            return;
        }
        
        // Kartı topla
        bool collected = cardManager.CollectCard(cardData);
        
        if (collected)
        {
            isCollected = true;
            PlayCollectionEffects();
            StartCollectionAnimation();
        }
        else
        {
            Debug.Log("🔧 MemoryCardPickup: Kart toplama başarısız!");
        }
    }
    
    #endregion
    
    #region Visual Effects
    
    private void PlayCollectionEffects()
    {
        // Ses efekti
        if (audioSource != null && collectSound != null)
        {
            audioSource.PlayOneShot(collectSound);
        }
        
        // Particle efekti
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
    }
    
    private void StartCollectionAnimation()
    {
        // Collider'ı devre dışı bırak
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
        
        // Toplama animasyonu (küçülme + fade out) - DOTween ile
        if (spriteRenderer != null)
        {
            // Scale animasyonu
            transform.DOScale(Vector3.zero, collectAnimationDuration)
                .SetEase(Ease.InBack);
            
            // Alpha animasyonu
            spriteRenderer.DOFade(0f, collectAnimationDuration)
                .OnComplete(() => {
                    Destroy(gameObject);
                });
        }
        else
        {
            // SpriteRenderer yoksa direkt yok et
            Destroy(gameObject, collectAnimationDuration);
        }
    }
    
    #endregion
    
    #region Animation
    
    private void HandleFloatAnimation()
    {
        if (floatAnimation)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
    
    #endregion
    
    #region Utility
    
    private bool IsPlayer(Collider2D other)
    {
        // Layer kontrolü
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            return true;
        }
        
        // PlayerController kontrolü
        if (other.GetComponent<PlayerController>() != null)
        {
            return true;
        }
        
        return false;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Kart verisini al
    /// </summary>
    public MemoryCardData GetCardData()
    {
        return cardData;
    }
    
    /// <summary>
    /// Kart toplanmış mı?
    /// </summary>
    public bool IsCollected()
    {
        return isCollected;
    }
    
    /// <summary>
    /// Kart verisini ayarla
    /// </summary>
    public void SetCardData(MemoryCardData newCardData)
    {
        cardData = newCardData;
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (showCollectRadius)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, collectRadius);
        }
    }
    
    #endregion
}
