using UnityEngine;

/// <summary>
/// Mario Goomba benzeri basit düşman controller'ı
/// Sağa-sola hareket eder, duvar ve platform kontrolü yapar
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private bool startFacingRight = true; // Başlangıç yönü
    
    [Header("Detection Settings")]
    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private float groundCheckDistance = 0.8f;
    [SerializeField] private LayerMask wallLayerMask = 1;
    [SerializeField] private LayerMask groundLayerMask = 1;
    [SerializeField] private float turnCooldown = 0.5f; // Dönme cooldown süresi
    
    [Header("Detection Points")]
    [SerializeField] private Transform wallCheckPoint;
    [SerializeField] private Transform groundCheckPoint;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // Components
    private Rigidbody2D rb;
    private Collider2D col;
    
    // Movement
    private float currentSpeed = 0f;
    private bool facingRight = true;
    private Vector2 moveDirection = Vector2.right;
    
    // Turn cooldown to prevent rapid flipping
    private float lastTurnTime = 0f;
    
    // Animation Hash IDs
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");
    
    // States
    private bool isAlive = true;
    private bool isMoving = true;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Get components
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
        // Auto-assign if not set
        if (animator == null)
            animator = GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Setup detection points if not assigned
        SetupDetectionPoints();
        
        // Setup physics
        SetupPhysics();
    }
    
    private void Start()
    {
        // Başlangıç yönünü ayarla
        SetInitialDirection();
        
        // Start moving
        StartMoving();
    }
    
    private void Update()
    {
        if (!isAlive || !isMoving) return;
        
        UpdateMovement();
        CheckForObstacles();
        UpdateAnimations();
    }
    
    #endregion
    
    #region Setup
    
    private void SetupDetectionPoints()
    {
        // Wall check point
        if (wallCheckPoint == null)
        {
            GameObject wallCheck = new GameObject("WallCheckPoint");
            wallCheck.transform.SetParent(transform);
            wallCheck.transform.localPosition = new Vector3(0.3f, 0f, 0f);
            wallCheckPoint = wallCheck.transform;
        }
        
        // Ground check point
        if (groundCheckPoint == null)
        {
            GameObject groundCheck = new GameObject("GroundCheckPoint");
            groundCheck.transform.SetParent(transform);
            groundCheck.transform.localPosition = new Vector3(0.3f, -0.5f, 0f);
            groundCheckPoint = groundCheck.transform;
        }
    }
    
    private void SetInitialDirection()
    {
        // Başlangıç yönünü ayarla
        facingRight = startFacingRight;
        moveDirection = startFacingRight ? Vector2.right : Vector2.left;
        
        // Sprite'ı doğru yönde çevir
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !facingRight;
        }
        
        
        Debug.Log($"🤖 Enemy {name} initialized facing {(facingRight ? "RIGHT" : "LEFT")}");
    }
    
    private void SetupPhysics()
    {
        if (rb != null)
        {
            rb.freezeRotation = true; // Dönmeyi engelle
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // Smooth collision
        }
    }
    
    #endregion
    
    #region Movement
    
    private void StartMoving()
    {
        // Random direction başlangıçta
        if (Random.Range(0, 2) == 0)
        {
            TurnLeft();
        }
        else
        {
            TurnRight();
        }
        
        Debug.Log($"🤖 Enemy {name} started moving {moveDirection}");
    }
    
    private void UpdateMovement()
    {
        if (!isMoving) return;
        
        // Hızı yavaş yavaş artır
        currentSpeed = Mathf.MoveTowards(currentSpeed, moveSpeed, acceleration * Time.deltaTime);
        
        // Hareket et
        rb.linearVelocity = new Vector2(currentSpeed * moveDirection.x, rb.linearVelocity.y);
    }
    
    private void TurnLeft()
    {
        moveDirection = Vector2.left;
        facingRight = false;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
        }
        
        
        Debug.Log($"🤖 Enemy {name} turned LEFT");
    }
    
    private void TurnRight()
    {
        moveDirection = Vector2.right;
        facingRight = true;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = false;
        }
        
        
        Debug.Log($"🤖 Enemy {name} turned RIGHT");
    }
    
    #endregion
    
    #region Detection
    
    private void CheckForObstacles()
    {
        // Duvar kontrolü
        if (CheckWall())
        {
            Debug.Log($"🤖 Enemy {name} - Wall detected, turning around");
            TurnAround();
            return;
        }
        
        // Platform kontrolü
        if (!CheckGround())
        {
            Debug.Log($"🤖 Enemy {name} - No ground detected, turning around");
            TurnAround();
            return;
        }
    }
    
    private bool CheckWall()
    {
        if (wallCheckPoint == null) return false;
        
        // Duvar kontrolü için raycast
        Vector2 rayDirection = facingRight ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(wallCheckPoint.position, rayDirection, wallCheckDistance, wallLayerMask);
        
        // Kendi collider'ını ignore et
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            return false;
        }
        
        // Debug ray
        Debug.DrawRay(wallCheckPoint.position, rayDirection * wallCheckDistance, hit.collider != null ? Color.red : Color.green);
        
        if (hit.collider != null)
        {
            Debug.Log($"🤖 Enemy {name} detected wall: {hit.collider.name}");
            return true;
        }
        
        return false;
    }
    
    private bool CheckGround()
    {
        if (groundCheckPoint == null) return true; // Güvenlik için true döndür
        
        // Platform kontrolü için raycast
        Vector2 rayDirection = Vector2.down;
        RaycastHit2D hit = Physics2D.Raycast(groundCheckPoint.position, rayDirection, groundCheckDistance, groundLayerMask);
        
        // Kendi collider'ını ignore et
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            return true; // Güvenlik için true döndür
        }
        
        // Debug ray
        Debug.DrawRay(groundCheckPoint.position, rayDirection * groundCheckDistance, hit.collider != null ? Color.green : Color.red);
        
        if (hit.collider != null)
        {
            Debug.Log($"🤖 Enemy {name} ground check: {hit.collider.name}");
            return true;
        }
        
        Debug.Log($"🤖 Enemy {name} no ground detected - turning around");
        return false;
    }
    
    private void TurnAround()
    {
        // Cooldown kontrolü
        if (Time.time - lastTurnTime < turnCooldown)
        {
            Debug.Log($"🚫 Enemy {name} turn on cooldown ({(turnCooldown - (Time.time - lastTurnTime)):F2}s remaining), ignoring turn request");
            return;
        }
        
        lastTurnTime = Time.time;
        
        if (facingRight)
        {
            TurnLeft();
        }
        else
        {
            TurnRight();
        }
    }
    
    #endregion
    
    #region Animation
    
    private void UpdateAnimations()
    {
        if (animator == null) return;
        
        // Walking animation
        animator.SetBool(IsWalkingHash, isMoving && currentSpeed > 0.1f);
        
        // Death animation
        animator.SetBool(IsDeadHash, !isAlive);
    }
    
    #endregion
    
    #region Death System
    
    /// <summary>
    /// Düşmanı öldür (Mario'da olduğu gibi)
    /// </summary>
    public void Kill()
    {
        if (!isAlive) return;
        
        isAlive = false;
        isMoving = false;
        
        // Physics'i durdur
        rb.linearVelocity = Vector2.zero;
        
        // Collider'ı devre dışı bırak
        if (col != null)
            col.enabled = false;
        
        // Animasyonu güncelle
        UpdateAnimations();
        
        Debug.Log($"💀 Enemy {name} killed!");
        
        // 2 saniye sonra yok et
        Destroy(gameObject, 2f);
    }
    
    /// <summary>
    /// Düşman canlı mı?
    /// </summary>
    public bool IsAlive => isAlive;
    
    #endregion
    
    #region Collision Detection
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player ile çarpışma
        if (other.CompareTag("Player"))
        {
            // Player'ın altından mı geldi kontrol et
            if (other.transform.position.y > transform.position.y)
            {
                // Player düşmanın üstüne bastı - düşmanı öldür
                Kill();
            }
            else
            {
                // Player'a zarar ver (bu kısım PlayerController'da handle edilecek)
                Debug.Log($"💥 Enemy {name} damaged player!");
            }
        }
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Wall check gizmos
        if (wallCheckPoint != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 wallCheckEnd = wallCheckPoint.position + (facingRight ? Vector3.right : Vector3.left) * wallCheckDistance;
            Gizmos.DrawLine(wallCheckPoint.position, wallCheckEnd);
        }
        
        // Ground check gizmos
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.blue;
            Vector3 groundCheckEnd = groundCheckPoint.position + Vector3.down * groundCheckDistance;
            Gizmos.DrawLine(groundCheckPoint.position, groundCheckEnd);
        }
    }
    
    #endregion
}
