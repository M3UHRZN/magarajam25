using UnityEngine;
using System.Collections;

/// <summary>
/// Robot collectible that players can pick up to add to their robot collection.
/// Handles collision detection and robot collection logic.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class RobotPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private bool autoCollect = true;
    [SerializeField] private float collectRadius = 1f;
    [SerializeField] private LayerMask playerLayer = 0;
    
    [Header("Visual Effects")]
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float collectAnimationDuration = 0.5f;
    
    [Header("Animation")]
    [SerializeField] private bool floatAnimation = true;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatHeight = 0.3f;
    
    // Components
    private RobotManager robotManager;
    private AudioSource audioSource;
    private Collider2D pickupCollider;
    private PlayerController playerController;
    
    // State
    private bool isCollected = false;
    private Vector3 startPosition;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        robotManager = FindFirstObjectByType<RobotManager>();
        playerController = FindFirstObjectByType<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        pickupCollider = GetComponent<Collider2D>();
        
        startPosition = transform.position;
        
        // Setup as trigger
        pickupCollider.isTrigger = true;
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
        
        // Check if player touched the pickup
        if (((1 << other.gameObject.layer) & playerLayer) != 0 || other.GetComponent<PlayerController>() != null)
        {
            CollectRobot();
        }
    }
    
    #endregion
    
    #region Collection Logic
    
    /// <summary>
    /// Collect this robot pickup
    /// </summary>
    public void CollectRobot()
    {
        if (isCollected) return;
        
        if (robotManager == null)
        {
            robotManager = FindFirstObjectByType<RobotManager>();
            if (robotManager == null)
            {
                Debug.LogError("No RobotManager found! Cannot collect robot.");
                return;
            }
        }
        
        // Try to collect the robot
        bool collected = robotManager.CollectRobot();
        
        if (collected)
        {
            isCollected = true;
            PlayCollectionEffects();
            StartCollectionAnimation();
        }
        else
        {
            Debug.Log("Robot collection failed - player may already have maximum robots");
        }
    }
    
    #endregion
    
    #region Visual Effects
    
    private void PlayCollectionEffects()
    {
        // Play sound effect using player's audio source
        if (collectSound != null)
        {
            if (playerController != null)
            {
                AudioSource playerAudioSource = playerController.GetComponent<AudioSource>();
                if (playerAudioSource != null)
                {
                    playerAudioSource.PlayOneShot(collectSound);
                }
                else
                {
                    Debug.LogWarning("Player AudioSource not found, using pickup's AudioSource");
                    if (audioSource != null)
                        audioSource.PlayOneShot(collectSound);
                }
            }
            else
            {
                Debug.LogWarning("PlayerController not found, using pickup's AudioSource");
                if (audioSource != null)
                    audioSource.PlayOneShot(collectSound);
            }
        }
        
        // Spawn particle effect
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
    }
    
    private void StartCollectionAnimation()
    {
        // Disable collider
        if (pickupCollider != null)
            pickupCollider.enabled = false;
        
        // Start simple scale animation (without LeanTween dependency)
        StartCoroutine(ScaleDownAnimation());
        
        // Fade out if has renderer
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            StartCoroutine(FadeOutAnimation(spriteRenderer));
        }
        
        // Move upward
        StartCoroutine(MoveUpAnimation());
        
        // Destroy after animation
        Destroy(gameObject, collectAnimationDuration + 0.1f);
    }
    
    private void HandleFloatAnimation()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
    
    // Animation coroutines (replacing LeanTween)
    private System.Collections.IEnumerator ScaleDownAnimation()
    {
        Vector3 originalScale = transform.localScale;
        float elapsed = 0f;
        
        while (elapsed < collectAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / collectAnimationDuration;
            float scale = Mathf.Lerp(1f, 0f, progress);
            transform.localScale = originalScale * scale;
            yield return null;
        }
    }
    
    private System.Collections.IEnumerator FadeOutAnimation(SpriteRenderer renderer)
    {
        Color originalColor = renderer.color;
        float elapsed = 0f;
        
        while (elapsed < collectAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / collectAnimationDuration;
            float alpha = Mathf.Lerp(1f, 0f, progress);
            renderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
    }
    
    private System.Collections.IEnumerator MoveUpAnimation()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * 1f;
        float elapsed = 0f;
        
        while (elapsed < collectAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / collectAnimationDuration;
            transform.position = Vector3.Lerp(startPos, endPos, progress);
            yield return null;
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Check if this pickup has been collected
    /// </summary>
    public bool IsCollected() => isCollected;
    
    /// <summary>
    /// Manually trigger collection (for switch-activated pickups, etc.)
    /// </summary>
    public void TriggerCollection()
    {
        if (!isCollected)
            CollectRobot();
    }
    
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Draw collection radius
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, collectRadius);
        
        // Draw float animation range
        if (floatAnimation)
        {
            Gizmos.color = Color.yellow;
            Vector3 floatStart = Application.isPlaying ? startPosition : transform.position;
            Gizmos.DrawLine(floatStart + Vector3.up * floatHeight, floatStart - Vector3.up * floatHeight);
        }
    }
    
    #endregion
}
