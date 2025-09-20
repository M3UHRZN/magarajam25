using UnityEngine;

/// <summary>
/// 3D dünyada kameranın hareketine göre katmanı parallax hızında kaydırır.
/// Z derinliği kullanarak otomatik parallax hesabı yapar.
/// </summary>
[ExecuteAlways]
public class ParallaxLayer : MonoBehaviour
{
    [Header("References")]
    public Transform targetCamera; // Boş bırakılırsa otomatik Camera.main

    [Header("3D Parallax Settings")] 
    [Tooltip("Bu katmanın Z derinliği (pozitif = arkada, negatif = önde). Otomatik parallax hesaplanır.")]
    public float depthDistance = 5f;
    
    [Tooltip("Manuel parallax çarpanları kullan (otomatik Z hesabı yerine)")]
    public bool useManualMultipliers = false;
    
    [Tooltip("Manuel yatay kayma çarpanı (sadece useManualMultipliers=true ise)")]
    [Range(0f, 1f)] public float parallaxMultiplierX = 0.3f;

    [Tooltip("Manuel dikey kayma çarpanı (sadece useManualMultipliers=true ise)")]
    [Range(0f, 1f)] public float parallaxMultiplierY = 0.0f;

    [Header("Mouse Parallax (Menü İçin)")]
    [Tooltip("Aktifken katman, fare konumuna göre kayar (menüler için ideal)")]
    public bool useMouseParallax = false;
    [Tooltip("Fareye göre maksimum yatay sapma (dünya birimi)")]
    public float mouseAmplitudeX = 1.5f;
    [Tooltip("Fareye göre maksimum dikey sapma (dünya birimi)")]
    public float mouseAmplitudeY = 0.8f;
    [Tooltip("Fare takibi yumuşatma hızı")]
    [Range(0.1f, 20f)] public float mouseFollowSpeed = 6f;

    [Header("Infinite Scroll (Opsiyonel)")]
    public bool infiniteScrollX = false;
    public bool infiniteScrollY = false;

    private Vector3 _initialPosition;
    private Vector3 _initialCameraPosition;
    private float _textureUnitSizeX;
    private float _textureUnitSizeY;
    private float _calculatedParallaxX;
    private float _calculatedParallaxY;
    
    [Header("Debug Info")]
    [SerializeField] private bool showDebugInfo = false;

    private void OnEnable()
    {
        EnsureCamera();
        CacheTextureUnitSizes();
        InitializeParallax();
    }
    
    private void InitializeParallax()
    {
        _initialPosition = transform.position;
        
        if (targetCamera != null)
        {
            _initialCameraPosition = targetCamera.position;
        }
        
        // Z derinliğine göre otomatik parallax hesabı
        CalculateParallaxMultipliers();
        
        // Z pozisyonunu ayarla
        SetZPosition();
        
        if (showDebugInfo)
        {
            Debug.Log($"[{gameObject.name}] Parallax initialized - Depth: {depthDistance}, " +
                     $"ParallaxX: {_calculatedParallaxX:F3}, ParallaxY: {_calculatedParallaxY:F3}");
        }
    }
    
    private void CalculateParallaxMultipliers()
    {
        if (useManualMultipliers)
        {
            _calculatedParallaxX = parallaxMultiplierX;
            _calculatedParallaxY = parallaxMultiplierY;
        }
        else
        {
            // 3D derinlik tabanlı otomatik hesaplama
            // Daha uzak objeler daha yavaş hareket eder
            float baseCameraZ = targetCamera != null ? targetCamera.position.z : 0f;
            float relativeDepth = depthDistance - baseCameraZ;
            
            // Parallax faktörü: uzak objeler için küçük değer (yavaş hareket)
            float depthFactor = Mathf.Clamp01(1f - (Mathf.Abs(relativeDepth) / 50f));
            
            _calculatedParallaxX = depthFactor;
            _calculatedParallaxY = depthFactor * 0.5f; // Y ekseninde daha az hareket
        }
    }
    
    private void SetZPosition()
    {
        // Z pozisyonunu derinlik mesafesine ayarla
        Vector3 pos = transform.position;
        pos.z = _initialPosition.z + depthDistance;
        transform.position = pos;
    }

    private void LateUpdate()
    {
        EnsureCamera();
        if (targetCamera == null) return;

        if (useMouseParallax)
        {
            UpdateMouseParallax();
            return;
        }

        UpdateCameraParallax();
        HandleInfiniteScroll();
    }
    
