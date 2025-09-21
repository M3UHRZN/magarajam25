using UnityEngine;

/// <summary>
/// Kutu itme/çekme sistemi
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class BoxPushPull : MonoBehaviour
{
    [Header("Push/Pull Settings")]
    [SerializeField] private float pushForce = 10f;
    [SerializeField] private float pullForce = 8f;
    [SerializeField] private float detectionRange = 1.5f;
    [SerializeField] private LayerMask boxLayerMask = 1;
    [SerializeField] private string boxTag = "Box";
    
    // Input sistemini kaldırdık - otomatik push/pull
    
    [Header("Visual Settings")]
    [SerializeField] private Transform detectionPoint;
    [SerializeField] private Color detectionColor = Color.blue;
    
    // Components
    private PlayerController playerController;
    private SpriteRenderer playerRenderer;
    
    // State
    private Box currentBox;
    private bool isPushing = false;
    private bool isPulling = false;
    
    // Events
    public System.Action<Box> OnBoxDetected;
    public System.Action<Box> OnBoxLost;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerRenderer = GetComponent<SpriteRenderer>();
        
        // Setup detection point
        if (detectionPoint == null)
        {
            GameObject detectionObj = new GameObject("BoxDetectionPoint");
            detectionObj.transform.SetParent(transform);
            detectionObj.transform.localPosition = new Vector3(0.8f, 0, 0);
            detectionPoint = detectionObj.transform;
        }
    }
    
    private void Update()
    {
        DetectBox();
        HandleAutomaticPushPull();
        UpdateVisuals();
    }
    
    #endregion
    
    #region Automatic Push/Pull
    
    private void HandleAutomaticPushPull()
    {
        if (currentBox == null) return;
        
        // Player hareket ediyorsa kutuyu it/çek
        Vector2 moveInput = playerController.Velocity;
        
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            // Player sağa gidiyorsa kutuyu sağa it
            if (moveInput.x > 0 && playerController.FacingRight)
            {
                StartPush();
                StopPull();
            }
            // Player sola gidiyorsa kutuyu sola it
            else if (moveInput.x < 0 && !playerController.FacingRight)
            {
                StartPush();
                StopPull();
            }
            else
            {
                StopPush();
                StopPull();
            }
        }
        else
        {
            StopPush();
            StopPull();
        }
    }
    
    #endregion
    
    #region Box Detection
    
    private void DetectBox()
    {
        // Player'ın baktığı yöne göre detection
        Vector2 detectionDirection = playerController.FacingRight ? Vector2.right : Vector2.left;
        Vector2 detectionOrigin = detectionPoint.position;
        
        // Raycast ile kutu tespiti
        RaycastHit2D hit = Physics2D.Raycast(detectionOrigin, detectionDirection, detectionRange, boxLayerMask);
        
        if (hit.collider != null && hit.collider.CompareTag(boxTag))
        {
            Box newBox = hit.collider.GetComponent<Box>();
            if (newBox != currentBox)
            {
                // Yeni kutu tespit edildi
                if (currentBox != null)
                {
                    OnBoxLost?.Invoke(currentBox);
                }
                
                currentBox = newBox;
                OnBoxDetected?.Invoke(currentBox);
                
                Debug.Log($"📦 Box detected: {currentBox.name}");
            }
        }
        else if (currentBox != null)
        {
            // Kutu kaybedildi
            OnBoxLost?.Invoke(currentBox);
            currentBox = null;
            
            // Push/Pull'u durdur
            StopPush();
            StopPull();
            
            Debug.Log("📦 Box lost");
        }
    }
    
    #endregion
    
    #region Push/Pull Actions
    
    private void StartPush()
    {
        if (currentBox == null || !currentBox.CanBePushed) return;
        
        isPushing = true;
        Debug.Log($"📦 Started pushing: {currentBox.name}");
    }
    
    private void StopPush()
    {
        if (!isPushing) return;
        
        isPushing = false;
        Debug.Log("📦 Stopped pushing");
    }
    
    private void StartPull()
    {
        if (currentBox == null || !currentBox.CanBePulled) return;
        
        isPulling = true;
        Debug.Log($"📦 Started pulling: {currentBox.name}");
    }
    
    private void StopPull()
    {
        if (!isPulling) return;
        
        isPulling = false;
        Debug.Log("📦 Stopped pulling");
    }
    
    private void FixedUpdate()
    {
        // Push/Pull kuvvetlerini uygula
        if (isPushing && currentBox != null)
        {
            Vector2 pushDirection = playerController.FacingRight ? Vector2.right : Vector2.left;
            currentBox.Push(pushDirection, pushForce);
        }
        
        if (isPulling && currentBox != null)
        {
            Vector2 pullDirection = playerController.FacingRight ? Vector2.left : Vector2.right;
            currentBox.Pull(pullDirection, pullForce);
        }
    }
    
    #endregion
    
    #region Visual Feedback
    
    private void UpdateVisuals()
    {
        if (playerRenderer == null) return;
        
        // Push/Pull durumuna göre renk değiştir
        if (isPushing)
        {
            playerRenderer.color = Color.green;
        }
        else if (isPulling)
        {
            playerRenderer.color = Color.red;
        }
        else
        {
            playerRenderer.color = Color.white;
        }
    }
    
    #endregion
    
    #region Public Interface
    
    public Box CurrentBox => currentBox;
    public bool IsPushing => isPushing;
    public bool IsPulling => isPulling;
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (detectionPoint == null) return;
        
        // Detection range
        Gizmos.color = detectionColor;
        Vector2 detectionOrigin = detectionPoint.position;
        Vector2 detectionDirection = playerController != null && playerController.FacingRight ? Vector2.right : Vector2.left;
        
        Gizmos.DrawRay(detectionOrigin, detectionDirection * detectionRange);
        
        // Detection point
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(detectionOrigin, 0.1f);
    }
    
    #endregion
}
