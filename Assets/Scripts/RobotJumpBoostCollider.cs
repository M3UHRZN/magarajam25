using UnityEngine;

/// <summary>
/// Görünmez collider that boosts player jump force when inside.
/// Activated by Robot Jump Boost chip.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class RobotJumpBoostCollider : MonoBehaviour
{
    [Header("Jump Boost Settings")]
    [SerializeField] private float jumpForceMultiplier = 2f;
    [SerializeField] private float colliderRadius = 1.5f;
    [SerializeField] private LayerMask playerLayer = -1; // Tüm layer'ları kabul et (test için)
    
    // Components
    private CircleCollider2D boostCollider;
    private PlayerController playerController;
    
    // State
    private bool isEnabled = false;
    private bool playerInside = false;
    private float originalJumpForce;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        boostCollider = GetComponent<CircleCollider2D>();
        boostCollider.isTrigger = true;
        boostCollider.radius = colliderRadius;
        
        // Start disabled
        boostCollider.enabled = false;
        
        // Make invisible
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }
    
    private void Start()
    {
        // Find player controller
        playerController = FindFirstObjectByType<PlayerController>();
        
        if (playerController != null)
        {
            // Store original jump force
            originalJumpForce = playerController.jumpForce;
        }
    }
    
    #endregion
    
    #region Collision Detection
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isEnabled) return;
        
        Debug.Log($"🔍 RobotJumpBoost: OnTriggerEnter2D - Object: {other.name}, Layer: {other.gameObject.layer}, Tag: {other.tag}");
        
        // Check if it's player and get PlayerController
        PlayerController enteredPlayerController = other.GetComponent<PlayerController>();
        bool isPlayerLayer = ((1 << other.gameObject.layer) & playerLayer) != 0;
        
        if (enteredPlayerController != null || isPlayerLayer)
        {
            if (enteredPlayerController != null)
            {
                playerController = enteredPlayerController;
                playerInside = true;
                ApplyJumpBoost(true);
                
                Debug.Log($"🚀 Player entered Robot Jump Boost area! Jump force boosted by {jumpForceMultiplier}x");
            }
            else
            {
                Debug.Log($"⚠️ Player layer detected but no PlayerController found on {other.name}");
            }
        }
        else
        {
            Debug.Log($"❌ Not player object. Layer check: {isPlayerLayer}, PlayerController: {enteredPlayerController != null}");
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!isEnabled) return;
        
        Debug.Log($"🔍 RobotJumpBoost: OnTriggerExit2D - Object: {other.name}");
        
        // Check if it's the same player that entered
        PlayerController exitedPlayerController = other.GetComponent<PlayerController>();
        bool isPlayerLayer = ((1 << other.gameObject.layer) & playerLayer) != 0;
        
        if (exitedPlayerController != null || isPlayerLayer)
        {
            if (exitedPlayerController != null && exitedPlayerController == playerController)
            {
                playerInside = false;
                ApplyJumpBoost(false);
                playerController = null;
                
                Debug.Log($"🚀 Player exited Robot Jump Boost area! Jump force restored");
            }
        }
    }
    
    #endregion
    
    #region Boost Application
    
    private void ApplyJumpBoost(bool apply)
    {
        if (playerController == null) return;
        
        if (apply)
        {
            // Increase jump force
            playerController.jumpForce = originalJumpForce * jumpForceMultiplier;
        }
        else
        {
            // Restore original jump force
            playerController.jumpForce = originalJumpForce;
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Enable/disable the boost collider
    /// </summary>
    public void SetEnabled(bool enabled)
    {
        isEnabled = enabled;
        boostCollider.enabled = enabled;
        
        if (!enabled && playerInside)
        {
            // If disabling while player is inside, restore original values
            ApplyJumpBoost(false);
            playerInside = false;
        }
        
        Debug.Log($"🚀 Robot Jump Boost Collider {(enabled ? "enabled" : "disabled")}");
    }
    
    /// <summary>
    /// Set jump force multiplier
    /// </summary>
    public void SetMultiplier(float multiplier)
    {
        jumpForceMultiplier = multiplier;
        
        // If player is currently inside, update the boost
        if (playerInside && playerController != null)
        {
            ApplyJumpBoost(true);
        }
    }
    
    /// <summary>
    /// Set collider radius
    /// </summary>
    public void SetRadius(float radius)
    {
        colliderRadius = radius;
        if (boostCollider != null)
        {
            boostCollider.radius = radius;
        }
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (!isEnabled) return;
        
        // Draw boost area
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, colliderRadius);
        
        // Draw center point
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
    }
    
    #endregion
}
