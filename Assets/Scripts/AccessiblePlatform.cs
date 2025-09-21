using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;

/// <summary>
/// Accessible Platform - Chip takıldığında aktif olan platform sistemi
/// Robotlar yaklaştığında platform açılır, belirli süre sonra kapanır
/// </summary>
public class AccessiblePlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    [SerializeField] private bool isEnabled = false;
    [SerializeField] private float platformOpenTime = 5f;
    [SerializeField] private float platformCloseDelay = 2f;
    [SerializeField] private int requiredRobotCount = 2;
    [SerializeField] private float robotGravityUp = 0.2f; // Robotların yukarı çıkarken gravity'si (pozitif = yukarı)
    [SerializeField] private float countdownDelay = 2f; // Robotların bekleme süresi
    
    [Header("Platform Components")]
    [SerializeField] private SpriteRenderer platformSprite; // Ana platform sprite'ı
    [SerializeField] private Sprite inactiveSprite; // Pasif hal sprite'ı
    [SerializeField] private Sprite activeSprite; // Aktif hal sprite'ı
    [SerializeField] private GameObject targetPlatform; // Target platform objesi (hareket edecek)
    [SerializeField] private Transform targetPoint; // Target platform'ın gideceği konum
    [SerializeField] private TextMeshPro robotCountText; // 0/2 yazısı
    [SerializeField] private TextMeshPro countdownText; // 3 2 1 yazısı
    
    [Header("Detection")]
    [SerializeField] private float detectionRange = 3f;
    [SerializeField] private LayerMask robotLayerMask = 1;
    
    // Platform durumu
    private bool isOpen = false;
    private bool isClosing = false;
    private Coroutine closeCoroutine;
    private List<Robot> robotsInPlatform = new List<Robot>();
    
    // Target platform hareketi için
    private Vector3 originalPlatformPosition;
    private Vector3 targetPlatformPosition;
    private bool isPlatformMoving = false;
    private Coroutine platformMovementCoroutine;
    
    // Robot hareket kontrolü için
    private Dictionary<Robot, bool> robotsInUpwardMovement = new Dictionary<Robot, bool>();
    private Dictionary<Robot, float> originalRobotGravity = new Dictionary<Robot, float>();
    private Coroutine countdownCoroutine;
    private Coroutine robotMovementCoroutine;
    
    // Events
    public System.Action<bool> OnPlatformStateChanged;
    public System.Action<int> OnRobotCountChanged;
    
    private void Start()
    {
        // Başlangıçta target platform pozisyonlarını ayarla
        if (targetPlatform != null)
        {
            originalPlatformPosition = targetPlatform.transform.position;
            if (targetPoint != null)
            {
                targetPlatformPosition = targetPoint.position;
            }
            else
            {
                targetPlatformPosition = originalPlatformPosition + Vector3.right * 2f; // Fallback
            }
        }
        
        // Başlangıçta pasif sprite göster
        if (platformSprite != null && inactiveSprite != null)
        {
            platformSprite.sprite = inactiveSprite;
        }
        
        // Robot sayısı yazısını gizle
        if (robotCountText != null)
        {
            robotCountText.gameObject.SetActive(false);
        }
        
        // Countdown yazısını gizle
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
        
        Debug.Log($"🏗️ AccessiblePlatform initialized - Enabled: {isEnabled}, Required Robots: {requiredRobotCount}");
    }
    
    private void Update()
    {
        if (!isEnabled) return;
        
        // Robot sayısını kontrol et
        CheckForRobots();
    }
    
    /// <summary>
    /// Chip sistemi tarafından çağrılır - platform'u aktif/pasif yapar
    /// </summary>
    public void SetEnabled(bool enabled)
    {
        Debug.Log($"🔧 SetEnabled called on {name}: {enabled}");
        Debug.Log($"🔧 Platform Sprite: {platformSprite != null}, Active Sprite: {activeSprite != null}, Text: {robotCountText != null}");
        
        isEnabled = enabled;
        
        if (enabled)
        {
            // Platform aktif - aktif sprite göster, robot sayısını göster
            if (platformSprite != null && activeSprite != null)
            {
                platformSprite.sprite = activeSprite;
                Debug.Log($"🔧 Active sprite applied to {name}");
            }
            else
            {
                Debug.LogError($"❌ Platform Sprite or Active Sprite is null on {name}!");
            }
            
            if (robotCountText != null)
            {
                robotCountText.gameObject.SetActive(true);
                UpdateRobotCountDisplay(0);
                Debug.Log($"🔧 Robot count text enabled on {name}");
            }
            else
            {
                Debug.LogError($"❌ Robot Count Text is null on {name}!");
            }
        }
        else
        {
            // Platform pasif - pasif sprite göster, robot sayısını gizle
            if (platformSprite != null && inactiveSprite != null)
            {
                platformSprite.sprite = inactiveSprite;
                Debug.Log($"🔧 Inactive sprite applied to {name}");
            }
            
            if (robotCountText != null)
            {
                robotCountText.gameObject.SetActive(false);
                Debug.Log($"🔧 Robot count text disabled on {name}");
            }
            
            // Platform devre dışı - kapat
            ClosePlatform();
        }
        
        Debug.Log($"🏗️ Platform {name}: {(enabled ? "enabled" : "disabled")}");
    }
    
    /// <summary>
    /// Chip sistemi tarafından çağrılır - platform ayarlarını günceller
    /// </summary>
    public void SetSettings(float openTime, float closeDelay, int requiredRobots)
    {
        platformOpenTime = openTime;
        platformCloseDelay = closeDelay;
        requiredRobotCount = requiredRobots;
        
        Debug.Log($"🏗️ Platform {name}: Settings updated - Open Time: {openTime}s, Close Delay: {closeDelay}s, Required: {requiredRobots}");
    }
    
    /// <summary>
    /// Platform yakınındaki robotları kontrol et
    /// </summary>
    private void CheckForRobots()
    {
        // Platform etrafında robot ara
        Vector3 checkPosition = transform.position;
        Collider2D[] nearbyRobots = Physics2D.OverlapCircleAll(checkPosition, detectionRange, robotLayerMask);
        
        int robotCount = 0;
        List<Robot> currentRobots = new List<Robot>();
        
        foreach (var collider in nearbyRobots)
        {
            Robot robot = collider.GetComponent<Robot>();
            if (robot != null && robot.IsDeployed())
            {
                robotCount++;
                currentRobots.Add(robot);
            }
        }
        
        // Robot sayısı değişti mi kontrol et
        OnRobotCountChanged?.Invoke(robotCount);
        UpdateRobotCountDisplay(robotCount);
        
        // Yeterli robot var mı kontrol et
        if (robotCount >= requiredRobotCount && !isOpen && !isClosing)
        {
            OpenPlatform();
        }
        else if (robotCount < requiredRobotCount && isOpen && !isClosing)
        {
            // Robot sayısı yetersiz - kapanma sürecini başlat
            StartClosingProcess();
        }
    }
    
    /// <summary>
    /// Platform'u aç
    /// </summary>
    private void OpenPlatform()
    {
        if (isOpen) return;
        
        isOpen = true;
        isClosing = false;
        
        // Kapanma coroutine'ini durdur
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }
        
        // Target platform'ı hareket ettir
        if (targetPlatform != null)
        {
            MovePlatformToTarget();
        }
        
        // Robotları platforma taşı
        MoveRobotsToPlatform();
        
        Debug.Log($"🚪 Platform {name} opened! Robots: {robotsInPlatform.Count}");
        OnPlatformStateChanged?.Invoke(true);
    }
    
    /// <summary>
    /// Kapanma sürecini başlat
    /// </summary>
    private void StartClosingProcess()
    {
        if (isClosing) return;
        
        isClosing = true;
        closeCoroutine = StartCoroutine(CloseAfterDelay());
        
        Debug.Log($"⏰ Platform {name} will close in {platformCloseDelay} seconds...");
    }
    
    /// <summary>
    /// Belirli süre sonra platform'u kapat
    /// </summary>
    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(platformCloseDelay);
        
        ClosePlatform();
    }
    
    /// <summary>
    /// Platform'u kapat
    /// </summary>
    private void ClosePlatform()
    {
        if (!isOpen) return;
        
        isOpen = false;
        isClosing = false;
        
        // Target platform'ı eski konumuna geri götür
        if (targetPlatform != null)
        {
            MovePlatformToOriginal();
        }
        
        // Robotları platformdan çıkar
        ExitRobotsFromPlatform();
        
        Debug.Log($"🚪 Platform {name} closed!");
        OnPlatformStateChanged?.Invoke(false);
    }
    
    /// <summary>
    /// Robotları yukarı doğru hareket ettir
    /// </summary>
    private void MoveRobotsToPlatform()
    {
        Vector3 checkPosition = transform.position;
        Collider2D[] nearbyRobots = Physics2D.OverlapCircleAll(checkPosition, detectionRange, robotLayerMask);
        
        robotsInPlatform.Clear();
        robotsInUpwardMovement.Clear();
        originalRobotGravity.Clear();
        
        foreach (var collider in nearbyRobots)
        {
            Robot robot = collider.GetComponent<Robot>();
            if (robot != null && robot.IsDeployed())
            {
                robotsInPlatform.Add(robot);
            }
        }
        
        // Countdown başlat
        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }
        countdownCoroutine = StartCoroutine(CountdownAndMoveRobots());
    }
    
    /// <summary>
    /// Robotları platformdan çıkar (artık yukarı çıkmayacaklar)
    /// </summary>
    private void ExitRobotsFromPlatform()
    {
        foreach (var robot in robotsInPlatform)
        {
            if (robot != null)
            {
                // Robot'u platform yanına taşı
                Vector3 exitPosition = transform.position + Vector3.right * 2f;
                robot.MoveToPosition(exitPosition);
            }
        }
        
        robotsInPlatform.Clear();
    }
    
    /// <summary>
    /// Countdown yapıp robotları hareket ettir
    /// </summary>
    private IEnumerator CountdownAndMoveRobots()
    {
        // Countdown text'i göster
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }
        
        // 3, 2, 1 countdown
        for (int i = 3; i >= 1; i--)
        {
            if (countdownText != null)
            {
                countdownText.text = i.ToString();
            }
            yield return new WaitForSeconds(countdownDelay / 3f); // countdownDelay'i 3'e böl
        }
        
        // "GO!" yazısı
        if (countdownText != null)
        {
            countdownText.text = "GO!";
        }
        yield return new WaitForSeconds(0.5f);
        
        // Countdown text'i gizle
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
        
        // Robotları hareket ettir
        StartRobotUpwardMovement();
        
        // Belirli süre sonra durdur
        yield return new WaitForSeconds(platformOpenTime);
        StopRobotUpwardMovement();
    }
    
    /// <summary>
    /// Robotları yukarı hareket ettirmeye başla
    /// </summary>
    private void StartRobotUpwardMovement()
    {
        foreach (var robot in robotsInPlatform)
        {
            if (robot != null)
            {
                robotsInUpwardMovement[robot] = true;
                robot.SetUpwardMovementMode(true); // Robot'u yukarı hareket moduna geçir
                
                // Robot'un gravity'sini değiştir
                Rigidbody2D rb = robot.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    // Orijinal gravity'yi sakla
                    originalRobotGravity[robot] = rb.gravityScale;
                    
                    // Gravity'yi değiştir (pozitif = yukarı çeker)
                    rb.gravityScale = robotGravityUp;
                    
                    Debug.Log($"🚀 Robot {robot.name}: Gravity changed from {originalRobotGravity[robot]} to {robotGravityUp}");
                }
                
                Debug.Log($"🚀 Robot {robot.name}: Started upward movement");
            }
        }
        
        // Robot hareket coroutine'ini başlat
        if (robotMovementCoroutine != null)
        {
            StopCoroutine(robotMovementCoroutine);
        }
        robotMovementCoroutine = StartCoroutine(RobotUpwardMovementCoroutine());
        
        Debug.Log($"🚀 Started upward movement for {robotsInPlatform.Count} robots");
    }
    
    /// <summary>
    /// Robotların yukarı hareketini durdur
    /// </summary>
    private void StopRobotUpwardMovement()
    {
        foreach (var robot in robotsInUpwardMovement.Keys.ToList())
        {
            if (robot != null)
            {
                robotsInUpwardMovement[robot] = false;
                robot.SetUpwardMovementMode(false); // Robot'u normal moda geçir
                
                // Robot'un gravity'sini orijinal değerine döndür
                Rigidbody2D rb = robot.GetComponent<Rigidbody2D>();
                if (rb != null && originalRobotGravity.ContainsKey(robot))
                {
                    rb.gravityScale = originalRobotGravity[robot];
                    Debug.Log($"🛑 Robot {robot.name}: Gravity restored to {originalRobotGravity[robot]}");
                }
                
                Debug.Log($"🛑 Robot {robot.name}: Stopped upward movement");
            }
        }
        
        // Robot hareket coroutine'ini durdur
        if (robotMovementCoroutine != null)
        {
            StopCoroutine(robotMovementCoroutine);
            robotMovementCoroutine = null;
        }
        
        robotsInUpwardMovement.Clear();
        originalRobotGravity.Clear();
        Debug.Log($"🛑 Stopped upward movement for all robots");
    }
    
    /// <summary>
    /// Robotları sürekli yukarı hareket ettiren coroutine
    /// </summary>
    private IEnumerator RobotUpwardMovementCoroutine()
    {
        while (robotsInUpwardMovement.Count > 0 && robotsInUpwardMovement.Values.Any(x => x))
        {
            foreach (var robot in robotsInUpwardMovement.Keys.ToList())
            {
                if (robot != null && robotsInUpwardMovement.ContainsKey(robot) && robotsInUpwardMovement[robot])
                {
                    Rigidbody2D rb = robot.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        // Yatay hızı sıfırla (sadece yukarı hareket)
                        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                        
                        // Gravity zaten yukarı çekiyor, ekstra kuvvet gerekmez
                        Debug.Log($"🚀 Robot {robot.name}: Moving upward with gravity {rb.gravityScale}");
                    }
                }
            }
            
            yield return new WaitForFixedUpdate();
        }
    }
    
    /// <summary>
    /// Target platform'ı hedef konuma hareket ettir
    /// </summary>
    private void MovePlatformToTarget()
    {
        if (isPlatformMoving) return;
        
        isPlatformMoving = true;
        platformMovementCoroutine = StartCoroutine(MovePlatformCoroutine(targetPlatformPosition));
    }
    
    /// <summary>
    /// Target platform'ı orijinal konumuna geri götür
    /// </summary>
    private void MovePlatformToOriginal()
    {
        if (isPlatformMoving) return;
        
        isPlatformMoving = true;
        platformMovementCoroutine = StartCoroutine(MovePlatformCoroutine(originalPlatformPosition));
    }
    
    /// <summary>
    /// Target platform hareket coroutine'i
    /// </summary>
    private IEnumerator MovePlatformCoroutine(Vector3 targetPosition)
    {
        Vector3 startPosition = targetPlatform.transform.position;
        float moveDuration = 1f; // Hareket süresi
        float elapsedTime = 0f;
        
        // Target platform'ı hareket ettir
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / moveDuration;
            t = Mathf.SmoothStep(0f, 1f, t); // Smooth hareket
            
            targetPlatform.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        
        targetPlatform.transform.position = targetPosition;
        isPlatformMoving = false;
        
        // Eğer hedef konuma gittiyse, belirli süre sonra geri dön
        if (targetPosition == targetPlatformPosition)
        {
            yield return new WaitForSeconds(platformOpenTime);
            MovePlatformToOriginal();
        }
        
        Debug.Log($"🏗️ Target Platform moved to {targetPosition}");
    }
    
    /// <summary>
    /// Robot sayısı yazısını güncelle
    /// </summary>
    private void UpdateRobotCountDisplay(int currentCount)
    {
        if (robotCountText != null && isEnabled)
        {
            robotCountText.text = $"{currentCount}/{requiredRobotCount}";
        }
    }
    
    /// <summary>
    /// Platform açık mı?
    /// </summary>
    public bool IsOpen() => isOpen;
    
    /// <summary>
    /// Platform aktif mi?
    /// </summary>
    public bool IsEnabled() => isEnabled;
    
    /// <summary>
    /// Platform içindeki robot sayısı
    /// </summary>
    public int GetRobotCount() => robotsInPlatform.Count;
    
    private void OnDrawGizmosSelected()
    {
        // Detection range'i göster
        Gizmos.color = isEnabled ? Color.green : Color.red;
        Vector3 checkPos = transform.position;
        Gizmos.DrawWireSphere(checkPos, detectionRange);
        
        // Platform durumunu göster
        Gizmos.color = isOpen ? Color.blue : Color.yellow;
        Gizmos.DrawWireCube(transform.position, Vector3.one);
        
        // Target platform hareket yönünü göster
        if (targetPlatform != null && Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(originalPlatformPosition, targetPlatformPosition);
            Gizmos.DrawWireCube(originalPlatformPosition, Vector3.one * 0.3f);
            Gizmos.DrawWireCube(targetPlatformPosition, Vector3.one * 0.3f);
        }
        
        // Target point'i göster
        if (targetPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(targetPoint.position, Vector3.one * 0.5f);
        }
        
        // Robot yukarı hareket yönünü göster
        if (isEnabled)
        {
            Gizmos.color = Color.yellow;
            Vector3 robotUpStart = transform.position;
            Vector3 robotUpEnd = robotUpStart + Vector3.up * 3f;
            Gizmos.DrawLine(robotUpStart, robotUpEnd);
            Gizmos.DrawWireCube(robotUpEnd, Vector3.one * 0.2f);
        }
        
        // Countdown text pozisyonunu göster
        if (countdownText != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(countdownText.transform.position, Vector3.one * 0.3f);
        }
        
        // Robot sayısını ve gravity ayarlarını göster
        if (Application.isPlaying)
        {
            Vector3 labelPos = transform.position + Vector3.up * 2f;
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(labelPos, $"{robotsInPlatform.Count}/{requiredRobotCount}");
            #endif
        }
    }
}
