using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player character controller for 2D puzzle-platformer.
/// Handles movement, jumping, state management, and input delegation to other systems.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField] private float airControl = 0.7f;
    
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private LayerMask groundLayerMask = 1;
    [SerializeField] private float groundCheckRadius = 0.2f;
    
    [Header("Components")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // Components
    private Rigidbody2D rb;
    private Collider2D col;
    
    // Input
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction robotFocusAction;
    private InputAction robotGoAction;
    private InputAction robotBackAction;
    private InputAction robotRespawnAction;
    private InputAction gunPushAction;
    private InputAction gunPullAction;
    
    // Movement
    private Vector2 moveInput;
    private bool facingRight = true;
    private bool movementEnabled = true;
    
    // Jump
    private bool isGrounded;
    private bool jumpPressed;
    private bool jumpHeld;
    private bool doubleJumpAvailable;
    private bool canDoubleJump = false;
    
    // States
    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Fall,
        RobotGo,
        RobotBack,
        ShootGun
    }
    
    [SerializeField] private PlayerState currentState = PlayerState.Idle;
    
    // External systems
    private RobotManager robotManager;
    private GunController gunController;
    private ChipSystem chipSystem;
    
    // Input cooldowns to prevent double triggering
    private float lastFocusToggleTime = 0f;
    private const float FOCUS_TOGGLE_COOLDOWN = 0.5f; // Increased cooldown
    private bool focusToggleInProgress = false; // Prevent multiple simultaneous toggles
    
    // Events
    public System.Action<PlayerState> OnStateChanged;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Get components
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        playerInput = GetComponent<PlayerInput>();
        
        // Auto-assign if not set
        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Setup ground check if not assigned
        if (groundCheckPoint == null)
        {
            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(transform);
            groundCheck.transform.localPosition = new Vector3(0, -col.bounds.extents.y, 0);
            groundCheckPoint = groundCheck.transform;
        }
        
        // Find external systems
        robotManager = FindFirstObjectByType<RobotManager>();
        gunController = FindFirstObjectByType<GunController>();
        chipSystem = FindFirstObjectByType<ChipSystem>();
    }
    
    private void Start()
    {
        SetupInputActions();
        
        // Ensure external systems are found (backup in case Awake didn't find them)
        if (robotManager == null)
            robotManager = FindFirstObjectByType<RobotManager>();
        if (gunController == null)
            gunController = FindFirstObjectByType<GunController>();
        if (chipSystem == null)
            chipSystem = FindFirstObjectByType<ChipSystem>();
            
        Debug.Log($"🔧 PlayerController Start - RobotManager found: {robotManager != null}");
    }
    
    private void Update()
    {
        HandleInput();
        CheckGrounded();
        UpdateMovement();
        UpdateState();
        UpdateAnimator();
    }
    
    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyJumpPhysics();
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
        Debug.Log($"🔧 Setting up input actions. PlayerInput: {playerInput != null}");
        
        if (playerInput == null) 
        {
            Debug.LogError("❌ PlayerInput component is NULL! Please add PlayerInput component to Player GameObject!");
            return;
        }
        
        var actionMap = playerInput.actions.FindActionMap("Player");
        if (actionMap == null) 
        {
            Debug.LogError("❌ Player action map not found!");
            return;
        }
        
        moveAction = actionMap.FindAction("Move");
        jumpAction = actionMap.FindAction("Jump");
        robotFocusAction = actionMap.FindAction("RobotFocus");
        robotGoAction = actionMap.FindAction("RobotGo");
        robotBackAction = actionMap.FindAction("RobotBack");
        robotRespawnAction = actionMap.FindAction("RobotRespawn");
        gunPushAction = actionMap.FindAction("GunPush");
        gunPullAction = actionMap.FindAction("GunPull");
        
        Debug.Log($"🎮 Input actions found: Move:{moveAction != null}, Jump:{jumpAction != null}, RobotRespawn:{robotRespawnAction != null}");
        
        // Setup callbacks
        if (jumpAction != null)
        {
            jumpAction.performed += OnJumpPressed;
            jumpAction.canceled += OnJumpReleased;
        }
        
        if (robotFocusAction != null)
            robotFocusAction.performed += OnRobotFocusPressed;
            
        if (robotGoAction != null)
            robotGoAction.performed += OnRobotGoPressed;
            
        if (robotBackAction != null)
            robotBackAction.performed += OnRobotBackPressed;
            
            
        if (robotRespawnAction != null)
            robotRespawnAction.performed += OnRobotRespawnPressed;
            
        if (gunPushAction != null)
            gunPushAction.performed += OnGunPushPressed;
            
        if (gunPullAction != null)
            gunPullAction.performed += OnGunPullPressed;
    }
    
    private void EnableInputActions()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        robotFocusAction?.Enable();
        robotGoAction?.Enable();
        robotBackAction?.Enable();
        robotRespawnAction?.Enable();
        gunPushAction?.Enable();
        gunPullAction?.Enable();
    }
    
    private void DisableInputActions()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        robotFocusAction?.Disable();
        robotGoAction?.Disable();
        robotBackAction?.Disable();
        robotRespawnAction?.Disable();
        gunPushAction?.Disable();
        gunPullAction?.Disable();
    }
    
    #endregion
    
    #region Input Handling
    
    private void HandleInput()
    {
        // Movement input - sadece movement aktifse işle
        if (movementEnabled && moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }
        else
        {
            moveInput = Vector2.zero; // Movement devre dışıysa sıfırla
        }
        
        // Jump input - sadece movement aktifse işle
        if (movementEnabled)
        {
            jumpHeld = jumpAction != null && jumpAction.IsPressed();
        }
        else
        {
            jumpHeld = false; // Movement devre dışıysa jump'ı da devre dışı bırak
        }
    }
    
    // Input callbacks
    private void OnJumpPressed(InputAction.CallbackContext context)
    {
        jumpPressed = true;
    }
    
    private void OnJumpReleased(InputAction.CallbackContext context)
    {
        jumpHeld = false;
    }
    
    private void OnRobotFocusPressed(InputAction.CallbackContext context)
    {
        // Prevent multiple simultaneous toggles
        if (focusToggleInProgress)
        {
            Debug.Log($"🚫 Focus toggle blocked - already in progress!");
            return;
        }
        
        // Prevent double triggering with cooldown
        float currentTime = Time.time;
        if (currentTime - lastFocusToggleTime < FOCUS_TOGGLE_COOLDOWN)
        {
            Debug.Log($"🚫 Focus toggle blocked - too soon! Time since last: {currentTime - lastFocusToggleTime:F3}s");
            return;
        }
        
        // Set flag to prevent multiple simultaneous calls
        focusToggleInProgress = true;
        lastFocusToggleTime = currentTime;
        
        if (robotManager != null)
        {
            // Toggle focus mode
            bool currentFocus = robotManager.GetFocusModeActive();
            Debug.Log($"🎯 Focus mode toggle: {currentFocus} → {!currentFocus}");
            robotManager.SetFocusMode(!currentFocus);
        }
        else
        {
            // RobotManager'ı tekrar bulmaya çalış
            robotManager = FindFirstObjectByType<RobotManager>();
            if (robotManager == null)
            {
                Debug.LogError("❌ RobotManager is NULL in OnRobotFocusPressed! Make sure RobotManager exists in scene!");
                return;
            }
            else
            {
                Debug.Log("✅ RobotManager found on retry!");
                // Toggle focus mode
                bool currentFocus = robotManager.GetFocusModeActive();
                Debug.Log($"🎯 Focus mode toggle: {currentFocus} → {!currentFocus}");
                robotManager.SetFocusMode(!currentFocus);
            }
        }
        
        // Reset flag after a short delay - check if object still exists
        if (this != null && gameObject != null)
        {
            StartCoroutine(ResetFocusToggleFlag());
        }
        else
        {
            // If object is destroyed, reset flag immediately
            focusToggleInProgress = false;
        }
    }
    
    private System.Collections.IEnumerator ResetFocusToggleFlag()
    {
        yield return new WaitForSeconds(0.1f);
        
        // Check if object still exists before resetting flag
        if (this != null && gameObject != null)
        {
            focusToggleInProgress = false;
        }
    }
    
    private void OnRobotGoPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null)
        {
            robotManager.SendRobotsForward();
            SetState(PlayerState.RobotGo);
        }
    }
    
    private void OnRobotBackPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null)
        {
            // Check if robots are deployed
            if (robotManager.GetDeployedRobotCount() > 0)
            {
                robotManager.RecallAllRobots();
            }
            else
            {
                robotManager.CallRobotsBack();
            }
            SetState(PlayerState.RobotBack);
        }
    }
    
    
    private void OnRobotRespawnPressed(InputAction.CallbackContext context)
    {
        Debug.Log("🎯 Z KEY PRESSED! OnRobotRespawnPressed called!");
        
        // Try to find RobotManager if it's null
        if (robotManager == null)
        {
            robotManager = FindFirstObjectByType<RobotManager>();
            Debug.Log($"🔍 Attempting to find RobotManager: {robotManager != null}");
        }
        
        if (robotManager != null)
        {
            Debug.Log("✅ RobotManager found, calling RespawnRobots()");
            robotManager.RespawnRobots();
            Debug.Log("Robot respawn (Z key) pressed - respawning robots at spawn point!");
        }
        else
        {
            Debug.LogError("❌ RobotManager is STILL NULL! Make sure RobotManager exists in scene!");
        }
    }
    
    private void OnGunPushPressed(InputAction.CallbackContext context)
    {
        if (gunController != null)
        {
            gunController.FirePush();
            SetState(PlayerState.ShootGun);
        }
    }
    
    private void OnGunPullPressed(InputAction.CallbackContext context)
    {
        if (gunController != null)
        {
            gunController.FirePull();
            SetState(PlayerState.ShootGun);
        }
    }
    
    #endregion
    
    #region Movement
    
    private void UpdateMovement()
    {
        // Handle facing direction
        if (moveInput.x > 0 && !facingRight)
        {
            FlipCharacter();
        }
        else if (moveInput.x < 0 && facingRight)
        {
            FlipCharacter();
        }
    }
    
    private void ApplyMovement()
    {
        float targetSpeed = moveInput.x * moveSpeed;
        float currentSpeed = rb.linearVelocity.x;
        
        float speedDifference = targetSpeed - currentSpeed;
        float accelerationRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        
        // Reduce air control
        if (!isGrounded)
        {
            accelerationRate *= airControl;
        }
        
        float movement = speedDifference * accelerationRate;
        
        rb.AddForce(movement * Vector2.right, ForceMode2D.Force);
    }
    
    private void FlipCharacter()
    {
        facingRight = !facingRight;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !facingRight;
        }
        else
        {
            // Fallback: flip transform
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
    
    #endregion
    
    #region Jump
    
    private void CheckGrounded()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayerMask);
        
        // Reset double jump when landing
        if (!wasGrounded && isGrounded)
        {
            doubleJumpAvailable = canDoubleJump;
        }
    }
    
    private void ApplyJumpPhysics()
    {
        // Handle jump input
        if (jumpPressed)
        {
            jumpPressed = false;
            
            if (isGrounded)
            {
                // Normal jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            else if (doubleJumpAvailable && canDoubleJump)
            {
                // Double jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                doubleJumpAvailable = false;
                
                Debug.Log("Double jump activated!");
            }
        }
        
        // Improve jump feel
        if (rb.linearVelocity.y < 0)
        {
            // Falling - apply extra gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !jumpHeld)
        {
            // Low jump - apply extra gravity when not holding jump
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }
    
    /// <summary>
    /// Enable/disable double jump ability (called by ChipSystem)
    /// </summary>
    public void SetDoubleJumpAvailable(bool available)
    {
        canDoubleJump = available;
        if (available && isGrounded)
        {
            doubleJumpAvailable = true;
        }
        
        Debug.Log($"Double jump ability: {(available ? "Enabled" : "Disabled")}");
    }
    
    #endregion
    
    #region State Management
    
    private void UpdateState()
    {
        PlayerState newState = DetermineState();
        
        if (newState != currentState)
        {
            SetState(newState);
        }
    }
    
    private PlayerState DetermineState()
    {
        // Priority states (don't auto-change these)
        if (currentState == PlayerState.RobotGo || 
            currentState == PlayerState.RobotBack || 
            currentState == PlayerState.ShootGun)
        {
            // Auto-transition back to movement states after a brief moment
            return PlayerState.Idle; // This will be overridden by movement/jump checks below
        }
        
        // Jump/Fall states
        if (!isGrounded)
        {
            if (rb.linearVelocity.y > 0.1f)
                return PlayerState.Jump;
            else
                return PlayerState.Fall;
        }
        
        // Ground states
        if (Mathf.Abs(moveInput.x) > 0.1f)
            return PlayerState.Run;
        else
            return PlayerState.Idle;
    }
    
    private void SetState(PlayerState newState)
    {
        currentState = newState;
        OnStateChanged?.Invoke(currentState);
        UpdateAnimator();
        Debug.Log($"Player state changed to: {currentState}");
    }
    
    /// <summary>
    /// Animator parametrelerini güncelle
    /// </summary>
    private void UpdateAnimator()
    {
        if (animator == null) return;
        
        // Temel parametreler
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VelocityY", rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
        
        // State parametreleri
        animator.SetBool("IsIdle", currentState == PlayerState.Idle);
        animator.SetBool("IsRunning", currentState == PlayerState.Run);
        animator.SetBool("IsJumping", currentState == PlayerState.Jump);
        animator.SetBool("IsFalling", currentState == PlayerState.Fall);
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }
    }
    
    #endregion
    
    #region Public Interface
    
    public bool IsGrounded => isGrounded;
    public Vector2 Velocity => rb.linearVelocity;
    public PlayerState CurrentState => currentState;
    public PlayerState GetCurrentState() => currentState;
    public bool FacingRight => facingRight;
    
    /// <summary>
    /// Oyuncu hareketini aktif/pasif yap
    /// </summary>
    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
        
        // Movement devre dışıysa mevcut hareketi sıfırla
        if (!enabled)
        {
            moveInput = Vector2.zero;
            jumpHeld = false;
            jumpPressed = false;
        }
        
        Debug.Log($"🔧 PlayerController: Movement {(enabled ? "enabled" : "disabled")}");
    }
    
    /// <summary>
    /// Hareket aktif mi?
    /// </summary>
    public bool IsMovementEnabled()
    {
        return movementEnabled;
    }
    
    #endregion
}
