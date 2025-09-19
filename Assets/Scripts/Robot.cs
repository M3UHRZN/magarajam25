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
        Interacting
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
    
    // Animation Hash IDs
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int MovingHash = Animator.StringToHash("Moving");
    private static readonly int InteractingHash = Animator.StringToHash("Interacting");
    
    // Events
    public System.Action<Robot, RobotState> OnStateChanged;
    public System.Action<Robot, GameObject> OnInteractionComplete;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Setup physics
        rb.gravityScale = 1f;
        rb.freezeRotation = true;
        
        // Find components
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
            
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    
    private void Start()
    {
        targetPosition = transform.position;
        ChangeState(RobotState.Idle);
        
        // Set robot layer to avoid collision with other robots
        gameObject.layer = LayerMask.NameToLayer("Robot");
        
        // Save original scale for recall animation
        originalScale = transform.localScale;
        
        Debug.Log($"Robot initialized on layer: {gameObject.layer}");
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
        isRecalling = true;
        recallTarget = target;
        ChangeState(RobotState.Moving);
        
        Debug.Log($"Robot {robotId} starting recall to {target.name}");
    }
    
    /// <summary>
    /// Stop recall and return to normal behavior
    /// </summary>
    public void StopRecall()
    {
        isRecalling = false;
        recallTarget = null;
        
        // Reset scale to original
        transform.localScale = originalScale;
        
        ChangeState(RobotState.Idle);
        
        Debug.Log($"Robot {robotId} stopped recall");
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
        
        // Set initial position (hidden/collected state)
        gameObject.SetActive(false);
    }
    
    #endregion
    
    #region Movement
    
    /// <summary>
    /// Command robot to move to target position
    /// </summary>
    public void MoveTo(Vector3 position)
    {
        targetPosition = position;
        hasTarget = true;
        
        if (currentState != RobotState.Interacting)
            ChangeState(RobotState.Moving);
    }
    
    private void UpdateMovement()
    {
        if (!hasTarget || currentState == RobotState.Interacting) return;
        
        Vector3 direction = (targetPosition - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, targetPosition);
        
        // Check if we've reached the target
        if (distance <= stoppingDistance)
        {
            hasTarget = false;
            currentSpeed = 0f;
            rb.linearVelocity = Vector2.zero;
            
            if (currentState == RobotState.Moving)
                ChangeState(RobotState.Idle);
            
            return;
        }
        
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
        
        Debug.Log($"Robot {robotId} state changed: {previousState} -> {newState}");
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
        }
        
        // Set animation parameters
        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("IsMoving", currentState == RobotState.Moving);
    }
    
    #endregion
    
    #region Deployment
    
    /// <summary>
    /// Set robot deployment state
    /// </summary>
    public void SetDeployed(bool deployed)
    {
        isDeployed = deployed;
        gameObject.SetActive(deployed);
        
        if (!deployed)
        {
            hasTarget = false;
            currentSpeed = 0f;
            rb.linearVelocity = Vector2.zero;
            ChangeState(RobotState.Idle);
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