    private void UpdateMouseParallax()
    {
        // Ekran merkezine göre -1..1 aralığında normlanmış fare konumu
        Vector3 mouse = Input.mousePosition;
        Vector2 viewport = new Vector2(
            Mathf.Clamp01(mouse.x / Mathf.Max(1f, Screen.width)),
            Mathf.Clamp01(mouse.y / Mathf.Max(1f, Screen.height))
        );
        Vector2 centered = (viewport - new Vector2(0.5f, 0.5f)) * 2f; // -1..1

        float offsetX = centered.x * mouseAmplitudeX * _calculatedParallaxX;
        float offsetY = centered.y * mouseAmplitudeY * _calculatedParallaxY;
        
        Vector3 targetPos = new Vector3(
            _initialPosition.x + offsetX, 
            _initialPosition.y + offsetY, 
            _initialPosition.z + depthDistance
        );
        
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * mouseFollowSpeed);
    }
    
    private void UpdateCameraParallax()
    {
        // Kamera hareketine göre parallax
        Vector3 cameraDelta = targetCamera.position - _initialCameraPosition;
        
        Vector3 parallaxOffset = new Vector3(
            cameraDelta.x * _calculatedParallaxX,
            cameraDelta.y * _calculatedParallaxY,
            0f
        );
        
        Vector3 newPosition = new Vector3(
            _initialPosition.x + parallaxOffset.x,
            _initialPosition.y + parallaxOffset.y,
            _initialPosition.z + depthDistance
        );
        
        transform.position = newPosition;
        
        if (showDebugInfo && Time.frameCount % 60 == 0) // Her saniye debug
        {
            Debug.Log($"[{gameObject.name}] Camera Delta: {cameraDelta}, Parallax Offset: {parallaxOffset}, Final Pos: {newPosition}");
        }
    }
    
    private void HandleInfiniteScroll()
    {
        if (infiniteScrollX)
        {
            if (Mathf.Abs(targetCamera.position.x - transform.position.x) >= _textureUnitSizeX)
            {
                float offsetX = (targetCamera.position.x - transform.position.x) % _textureUnitSizeX;
                Vector3 pos = transform.position;
                pos.x = targetCamera.position.x + offsetX;
                transform.position = pos;
                
                // Initial position'u da güncelle ki parallax bozulmasın
                _initialPosition.x = pos.x - (targetCamera.position.x - _initialCameraPosition.x) * _calculatedParallaxX;
            }
        }

        if (infiniteScrollY)
        {
            if (Mathf.Abs(targetCamera.position.y - transform.position.y) >= _textureUnitSizeY)
            {
                float offsetY = (targetCamera.position.y - transform.position.y) % _textureUnitSizeY;
                Vector3 pos = transform.position;
                pos.y = targetCamera.position.y + offsetY;
                transform.position = pos;
                
                // Initial position'u da güncelle ki parallax bozulmasın
                _initialPosition.y = pos.y - (targetCamera.position.y - _initialCameraPosition.y) * _calculatedParallaxY;
            }
        }
    }

    private void EnsureCamera()
    {
        if (targetCamera == null)
        {
            Camera cam = Camera.main;
            if (cam != null) targetCamera = cam.transform;
        }
    }

    private void CacheTextureUnitSizes()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Sprite sprite = sr.sprite;
            _textureUnitSizeX = sprite.bounds.size.x * Mathf.Abs(transform.localScale.x);
            _textureUnitSizeY = sprite.bounds.size.y * Mathf.Abs(transform.localScale.y);
        }
        else
        {
            // Varsayılan makul değerler (infinite scroll kapalıysa önemli değil)
            _textureUnitSizeX = 10f;
            _textureUnitSizeY = 10f;
        }
    }
    
    /// <summary>
    /// Parallax'i başlangıç pozisyonuna sıfırla
    /// </summary>
    [ContextMenu("Reset Parallax Position")]
    public void ResetParallaxPosition()
    {
        if (targetCamera != null)
        {
            _initialCameraPosition = targetCamera.position;
        }
        
        transform.position = new Vector3(_initialPosition.x, _initialPosition.y, _initialPosition.z + depthDistance);
        
        Debug.Log($"[{gameObject.name}] Parallax position reset to initial state");
    }
    
    /// <summary>
    /// Derinlik mesafesini değiştir ve parallax'i yeniden hesapla
    /// </summary>
    public void SetDepthDistance(float newDepth)
    {
        depthDistance = newDepth;
        CalculateParallaxMultipliers();
        SetZPosition();
    }
    
    /// <summary>
    /// Debug bilgilerini göster
    /// </summary>
    [ContextMenu("Show Debug Info")]
    public void ShowDebugInfo()
    {
        Debug.Log("=== PARALLAX DEBUG ===");
        Debug.Log($"GameObject: {gameObject.name}");
        Debug.Log($"Depth Distance: {depthDistance}");
        Debug.Log($"Use Manual Multipliers: {useManualMultipliers}");
        Debug.Log($"Calculated Parallax X: {_calculatedParallaxX:F3}");
        Debug.Log($"Calculated Parallax Y: {_calculatedParallaxY:F3}");
        Debug.Log($"Initial Position: {_initialPosition}");
        Debug.Log($"Current Position: {transform.position}");
        Debug.Log($"Initial Camera Position: {_initialCameraPosition}");
        
        if (targetCamera != null)
        {
            Debug.Log($"Current Camera Position: {targetCamera.position}");
            Vector3 cameraDelta = targetCamera.position - _initialCameraPosition;
            Debug.Log($"Camera Delta: {cameraDelta}");
        }
        else
        {
            Debug.LogWarning("Target Camera is null!");
        }
    }
}


