using UnityEngine;

/// <summary>
/// Gelişmiş yürüme sesi kontrolcüsü
/// Farklı zemin türleri için farklı sesler çalar ve hareket hızına göre ses seviyesini ayarlar
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AdvancedWalkingSoundController : MonoBehaviour
{
    [Header("Ses Ayarları")]
    [SerializeField] private AudioClip normalGroundSound;
    [SerializeField] private AudioClip metalGroundSound;
    [SerializeField] private AudioClip[] walkingSoundVariations; // Ses varyasyonları için
    
    [Header("Zemin Tespit")]
    [SerializeField] private LayerMask groundLayerMask = 1;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private Transform groundCheckPoint;
    
    [Header("Ses Kontrolü")]
    [SerializeField] private float baseSoundInterval = 0.4f;
    [SerializeField] private float minSoundInterval = 0.2f;
    [SerializeField] private float maxSoundInterval = 0.6f;
    [SerializeField] private float volumeMultiplier = 1f;
    [SerializeField] private float pitchVariation = 0.1f;
    
    [Header("Hareket Hızı Ayarları")]
    [SerializeField] private float walkSpeedThreshold = 2f;
    [SerializeField] private float runSpeedThreshold = 6f;
    
    // Private değişkenler
    private AudioSource audioSource;
    private float soundTimer = 0f;
    private GroundType currentGroundType = GroundType.Normal;
    private bool isMoving = false;
    private float currentSpeed = 0f;
    
    // Zemin türleri
    public enum GroundType
    {
        Normal,
        Metal,
        Unknown
    }
    
    // Zemin türü etiketleri (Inspector'da ayarlanabilir)
    [Header("Zemin Etiketleri")]
    [SerializeField] private string normalGroundTag = "Ground";
    [SerializeField] private string metalGroundTag = "Metal";
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Ground check point otomatik oluştur
        if (groundCheckPoint == null)
        {
            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(transform);
            groundCheck.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheckPoint = groundCheck.transform;
        }
    }
    
    private void Update()
    {
        UpdateSoundTimer();
        CheckGroundType();
    }
    
    #endregion
    
    #region Public Methods
    
    /// <summary>
    /// Hareket durumunu günceller
    /// </summary>
    /// <param name="moving">Hareket ediyor mu?</param>
    /// <param name="speed">Hareket hızı</param>
    public void UpdateMovementState(bool moving, float speed)
    {
        isMoving = moving;
        currentSpeed = Mathf.Abs(speed);
        
        if (moving && soundTimer <= 0f)
        {
            PlayWalkingSound();
        }
    }
    
    /// <summary>
    /// Zemin türünü manuel olarak ayarlar
    /// </summary>
    /// <param name="groundType">Zemin türü</param>
    public void SetGroundType(GroundType groundType)
    {
        currentGroundType = groundType;
    }
    
    /// <summary>
    /// Ses seviyesini ayarlar
    /// </summary>
    /// <param name="volume">Ses seviyesi (0-1)</param>
    public void SetVolume(float volume)
    {
        volumeMultiplier = Mathf.Clamp01(volume);
    }
    
    #endregion
    
    #region Private Methods
    
    private void UpdateSoundTimer()
    {
        if (soundTimer > 0f)
        {
            soundTimer -= Time.deltaTime;
        }
    }
    
    private void CheckGroundType()
    {
        if (groundCheckPoint == null) return;
        
        // Raycast ile zemin türünü tespit et
        RaycastHit2D hit = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, groundCheckDistance, groundLayerMask);
        
        if (hit.collider != null)
        {
            string hitTag = hit.collider.tag;
            
            if (hitTag == metalGroundTag)
            {
                currentGroundType = GroundType.Metal;
            }
            else if (hitTag == normalGroundTag)
            {
                currentGroundType = GroundType.Normal;
            }
            else
            {
                currentGroundType = GroundType.Unknown;
            }
        }
    }
    
    private void PlayWalkingSound()
    {
        if (audioSource == null) return;
        
        AudioClip soundToPlay = GetWalkingSound();
        if (soundToPlay == null) return;
        
        // Ses aralığını hıza göre ayarla
        float soundInterval = CalculateSoundInterval();
        soundTimer = soundInterval;
        
        // Ses seviyesini hıza göre ayarla
        float volume = CalculateVolume();
        
        // Pitch varyasyonu ekle
        float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        
        // Sesi çal
        audioSource.pitch = pitch;
        audioSource.volume = volume;
        audioSource.PlayOneShot(soundToPlay);
        
        Debug.Log($"🔊 Walking sound played: {currentGroundType} ground, speed: {currentSpeed:F1}, volume: {volume:F2}");
    }
    
    private AudioClip GetWalkingSound()
    {
        switch (currentGroundType)
        {
            case GroundType.Metal:
                return metalGroundSound;
            case GroundType.Normal:
                return normalGroundSound;
            default:
                // Varyasyonlu sesler varsa rastgele seç
                if (walkingSoundVariations != null && walkingSoundVariations.Length > 0)
                {
                    return walkingSoundVariations[Random.Range(0, walkingSoundVariations.Length)];
                }
                return normalGroundSound; // Varsayılan ses
        }
    }
    
    private float CalculateSoundInterval()
    {
        // Hız arttıkça ses aralığı azalır (daha hızlı adım sesi)
        float speedRatio = currentSpeed / runSpeedThreshold;
        speedRatio = Mathf.Clamp01(speedRatio);
        
        float interval = Mathf.Lerp(maxSoundInterval, minSoundInterval, speedRatio);
        return interval;
    }
    
    private float CalculateVolume()
    {
        // Hız arttıkça ses seviyesi artar
        float speedRatio = currentSpeed / runSpeedThreshold;
        speedRatio = Mathf.Clamp01(speedRatio);
        
        float volume = Mathf.Lerp(0.3f, 1f, speedRatio) * volumeMultiplier;
        return Mathf.Clamp01(volume);
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckPoint.position + Vector3.down * groundCheckDistance);
        }
    }
    
    #endregion
}
