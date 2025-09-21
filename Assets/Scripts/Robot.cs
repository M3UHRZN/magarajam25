using UnityEngine;

/// <summary>
/// Individual robot companion that can be controlled by the player.
/// Handles movement, states, interactions, and chip-based abilities.
/// 
/// Features:
/// - Simple pathfinding and movement
/// - State management (Idle, Moving, Interacting)
/// - Ability to press switches and interact with objects
/// - Expandable for chip-based abilities
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Robot : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float stoppingDistance = 0.1f;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 1f;
    [SerializeField] private LayerMask interactableLayer = 0;
    
    [Header("Chip Boost Colliders")]
    [SerializeField] private RobotJumpBoostCollider jumpBoostCollider;
    [SerializeField] private RobotSpeedBoostCollider speedBoostCollider;
    
    
    // Components
    private Rigidbody2D rb;
    private RobotManager robotManager;
    
    // Movement
    private Vector3 targetPosition;
    private bool hasTarget = false;
    private bool isDeployed = false;
    private float currentSpeed = 0f;
    private bool facingRight = true;
    
    // State Management
    public enum RobotState
    {
        Idle,
        Moving,
        Interacting,
        Falling,        // Düşme durumu (gravity < 1)
        InUpwardMovement // Yukarı hareket modunda (platform chip'i için)
    }
    
    [Header("State Info")]
    [SerializeField] private RobotState currentState = RobotState.Idle;
    [SerializeField] private int robotId = 0;
    
    [Header("Recall System")]
    [SerializeField] private float recallSpeed = 8f;
    [SerializeField] private float recallRange = 2f; // Player'a bu mesafede gelince toplanır
    [SerializeField] private float recallScaleSpeed = 3f; // Küçülme hızı
    private bool isRecalling = false;
    private Transform recallTarget = null;
    private Vector3 originalScale;
    
    [Header("Collision Avoidance")]
    [SerializeField] private float avoidanceRange = 1.5f; // Diğer robotlardan kaçınma mesafesi
    [SerializeField] private float avoidanceForce = 2f; // Kaçınma kuvveti
    
    [Header("Fall Detection")]
    [SerializeField] private float fallThreshold = 1f; // Gravity bu değerin altındaysa fall animasyonu
    [SerializeField] private float gravityCheckInterval = 0.1f; // Gravity kontrol aralığı
    private float lastGravityCheck = 0f;
    
    
    // Animation Hash IDs
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int MovingHash = Animator.StringToHash("Moving");
    private static readonly int InteractingHash = Animator.StringToHash("Interacting");
    private static readonly int FallHash = Animator.StringToHash("Fall");
    
    // Events
    public System.Action<Robot, RobotState> OnStateChanged;
    public System.Action<Robot, GameObject> OnInteractionComplete;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Robot tag'ini otomatik ayarla
        if (!gameObject.CompareTag("Robot"))
        {
            gameObject.tag = "Robot";
            Debug.Log($"🤖 Robot {robotId} tag set to 'Robot'");
        }
        
        // Find components but don't setup physics yet
        rb = GetComponent<Rigidbody2D>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            
            
        Debug.Log($"🤖 Robot Awake - Components found: RB={rb != null}, Animator={animator != null}, SpriteRenderer={spriteRenderer != null}");
    }
    
    private void OnEnable()
    {
        // This is called when GameObject becomes active
        Debug.Log($"🤖 Robot OnEnable - Setting up physics for {name}");
        
        // CRITICAL: Restore scale first!
        if (originalScale != Vector3.zero)
        {
            transform.localScale = originalScale;
            Debug.Log($"🤖 Scale restored to: {originalScale}");
        }
        else
        {
            // If originalScale is zero, set a default scale
            transform.localScale = Vector3.one;
            originalScale = Vector3.one;
            Debug.Log($"🤖 Scale set to default: {Vector3.one}");
        }
        
        SetupPhysics();
    }
    
    private void OnDisable()
    {
        // This is called when GameObject becomes inactive
        Debug.Log($"🤖 Robot OnDisable - {name} deactivated");
    }
    
    private void Start()
    {
        targetPosition = transform.position;
        hasTarget = false;
        currentSpeed = 0f;
        ChangeState(RobotState.Idle);
        
        // Set robot layer to avoid collision with other robots
        gameObject.layer = LayerMask.NameToLayer("Robot");
        
        // Save original scale for recall animation - ensure it's not zero
        if (transform.localScale != Vector3.zero)
        {
            originalScale = transform.localScale;
        }
        else
        {
            originalScale = Vector3.one; // Default scale if current is zero
            transform.localScale = Vector3.one;
        }
        
        Debug.Log($"Robot initialized on layer: {gameObject.layer}, Scale: {originalScale}");
    }
    
    /// <summary>
    /// Setup physics components properly
    /// </summary>
    public void SetupPhysics()
    {
        // Re-find components in case they were lost
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
            Debug.Log($"🤖 Re-found Rigidbody2D: {rb != null}");
        }
        
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            Debug.Log($"🤖 Re-found SpriteRenderer: {spriteRenderer != null}");
        }
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 1f;
            rb.freezeRotation = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            
            // Ensure collider is enabled
            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = true;
                Debug.Log($"🤖 Collider2D enabled: {collider.enabled}, isTrigger: {collider.isTrigger}");
            }
            else
            {
                Debug.LogError($"❌ Collider2D is NULL on {name}!");
            }
            
            Debug.Log($"🤖 Physics setup complete - BodyType: {rb.bodyType}, GravityScale: {rb.gravityScale}, Velocity: {rb.linearVelocity}");
        }
        else
        {
            Debug.LogError($"❌ Rigidbody2D is NULL on {name}!");
        }
    }
    
    private void Update()
    {
        if (isRecalling)
        {
            UpdateRecallMovement();
        }
        else
        {
            UpdateMovement();
            UpdateState();
            CheckForInteractions();
            CheckFallCondition(); // Gravity kontrolü ekle
        }
        HandleAnimations();
    }
    
    #endregion
    
    #region Recall System
    
    /// <summary>
    /// Start recalling robot to target position
    /// </summary>
    public void StartRecall(Transform target)
    {
        // Only start recall if robot is deployed and not already recalling
        if (!isDeployed)
        {
            Debug.Log($"🤖 Robot {robotId} cannot start recall - not deployed!");
            return;
        }
        
        if (isRecalling)
        {
            Debug.Log($"🤖 Robot {robotId} already recalling!");
            return;
        }
        
        isRecalling = true;
        recallTarget = target;
        ChangeState(RobotState.Moving);
        
        Debug.Log($"🤖 Robot {robotId} starting recall to {target.name}");
    }
    
    /// <summary>
    /// Stop recall and return to normal behavior
    /// </summary>
    public void StopRecall()
    {
        if (isRecalling)
        {
            Debug.Log($"🤖 Robot {robotId} stopping recall (was recalling: {isRecalling})");
        }
        
        isRecalling = false;
        recallTarget = null;
        
        // Reset scale to original
        transform.localScale = originalScale;
        
        // Stop any movement
        rb.linearVelocity = Vector2.zero;
        
        ChangeState(RobotState.Idle);
        
        Debug.Log($"🤖 Robot {robotId} stopped recall - now in Idle state");
    }
    
    /// <summary>
    /// Update recall movement towards target
    /// </summary>
    private void UpdateRecallMovement()
    {
        if (recallTarget == null)
        {
            StopRecall();
            return;
        }
        
        Vector2 direction = (recallTarget.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, recallTarget.position);
        
        // Check if close enough to be collected
        if (distance <= recallRange)
        {
            CompleteRecall();
            return;
        }
        
        // Move towards target with increasing speed as getting closer
        float speedMultiplier = Mathf.Clamp(2f - (distance / 5f), 1f, 2f);
        rb.linearVelocity = direction * recallSpeed * speedMultiplier;
        
        // Scale down as getting closer to player (suction effect)
        float scaleMultiplier = Mathf.Clamp(distance / 5f, 0.3f, 1f);
        transform.localScale = originalScale * scaleMultiplier;
        
        // Update sprite direction
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction.x < 0;
        }
    }
    
    /// <summary>
    /// Complete recall process
    /// </summary>
    private void CompleteRecall()
    {
        Debug.Log($"Robot {robotId} completed recall - collected!");
        
        // Stop movement
        rb.linearVelocity = Vector2.zero;
        
        // Notify robot manager that this robot is collected
        if (robotManager != null)
        {
            robotManager.OnRobotRecalled(this);
        }
        
        // Hide robot (it will be moved to collected list)
        gameObject.SetActive(false);
    }
    
    #endregion
    
    #region Initialization
    
    /// <summary>
    /// Initialize robot with manager reference and ID
    /// </summary>
    public void Initialize(RobotManager manager, int id)
    {
        robotManager = manager;
        robotId = id;
        
        // CRITICAL: Ensure scale is properly set from prefab
        // Get the prefab reference from RobotManager if possible
        if (manager != null && manager.robotPrefab != null)
        {
            Vector3 prefabScale = manager.robotPrefab.transform.localScale;
            transform.localScale = prefabScale;
            originalScale = prefabScale;
            
            Debug.Log($"🤖 Robot {id} initialized with prefab scale: {prefabScale}");
        }
        else if (originalScale == Vector3.zero)
        {
            // Fallback to current scale if prefab not available
            originalScale = transform.localScale;
            if (originalScale == Vector3.zero)
            {
                originalScale = Vector3.one;
                transform.localScale = Vector3.one;
            }
            
            Debug.Log($"🤖 Robot {id} initialized with fallback scale: {originalScale}");
        }
        
        // Set initial position (hidden/collected state)
        gameObject.SetActive(false);
    }
    
    #endregion
    
    #region Movement
    
    /// <summary>
    /// Command robot to move to target position
    /// </summary>
    public void MoveToPosition(Vector3 position)
    {
        // Eğer robot yukarı hareket modundaysa, MoveTo komutlarını engelle
        if (currentState == RobotState.InUpwardMovement)
        {
            Debug.Log($"🚫 Robot {name}: MoveTo blocked - in upward movement mode");
            return;
        }
        
        // Eğer robot falling durumundaysa, hareket etmesin
        if (currentState == RobotState.Falling)
        {
            Debug.Log($"🚫 Robot {name}: MoveTo blocked - robot is falling");
            return;
        }
        
        targetPosition = position;
        hasTarget = true;
        
        // Robot hareket etmeye başlayacak, Moving durumuna geç
        if (currentState != RobotState.Interacting)
            ChangeState(RobotState.Moving);
        
        Debug.Log($"🤖 Robot {name}: MoveTo command received - target: {position}, current state: {currentState}");
    }
    
    private void UpdateMovement()
    {
        if (!hasTarget || currentState == RobotState.Interacting || currentState == RobotState.InUpwardMovement || currentState == RobotState.Falling) return;
        
        Vector3 direction = (targetPosition - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, targetPosition);
        
        // Check if we've reached the target
        if (distance <= stoppingDistance)
        {
            hasTarget = false;
            currentSpeed = 0f;
            rb.linearVelocity = Vector2.zero;
            
            // Robot hedefe ulaştı, Idle durumuna geç
            if (currentState == RobotState.Moving)
                ChangeState(RobotState.Idle);
            
            return;
        }
        
        // Robot hareket halinde, Moving durumunda olduğundan emin ol
        if (currentState != RobotState.Moving)
            ChangeState(RobotState.Moving);
        
        // Apply collision avoidance
        Vector2 avoidanceVector = CalculateAvoidanceForce();
        Vector3 finalDirection = direction + (Vector3)avoidanceVector;
        finalDirection = finalDirection.normalized;
        
        // Apply movement
        float targetSpeed = moveSpeed;
        float speedDiff = targetSpeed - currentSpeed;
        float accelAmount = acceleration * Time.deltaTime;
        
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelAmount);
        
        // Move the robot with avoidance
        Vector2 movement = finalDirection * currentSpeed;
        rb.linearVelocity = new Vector2(movement.x, rb.linearVelocity.y);
        
        // Handle sprite flipping
        if (finalDirection.x > 0 && !facingRight)
            Flip();
        else if (finalDirection.x < 0 && facingRight)
            Flip();
    }
    
    /// <summary>
    /// Calculate avoidance force to maintain distance from other robots
    /// </summary>
    private Vector2 CalculateAvoidanceForce()
    {
        Vector2 avoidanceForce = Vector2.zero;
        
        if (robotManager == null) return avoidanceForce;
        
        // Get all deployed robots
        var deployedRobots = robotManager.GetDeployedRobots();
        
        foreach (Robot otherRobot in deployedRobots)
        {
            if (otherRobot == this || otherRobot == null) continue;
            
            float distance = Vector2.Distance(transform.position, otherRobot.transform.position);
            
            // If too close, apply avoidance force
            if (distance < avoidanceRange && distance > 0)
            {
                Vector2 awayDirection = (transform.position - otherRobot.transform.position).normalized;
                float avoidanceStrength = (avoidanceRange - distance) / avoidanceRange;
                
                avoidanceForce += awayDirection * avoidanceStrength * this.avoidanceForce;
            }
        }
        
        return avoidanceForce;
    }
    
    private void Flip()
    {
        facingRight = !facingRight;
        if (spriteRenderer != null)
            spriteRenderer.flipX = !facingRight;
    }
    
    #endregion
    
    #region State Management
    
    private void UpdateState()
    {
        // State-specific logic can be added here
        switch (currentState)
        {
            case RobotState.Idle:
                // Look for nearby interactables
                break;
                
            case RobotState.Moving:
                // Movement handled in UpdateMovement()
                break;
                
            case RobotState.Interacting:
                // Interaction logic handled separately
                break;
        }
    }
    
    public void ChangeState(RobotState newState)
    {
        if (currentState == newState) return;
        
        RobotState previousState = currentState;
        currentState = newState;
        
        OnStateChanged?.Invoke(this, newState);
        
        // Detaylı debug bilgisi
        float currentGravity = rb != null ? Mathf.Abs(rb.gravityScale) : 0f;
        Debug.Log($"🤖 Robot {robotId}: {previousState} → {newState} | Gravity: {currentGravity:F2} | Speed: {currentSpeed:F2} | HasTarget: {hasTarget} | IsMoving: {newState == RobotState.Moving && currentSpeed > 0.1f}");
    }
    
    #endregion
    
    #region Interactions
    
    private void CheckForInteractions()
    {
        if (currentState != RobotState.Idle) return;
        
        // Check for nearby interactable objects
        Collider2D interactable = Physics2D.OverlapCircle(transform.position, interactionRange, interactableLayer);
        
        if (interactable != null)
        {
            // Try to interact with the object
            InteractWithObject(interactable.gameObject);
        }
    }
    
    private void InteractWithObject(GameObject obj)
    {
        // Check for specific interactable components
        Switch switchComponent = obj.GetComponent<Switch>();
        if (switchComponent != null)
        {
            ChangeState(RobotState.Interacting);
            switchComponent.Activate(this);
            
            // Return to idle after interaction
            Invoke(nameof(FinishInteraction), 1f);
            return;
        }
        
        // Check for other interactable types
        IInteractable interactable = obj.GetComponent<IInteractable>();
        if (interactable != null)
        {
            ChangeState(RobotState.Interacting);
            interactable.Interact(this);
            
            Invoke(nameof(FinishInteraction), 1f);
            return;
        }
    }
    
    private void FinishInteraction()
    {
        ChangeState(RobotState.Idle);
    }
    
    #endregion
    
    #region Fall Detection
    
    /// <summary>
    /// Gravity değerini kontrol et ve fall durumunu belirle
    /// </summary>
    private void CheckFallCondition()
    {
        if (rb == null) return;
        
        // Gravity kontrolü belirli aralıklarla yap
        if (Time.time - lastGravityCheck < gravityCheckInterval) return;
        lastGravityCheck = Time.time;
        
        // Gravity değerini kontrol et
        float currentGravity = Mathf.Abs(rb.gravityScale);
        
        // Eğer gravity threshold'dan küçükse ve şu anda falling durumunda değilse
        if (currentGravity < fallThreshold && currentState != RobotState.Falling)
        {
            ChangeState(RobotState.Falling);
            Debug.Log($"🤖 Robot {robotId}: Gravity {currentGravity:F2} < {fallThreshold} - Entering Fall state");
        }
        // Eğer gravity normal değere döndüyse ve şu anda falling durumundaysa
        else if (currentGravity >= fallThreshold && currentState == RobotState.Falling)
        {
            // Normal duruma dön (idle veya moving)
            if (hasTarget && currentSpeed > 0.1f)
            {
                ChangeState(RobotState.Moving);
            }
            else
            {
                ChangeState(RobotState.Idle);
            }
            Debug.Log($"🤖 Robot {robotId}: Gravity {currentGravity:F2} >= {fallThreshold} - Exiting Fall state");
        }
    }
    
    #endregion
    
    #region Animation
    
    private void HandleAnimations()
    {
        if (animator == null) return;
        
        switch (currentState)
        {
            case RobotState.Idle:
                animator.Play(IdleHash);
                break;
            case RobotState.Moving:
                animator.Play(MovingHash);
                break;
            case RobotState.Interacting:
                animator.Play(InteractingHash);
                break;
            case RobotState.Falling:
                animator.Play(FallHash);
                break;
            case RobotState.InUpwardMovement:
                // Platform chip için özel animasyon (şimdilik idle kullan)
                animator.Play(IdleHash);
                break;
        }
        
        // Set animation parameters
        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("IsMoving", currentState == RobotState.Moving && currentSpeed > 0.1f);
        animator.SetBool("IsFalling", currentState == RobotState.Falling);
        
        // Gravity değerini de parametre olarak gönder
        if (rb != null)
        {
            animator.SetFloat("Gravity", Mathf.Abs(rb.gravityScale));
        }
        
        // Debug bilgisi (sadece durum değiştiğinde göster)
        // Debug.Log($"🤖 Robot {robotId}: State={currentState}, Speed={currentSpeed:F2}, Gravity={(rb != null ? Mathf.Abs(rb.gravityScale).ToString("F2") : "N/A")}, IsMoving={currentState == RobotState.Moving && currentSpeed > 0.1f}, IsFalling={currentState == RobotState.Falling}");
    }
    
    #endregion
    
    #region Deployment
    
    /// <summary>
    /// Set robot deployment state
    /// </summary>
    public void SetDeployed(bool deployed)
    {
        Debug.Log($"🤖 SetDeployed called on {name}: {isDeployed} → {deployed}");
        
        isDeployed = deployed;
        
        if (!deployed)
        {
            // Robot is being collected - stop recall and deactivate
            hasTarget = false;
            currentSpeed = 0f;
            rb.linearVelocity = Vector2.zero;
            isRecalling = false; // Stop recall when collected
            ChangeState(RobotState.Idle);
            
            // Deactivate when not deployed
            gameObject.SetActive(false);
            Debug.Log($"🤖 Robot {name} deactivated and set to not deployed (recall stopped)");
        }
        else
        {
            // Robot is being deployed - COMPLETELY RESET STATE
            isRecalling = false; // IMPORTANT: Start with recall disabled
            hasTarget = false;
            currentSpeed = 0f;
            lastGravityCheck = 0f; // Reset gravity check timer
            
            // Reset sprite renderer
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }
            
            // Reset scale to original - ensure it's not zero
            if (originalScale != Vector3.zero)
            {
                transform.localScale = originalScale;
            }
            else
            {
                transform.localScale = Vector3.one;
                originalScale = Vector3.one;
            }
            
            // Set to idle state
            ChangeState(RobotState.Idle);
            
            Debug.Log($"🤖 Robot {name} set to deployed - STATE COMPLETELY RESET, Scale: {transform.localScale}");
        }
    }
    
    /// <summary>
    /// Check if robot is deployed
    /// </summary>
    public bool IsDeployed()
    {
        return isDeployed;
    }
    
    #endregion
    
    #region Chip Abilities
    
    /// <summary>
    /// Execute a chip ability (for future expansion)
    /// </summary>
    public void ExecuteChipAbility(string abilityName)
    {
        switch (abilityName)
        {
            case "Wind":
                ExecuteWindAbility();
                break;
            case "Electric":
                ExecuteElectricAbility();
                break;
            // Add more abilities as needed
            default:
                Debug.Log($"Unknown chip ability: {abilityName}");
                break;
        }
    }
    
    private void ExecuteWindAbility()
    {
        // Example: Create wind effect to lift objects
        Debug.Log($"Robot {robotId} executing Wind ability!");
        
        // Find nearby objects that can be affected by wind
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(transform.position, 2f);
        
        foreach (Collider2D col in nearbyObjects)
        {
            Rigidbody2D objRb = col.GetComponent<Rigidbody2D>();
            if (objRb != null && col.CompareTag("Moveable"))
            {
                // Apply upward force
                objRb.AddForce(Vector2.up * 10f, ForceMode2D.Impulse);
            }
        }
    }
    
    private void ExecuteElectricAbility()
    {
        // Example: Activate electrical devices
        Debug.Log($"Robot {robotId} executing Electric ability!");
        
        // Find nearby electrical devices
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(transform.position, 2f);
        
        foreach (Collider2D col in nearbyObjects)
        {
            if (col.CompareTag("Electrical"))
            {
                IElectricalDevice device = col.GetComponent<IElectricalDevice>();
                device?.Activate();
            }
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Get robot ID
    /// </summary>
    public int GetRobotId() => robotId;
    
    /// <summary>
    /// Get current state
    /// </summary>
    public RobotState GetCurrentState() => currentState;
    
    /// <summary>
    /// Check if robot has a movement target
    /// </summary>
    public bool HasTarget() => hasTarget;
    
    /// <summary>
    /// Get current target position
    /// </summary>
    public Vector3 GetTargetPosition() => targetPosition;
    
    /// <summary>
    /// Stop current movement
    /// </summary>
    public void Stop()
    {
        hasTarget = false;
        currentSpeed = 0f;
        rb.linearVelocity = Vector2.zero;
        
        if (currentState == RobotState.Moving)
            ChangeState(RobotState.Idle);
            
        // Also stop recall if active
        if (isRecalling)
        {
            StopRecall();
        }
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Draw interaction range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        // Draw target position
        if (hasTarget)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, targetPosition);
            Gizmos.DrawWireSphere(targetPosition, 0.2f);
        }
        
    }
    
    #endregion
    
    #region Chip Boost Colliders
    
    /// <summary>
    /// Chip boost collider control methods
    /// </summary>
    public void SetJumpBoostEnabled(bool enabled)
    {
        if (jumpBoostCollider != null)
        {
            jumpBoostCollider.SetEnabled(enabled);
            Debug.Log($"🤖 Robot {name}: Jump boost collider {(enabled ? "enabled" : "disabled")}");
        }
    }
    
    public void SetSpeedBoostEnabled(bool enabled)
    {
        if (speedBoostCollider != null)
        {
            speedBoostCollider.SetEnabled(enabled);
            Debug.Log($"🤖 Robot {name}: Speed boost collider {(enabled ? "enabled" : "disabled")}");
        }
    }
    
    public void SetJumpBoostSettings(float multiplier, float radius)
    {
        if (jumpBoostCollider != null)
        {
            jumpBoostCollider.SetMultiplier(multiplier);
            jumpBoostCollider.SetRadius(radius);
        }
    }
    
    public void SetSpeedBoostSettings(float multiplier, float radius)
    {
        if (speedBoostCollider != null)
        {
            speedBoostCollider.SetMultiplier(multiplier);
            speedBoostCollider.SetRadius(radius);
        }
    }
    
    /// <summary>
    /// Robot'u yukarı hareket moduna geçir (platform chip'i için)
    /// </summary>
    public void SetUpwardMovementMode(bool enabled)
    {
        if (enabled)
        {
            ChangeState(RobotState.InUpwardMovement);
            hasTarget = false; // Mevcut hedefi iptal et
            Debug.Log($"🚀 Robot {name}: Entered upward movement mode");
        }
        else
        {
            ChangeState(RobotState.Idle);
            Debug.Log($"🛑 Robot {name}: Exited upward movement mode");
        }
    }
    
    /// <summary>
    /// Robot yukarı hareket modunda mı?
    /// </summary>
    public bool IsInUpwardMovementMode()
    {
        return currentState == RobotState.InUpwardMovement;
    }
    
    
    /// <summary>
    /// Get references to boost colliders (for debugging)
    /// </summary>
    public RobotJumpBoostCollider GetJumpBoostCollider() => jumpBoostCollider;
    public RobotSpeedBoostCollider GetSpeedBoostCollider() => speedBoostCollider;
    
    #endregion
}

// Interface for interactable objects
public interface IInteractable
{
    void Interact(Robot robot);
}

// Interface for electrical devices
public interface IElectricalDevice
{
    void Activate();
    void Deactivate();
}