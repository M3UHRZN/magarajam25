using UnityEngine;

/// <summary>
/// Pervane Trap - Karekteri iten pervane sistemi
/// Karekter yaklaştığında güçlü bir kuvvetle iter
/// </summary>
public class FanTrap : MonoBehaviour
{
    [Header("Fan Settings")]
    [SerializeField] private float pushForce = 15f; // İtme kuvveti
    [SerializeField] private float pushRange = 4f; // İtme menzili
    [SerializeField] private bool isEnabled = true; // Pervane aktif mi?
    [SerializeField] private Vector2 pushDirection = Vector2.right; // İtme yönü
    
    [Header("Fan Animation")]
    [SerializeField] private Transform fanBlades; // Pervane kanatları
    [SerializeField] private float rotationSpeed = 360f; // Dönme hızı (derece/saniye)
    [SerializeField] private bool clockwise = true; // Saat yönünde mi?
    
    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem windEffect; // Rüzgar efekti
    [SerializeField] private SpriteRenderer fanBase; // Pervane tabanı
    [SerializeField] private Color activeColor = Color.white; // Aktif renk
    [SerializeField] private Color inactiveColor = Color.gray; // Pasif renk
    
    [Header("Detection")]
    [SerializeField] private LayerMask playerLayerMask = 1; // Oyuncu layer'ı
    [SerializeField] private LayerMask robotLayerMask = 1; // Robot layer'ı
    [SerializeField] private bool affectPlayer = true; // Oyuncuyu etkiler mi?
    [SerializeField] private bool affectRobots = true; // Robotları etkiler mi?
    
    [Header("Audio")]
    [SerializeField] private AudioSource fanAudioSource; // Pervane sesi
    [SerializeField] private AudioClip fanSound; // Pervane ses dosyası
    
    // Components
    private Rigidbody2D rb;
    
    // State
    private bool isPlayerInRange = false;
    private bool isRobotInRange = false;
    
