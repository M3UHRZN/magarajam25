using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Main player controller for the 2D puzzle-platformer.
/// Handles movement, states, animations, and coordination with robot systems.
/// 
/// Features:
/// - State machine-based player states (Idle, Run, Jump, Fall, Robot controls)
/// - Smooth movement with acceleration/deceleration
/// - Jump physics with variable height
/// - Integration with Robot and Gun systems
/// - Chip-based abilities support
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField] private float airControl = 0.3f;
    
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravity = 2f;
    [SerializeField] private float fallGravity = 2.5f;
    [SerializeField] private float jumpCutHeight = 0.5f;
    
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer = 1;
    [SerializeField] private float groundCheckRadius = 0.2f;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    [Header("Component References")]
    [SerializeField] private RobotManager robotManager;
    [SerializeField] private GunController gunController;
    [SerializeField] private ChipSystem chipSystem;
    
    // Input System
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction robotFocusAction;
    private InputAction robotGoAction;
    private InputAction robotBackAction;
    private InputAction gunPushAction;
    private InputAction gunPullAction;
    
    // Movement
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float currentSpeed;
    private bool facingRight = true;
    
    // Jump
    private bool isGrounded;
    private bool jumpPressed;
    private bool jumpHeld;
    private bool canDoubleJump;
    private bool hasUsedDoubleJump;
    
    // State Management
    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Fall,
        RobotGo,     // Pointing forward for robots
        RobotBack,   // Calling robots back
        ShootGun     // Gun animation state
    }
    
    [Header("State Info")]
    [SerializeField] private PlayerState currentState = PlayerState.Idle;
    [SerializeField] private float stateTimer;
    
    // Animation Hash IDs (for performance)
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int RunHash = Animator.StringToHash("Run");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int FallHash = Animator.StringToHash("Fall");
    private static readonly int RobotGoHash = Animator.StringToHash("RobotGo");
    private static readonly int RobotBackHash = Animator.StringToHash("RobotBack");
    private static readonly int ShootGunHash = Animator.StringToHash("ShootGun");
    
    // Events for other systems
    public System.Action<PlayerState> OnStateChanged;
    public System.Action<bool> OnGroundedChanged;
    public System.Action<Vector2> OnMoveInput;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Get required components
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        
        // Setup physics
        rb.gravityScale = gravity;
        rb.freezeRotation = true;
        
        // Get input actions
        SetupInputActions();
        
        // Find components if not assigned
        FindComponents();
    }
    
    private void Start()
    {
        ChangeState(PlayerState.Idle);
    }
    
    private void Update()
    {
        HandleInput();
        CheckGrounded();
        UpdateState();
        HandleAnimations();
        
        stateTimer += Time.deltaTime;
    }
    
    private void FixedUpdate()
    {
        HandleMovement();
        HandleJump();
    }
    
    private void OnEnable()
    {
        EnableInputActions();
    }
    
    private void OnDisable()
    {
        DisableInputActions();
    }
    
    #endregion
    
    #region Input Setup
    
    private void SetupInputActions()
    {
        if (playerInput == null) return;
        
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        robotFocusAction = playerInput.actions["RobotFocus"];
        robotGoAction = playerInput.actions["RobotGo"];
        robotBackAction = playerInput.actions["RobotBack"];
        gunPushAction = playerInput.actions["GunPush"];
        gunPullAction = playerInput.actions["GunPull"];
    }
    
    private void EnableInputActions()
    {
        if (jumpAction != null)
        {
            jumpAction.performed += OnJumpPressed;
            jumpAction.canceled += OnJumpReleased;
        }
        
        if (robotGoAction != null)
            robotGoAction.performed += OnRobotGoPressed;
            
        if (robotBackAction != null)
            robotBackAction.performed += OnRobotBackPressed;
            
        if (gunPushAction != null)
            gunPushAction.performed += OnGunPushPressed;
            
        if (gunPullAction != null)
            gunPullAction.performed += OnGunPullPressed;
    }
    
    private void DisableInputActions()
    {
        if (jumpAction != null)
        {
            jumpAction.performed -= OnJumpPressed;
            jumpAction.canceled -= OnJumpReleased;
        }
        
        if (robotGoAction != null)
            robotGoAction.performed -= OnRobotGoPressed;
            
        if (robotBackAction != null)
            robotBackAction.performed -= OnRobotBackPressed;
            
        if (gunPushAction != null)
            gunPushAction.performed -= OnGunPushPressed;
            
        if (gunPullAction != null)
            gunPullAction.performed -= OnGunPullPressed;
    }
    
    private void FindComponents()
    {
        // Find Animator if not assigned
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
            
        // Find SpriteRenderer if not assigned
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            
        // Find or create ground check
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = groundCheckObj.transform;
        }
        
        // Find other systems
        if (robotManager == null)
            robotManager = FindFirstObjectByType<RobotManager>();
            
        if (gunController == null)
            gunController = GetComponent<GunController>();
            
        if (chipSystem == null)
            chipSystem = FindFirstObjectByType<ChipSystem>();
    }
    
    #endregion
    
    #region Input Handling
    
    private void HandleInput()
    {
        // Movement input
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
            OnMoveInput?.Invoke(moveInput);
        }
        
        // Jump input
        jumpHeld = jumpAction?.IsPressed() ?? false;
        
        // Robot focus mode
        if (robotFocusAction?.IsPressed() ?? false)
        {
            if (robotManager != null)
                robotManager.SetFocusMode(true);
        }
        else
        {
            if (robotManager != null)
                robotManager.SetFocusMode(false);
        }
    }
    
    private void OnJumpPressed(InputAction.CallbackContext context)
    {
        jumpPressed = true;
    }
    
    private void OnJumpReleased(InputAction.CallbackContext context)
    {
        jumpPressed = false;
    }
    
    private void OnRobotGoPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null && robotManager.HasRobots())
        {
            ChangeState(PlayerState.RobotGo);
            robotManager.SendRobotsForward();
        }
    }
    
    private void OnRobotBackPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null && robotManager.HasRobots())
        {
            ChangeState(PlayerState.RobotBack);
            robotManager.CallRobotsBack();
        }
    }
    
    private void OnGunPushPressed(InputAction.CallbackContext context)
    {
        if (gunController != null)
        {
            ChangeState(PlayerState.ShootGun);
            gunController.FirePush();
        }
    }
    
    private void OnGunPullPressed(InputAction.CallbackContext context)
    {
        if (gunController != null)
        {
            ChangeState(PlayerState.ShootGun);
            gunController.FirePull();
        }
    }
    
    #endregion
    
    #region Movement & Physics
    
    private void HandleMovement()
    {
        float targetSpeed = moveInput.x * moveSpeed;
        float speedDiff = targetSpeed - currentSpeed;
        
        // Determine acceleration/deceleration rate
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        
        // Apply air control if not grounded
        if (!isGrounded)
            accelRate *= airControl;
        
        // Calculate movement
        float movement = speedDiff * accelRate * Time.fixedDeltaTime;
        currentSpeed += movement;
        
        // Apply movement
        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);
        
        // Handle sprite flipping
        if (moveInput.x > 0 && !facingRight)
            Flip();
        else if (moveInput.x < 0 && facingRight)
            Flip();
    }
    
    private void HandleJump()
    {
        // Regular jump
        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpPressed = false;
            hasUsedDoubleJump = false;
        }
        // Double jump (if available)
        else if (jumpPressed && !isGrounded && canDoubleJump && !hasUsedDoubleJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpPressed = false;
            hasUsedDoubleJump = true;
        }
        
        // Variable jump height
        if (!jumpHeld && rb.linearVelocity.y > jumpCutHeight)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpCutHeight);
        }
        
        // Adjust gravity for falling
        rb.gravityScale = rb.linearVelocity.y < 0 ? fallGravity : gravity;
        
        // Reset jump input
        jumpPressed = false;
    }
    
    private void CheckGrounded()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        if (isGrounded && !wasGrounded)
        {
            hasUsedDoubleJump = false;
            OnGroundedChanged?.Invoke(true);
        }
        else if (!isGrounded && wasGrounded)
        {
            OnGroundedChanged?.Invoke(false);
        }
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
        // Update double jump availability based on robots
        if (chipSystem != null)
            canDoubleJump = chipSystem.HasDoubleJumpAbility();
        
        // Automatic state transitions based on movement
        switch (currentState)
        {
            case PlayerState.Idle:
                if (!isGrounded)
                    ChangeState(rb.linearVelocity.y > 0 ? PlayerState.Jump : PlayerState.Fall);
                else if (Mathf.Abs(moveInput.x) > 0.1f)
                    ChangeState(PlayerState.Run);
                break;
                
            case PlayerState.Run:
                if (!isGrounded)
                    ChangeState(rb.linearVelocity.y > 0 ? PlayerState.Jump : PlayerState.Fall);
                else if (Mathf.Abs(moveInput.x) < 0.1f)
                    ChangeState(PlayerState.Idle);
                break;
                
            case PlayerState.Jump:
                if (rb.linearVelocity.y <= 0)
                    ChangeState(PlayerState.Fall);
                break;
                
            case PlayerState.Fall:
                if (isGrounded)
                {
                    if (Mathf.Abs(moveInput.x) > 0.1f)
                        ChangeState(PlayerState.Run);
                    else
                        ChangeState(PlayerState.Idle);
                }
                break;
                
            case PlayerState.RobotGo:
            case PlayerState.RobotBack:
                // Return to movement state after animation
                if (stateTimer > 0.5f) // Animation duration
                {
                    if (!isGrounded)
                        ChangeState(rb.linearVelocity.y > 0 ? PlayerState.Jump : PlayerState.Fall);
                    else if (Mathf.Abs(moveInput.x) > 0.1f)
                        ChangeState(PlayerState.Run);
                    else
                        ChangeState(PlayerState.Idle);
                }
                break;
                
            case PlayerState.ShootGun:
                // Return to movement state after gun animation
                if (stateTimer > 0.3f) // Gun animation duration
                {
                    if (!isGrounded)
                        ChangeState(rb.linearVelocity.y > 0 ? PlayerState.Jump : PlayerState.Fall);
                    else if (Mathf.Abs(moveInput.x) > 0.1f)
                        ChangeState(PlayerState.Run);
                    else
                        ChangeState(PlayerState.Idle);
                }
                break;
        }
    }
    
    public void ChangeState(PlayerState newState)
    {
        if (currentState == newState) return;
        
        // Exit current state
        OnExitState(currentState);
        
        // Change state
        PlayerState previousState = currentState;
        currentState = newState;
        stateTimer = 0f;
        
        // Enter new state
        OnEnterState(newState);
        
        // Notify listeners
        OnStateChanged?.Invoke(newState);
        
        Debug.Log($"Player state changed: {previousState} -> {newState}");
    }
    
    private void OnEnterState(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.RobotGo:
                // Could add special effects or audio here
                break;
            case PlayerState.RobotBack:
                // Could add special effects or audio here
                break;
            case PlayerState.ShootGun:
                // Gun firing effects handled by GunController
                break;
        }
    }
    
    private void OnExitState(PlayerState state)
    {
        // Handle any cleanup when exiting states
    }
    
    #endregion
    
    #region Animation
    
    private void HandleAnimations()
    {
        if (animator == null) return;
        
        // Set animation based on current state
        switch (currentState)
        {
            case PlayerState.Idle:
                animator.Play(IdleHash);
                break;
            case PlayerState.Run:
                animator.Play(RunHash);
                break;
            case PlayerState.Jump:
                animator.Play(JumpHash);
                break;
            case PlayerState.Fall:
                animator.Play(FallHash);
                break;
            case PlayerState.RobotGo:
                animator.Play(RobotGoHash);
                break;
            case PlayerState.RobotBack:
                animator.Play(RobotBackHash);
                break;
            case PlayerState.ShootGun:
                animator.Play(ShootGunHash);
                break;
        }
        
        // Set animation parameters for smooth transitions
        animator.SetFloat("Speed", Mathf.Abs(currentSpeed));
        animator.SetFloat("VelocityY", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Get current player state
    /// </summary>
    public PlayerState GetCurrentState() => currentState;
    
    /// <summary>
    /// Check if player is grounded
    /// </summary>
    public bool IsGrounded() => isGrounded;
    
    /// <summary>
    /// Get current movement speed
    /// </summary>
    public float GetCurrentSpeed() => currentSpeed;
    
    /// <summary>
    /// Check if player is facing right
    /// </summary>
    public bool IsFacingRight() => facingRight;
    
    /// <summary>
    /// Force a state change (for external systems)
    /// </summary>
    public void ForceState(PlayerState state)
    {
        ChangeState(state);
    }
    
    /// <summary>
    /// Add velocity to the player (for external forces)
    /// </summary>
    public void AddVelocity(Vector2 velocity)
    {
        rb.linearVelocity += velocity;
    }
    
    /// <summary>
    /// Set whether the player can double jump (called by ChipSystem)
    /// </summary>
    public void SetDoubleJumpAvailable(bool available)
    {
        canDoubleJump = available;
    }
    
    #endregion
    
    #region Debug & Gizmos
    
    private void OnDrawGizmosSelected()
    {
        // Draw ground check
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    
    #endregion
}