    // Events
    public System.Action<bool> OnFanStateChanged;
    public System.Action<GameObject> OnObjectPushed;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.isKinematic = true; // Pervane hareket etmesin
        }
    }
    
    private void Start()
    {
        // Başlangıç ayarları
        UpdateFanVisuals();
        UpdateFanAudio();
        
        Debug.Log($"🌀 FanTrap initialized - Force: {pushForce}, Range: {pushRange}, Direction: {pushDirection}");
    }
    
    private void Update()
    {
        if (!isEnabled) return;
        
        // Pervane animasyonu
        RotateFanBlades();
        
        // Karekter tespiti ve itme
        CheckForTargetsAndPush();
    }
    
    /// <summary>
    /// Pervane durumunu değiştir
    /// </summary>
    public void SetEnabled(bool enabled)
    {
        isEnabled = enabled;
        UpdateFanVisuals();
        UpdateFanAudio();
        
        Debug.Log($"🌀 FanTrap {name}: {(enabled ? "enabled" : "disabled")}");
        OnFanStateChanged?.Invoke(enabled);
    }
    
    /// <summary>
    /// Pervane ayarlarını güncelle
    /// </summary>
    public void SetSettings(float force, float range, Vector2 direction)
    {
        pushForce = force;
        pushRange = range;
        pushDirection = direction.normalized;
        
        Debug.Log($"🌀 FanTrap {name}: Settings updated - Force: {force}, Range: {range}, Direction: {direction}");
    }
    
    /// <summary>
    /// Pervane kanatlarını döndür
    /// </summary>
    private void RotateFanBlades()
    {
        if (fanBlades == null) return;
        
        float rotationAmount = rotationSpeed * Time.deltaTime;
        if (!clockwise) rotationAmount = -rotationAmount;
        
        fanBlades.Rotate(0f, 0f, rotationAmount);
    }
    
    /// <summary>
    /// Hedefleri tespit et ve it
    /// </summary>
    private void CheckForTargetsAndPush()
    {
        Vector2 fanPosition = transform.position;
        
        // Oyuncu tespiti
        if (affectPlayer)
        {
            Collider2D playerCollider = Physics2D.OverlapCircle(fanPosition, pushRange, playerLayerMask);
            if (playerCollider != null)
            {
                PushObject(playerCollider.gameObject);
                isPlayerInRange = true;
            }
            else
            {
                isPlayerInRange = false;
            }
        }
        
        // Robot tespiti
        if (affectRobots)
        {
            Collider2D[] robotColliders = Physics2D.OverlapCircleAll(fanPosition, pushRange, robotLayerMask);
            foreach (var robotCollider in robotColliders)
            {
                Robot robot = robotCollider.GetComponent<Robot>();
                if (robot != null && robot.IsDeployed())
                {
                    PushObject(robotCollider.gameObject);
                }
            }
            isRobotInRange = robotColliders.Length > 0;
        }
        
        // Rüzgar efektini güncelle
        UpdateWindEffect();
    }
    
    /// <summary>
    /// Objeyi it
    /// </summary>
    private void PushObject(GameObject targetObject)
    {
        Rigidbody2D targetRb = targetObject.GetComponent<Rigidbody2D>();
        if (targetRb == null) return;
        
        // Mesafeye göre kuvvet hesapla (yakın = güçlü)
        float distance = Vector2.Distance(transform.position, targetObject.transform.position);
        float distanceFactor = 1f - (distance / pushRange); // 0-1 arası
        distanceFactor = Mathf.Clamp01(distanceFactor);
        
        // Kuvvet hesapla
        Vector2 force = pushDirection.normalized * pushForce * distanceFactor;
        
        // Kuvveti uygula
        targetRb.AddForce(force, ForceMode2D.Force);
        
        Debug.Log($"🌀 FanTrap pushed {targetObject.name} with force {force.magnitude:F1} at distance {distance:F1}");
        OnObjectPushed?.Invoke(targetObject);
    }
    
    /// <summary>
    /// Pervane görsellerini güncelle
    /// </summary>
    private void UpdateFanVisuals()
    {
        if (fanBase != null)
        {
            fanBase.color = isEnabled ? activeColor : inactiveColor;
        }
    }
    
    /// <summary>
    /// Pervane sesini güncelle
    /// </summary>
    private void UpdateFanAudio()
    {
        if (fanAudioSource != null)
        {
            if (isEnabled && fanSound != null)
            {
                if (!fanAudioSource.isPlaying)
                {
                    fanAudioSource.clip = fanSound;
                    fanAudioSource.loop = true;
                    fanAudioSource.Play();
                }
            }
            else
            {
                fanAudioSource.Stop();
            }
        }
    }
    
    /// <summary>
    /// Rüzgar efektini güncelle
    /// </summary>
    private void UpdateWindEffect()
    {
        if (windEffect == null) return;
        
        bool shouldEmit = (isPlayerInRange || isRobotInRange) && isEnabled;
        
        if (shouldEmit && !windEffect.isPlaying)
        {
            windEffect.Play();
        }
        else if (!shouldEmit && windEffect.isPlaying)
        {
            windEffect.Stop();
        }
    }
    
    /// <summary>
    /// Pervane aktif mi?
    /// </summary>
    public bool IsEnabled() => isEnabled;
    
    /// <summary>
    /// Oyuncu menzilde mi?
    /// </summary>
    public bool IsPlayerInRange() => isPlayerInRange;
    
    /// <summary>
    /// Robot menzilde mi?
    /// </summary>
    public bool IsRobotInRange() => isRobotInRange;
    
    private void OnDrawGizmosSelected()
    {
        // İtme menzilini göster
        Gizmos.color = isEnabled ? Color.cyan : Color.gray;
        Vector3 fanPos = transform.position;
        Gizmos.DrawWireSphere(fanPos, pushRange);
        
        // İtme yönünü göster
        if (isEnabled)
        {
            Gizmos.color = Color.red;
            Vector3 directionEnd = fanPos + (Vector3)(pushDirection.normalized * pushRange);
            Gizmos.DrawLine(fanPos, directionEnd);
            
            // Ok başı
            Vector3 arrowHead1 = directionEnd + (Vector3)(Quaternion.Euler(0, 0, 30) * (-pushDirection.normalized * 0.5f));
            Vector3 arrowHead2 = directionEnd + (Vector3)(Quaternion.Euler(0, 0, -30) * (-pushDirection.normalized * 0.5f));
            Gizmos.DrawLine(directionEnd, arrowHead1);
            Gizmos.DrawLine(directionEnd, arrowHead2);
        }
        
        // Pervane durumunu göster
        Gizmos.color = isEnabled ? Color.green : Color.red;
        Gizmos.DrawWireCube(fanPos, Vector3.one * 0.5f);
        
        // Hedef durumlarını göster
        if (Application.isPlaying)
        {
            Vector3 labelPos = fanPos + Vector3.up * 2f;
            #if UNITY_EDITOR
            string status = $"Fan: {(isEnabled ? "ON" : "OFF")}\nPlayer: {(isPlayerInRange ? "IN" : "OUT")}\nRobot: {(isRobotInRange ? "IN" : "OUT")}";
            UnityEditor.Handles.Label(labelPos, status);
            #endif
        }
    }
}
