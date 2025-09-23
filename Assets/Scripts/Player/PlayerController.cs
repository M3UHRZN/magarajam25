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
    [SerializeField] public float moveSpeed = 8f; // Made public for Robot Speed Boost access
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField] private float airControl = 0.7f;
    
    [Header("Jump Settings")]
    [SerializeField] public float jumpForce = 15f; // Made public for Robot Jump Boost access
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private LayerMask groundLayerMask = 1;
    [SerializeField] private float groundCheckRadius = 0.2f;
    
    [Header("Components")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    [Header("Death & Restart")]
    [SerializeField] private GameObject restartUI;
    
    [Header("Animation Settings")]
    [SerializeField] private float shootCooldownDuration = 0.6f; // Shoot cooldown süresi
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private float walkSoundInterval = 0.5f; // Yürüme sesi aralığı
    
    // Components
    private Rigidbody2D rb;
    private Collider2D col;
    
    // Input
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction robotGoAction;
    private InputAction robotBackAction;
    private InputAction robotUpAction;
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
    
    // Animation Hash IDs
    private static readonly int RobotGoHash = Animator.StringToHash("RobotGo");
    private static readonly int RobotBackHash = Animator.StringToHash("RobotBack");
    private static readonly int ShootGunHash = Animator.StringToHash("Shoot");
    
    // Input cooldowns to prevent double triggering (Focus mode now works like inventory - no cooldown needed)
    
    // Animation timers
    private float robotGoTimer = 0f;
    private float robotBackTimer = 0f;
    private float shootTimer = 0f;
    private const float ROBOT_ANIMATION_DURATION = 1f; // Robot animasyon süresi
    private const float SHOOT_ANIMATION_DURATION = 0.5f; // Shoot animasyon süresi
    
    // Shoot cooldown to prevent double triggering
    private float shootCooldownTimer = 0f;
    
    // Walking sound
    private float walkSoundTimer = 0f;
    private bool isPlayingWalkSound = false;
    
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
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        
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
        UpdateAnimationTimers();
        UpdateAnimator();
        UpdateWalkSoundTimer();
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
        robotGoAction = actionMap.FindAction("RobotGo");
        robotBackAction = actionMap.FindAction("RobotBack");
        robotUpAction = actionMap.FindAction("RobotUp");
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
        
            
        if (robotGoAction != null)
            robotGoAction.performed += OnRobotGoPressed;
            
        if (robotBackAction != null)
            robotBackAction.performed += OnRobotBackPressed;
            
        if (robotUpAction != null)
            robotUpAction.performed += OnRobotUpPressed;
            
            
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
        robotGoAction?.Enable();
        robotBackAction?.Enable();
        robotUpAction?.Enable();
        robotRespawnAction?.Enable();
        gunPushAction?.Enable();
        gunPullAction?.Enable();
    }
    
    private void DisableInputActions()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        robotGoAction?.Disable();
        robotBackAction?.Disable();
        robotUpAction?.Disable();
        robotRespawnAction?.Disable();
        gunPushAction?.Disable();
        gunPullAction?.Disable();
    }
    
    #endregion
    
    #region Animation Timers
    
    /// <summary>
    /// Animasyon timer'larını güncelle ve otomatik geri dönüşleri yönet
    /// </summary>
    private void UpdateAnimationTimers()
    {
        // Robot Go animasyonu timer'ı
        if (currentState == PlayerState.RobotGo)
        {
            robotGoTimer += Time.deltaTime;
            if (robotGoTimer >= ROBOT_ANIMATION_DURATION)
            {
                robotGoTimer = 0f;
                SetState(PlayerState.Idle);
            }
        }
        
        // Robot Back animasyonu timer'ı
        if (currentState == PlayerState.RobotBack)
        {
            robotBackTimer += Time.deltaTime;
            if (robotBackTimer >= ROBOT_ANIMATION_DURATION)
            {
                robotBackTimer = 0f;
                SetState(PlayerState.Idle);
            }
        }
        
        // Shoot animasyonu timer'ı
        if (currentState == PlayerState.ShootGun)
        {
            shootTimer += Time.deltaTime;
            if (shootTimer >= SHOOT_ANIMATION_DURATION)
            {
                shootTimer = 0f;
                SetState(PlayerState.Idle);
            }
        }
        
        // Shoot cooldown timer'ı (animasyon bitse de cooldown devam eder)
        if (shootCooldownTimer > 0f)
        {
            shootCooldownTimer -= Time.deltaTime;
        }
        
        // Walking sound timer'ı
        if (walkSoundTimer > 0f)
        {
            walkSoundTimer -= Time.deltaTime;
        }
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
        // Sadece movement aktifse zıplama input'unu işle
        if (movementEnabled)
        {
            jumpPressed = true;
        }
    }
    
    private void OnJumpReleased(InputAction.CallbackContext context)
    {
        jumpHeld = false;
    }
    
    
    private void OnRobotGoPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null)
        {
            robotManager.SendRobotsForward();
            robotGoTimer = 0f; // Timer'ı sıfırla
            SetState(PlayerState.RobotGo);
            Debug.Log("🎬 Robot Go animation triggered");
        }
    }
    
    private void OnRobotBackPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null)
        {
            robotBackTimer = 0f; // Timer'ı sıfırla
            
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
            Debug.Log("🎬 Robot Back animation triggered");
        }
    }
    
    private void OnRobotUpPressed(InputAction.CallbackContext context)
    {
        if (robotManager != null)
        {
            robotManager.SendRobotsUp();
            SetState(PlayerState.RobotGo); // Use same state for visual feedback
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
        HandleShoot("Push");
    }
    
    private void OnGunPullPressed(InputAction.CallbackContext context)
    {
        HandleShoot("Pull");
    }
    
    
    /// <summary>
    /// Tek bir shoot handler - double triggering'i önler
    /// </summary>
    private void HandleShoot(string shootType)
    {
        // Shoot cooldown kontrolü
        if (shootCooldownTimer > 0f)
        {
            Debug.Log($"🚫 Shoot on cooldown ({shootCooldownTimer:F2}s remaining), ignoring {shootType} input");
            return;
        }
        
        if (gunController != null)
        {
            // Gun controller'ı tetikle
            if (shootType == "Push")
                gunController.FirePush();
            else
                gunController.FirePull();
                
            // Animasyon sistemini tetikle
            shootTimer = 0f; // Timer'ı sıfırla
            shootCooldownTimer = shootCooldownDuration; // Cooldown başlat
            SetState(PlayerState.ShootGun);
            Debug.Log($"🎬 Shoot animation triggered ({shootType}) - Cooldown: {shootCooldownDuration}s");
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
    
    #region Audio
    
    /// <summary>
    /// Yürüme sesini yönet
    /// </summary>
    private void HandleWalkingSound()
    {
        // Sadece yerdeyken ve hareket ederken ses çal
        if (isGrounded && walkSound != null && audioSource != null)
        {
            // Hareket input'u varsa ve timer bittiyse ses çal
            if (Mathf.Abs(moveInput.x) > 0.1f && walkSoundTimer <= 0f && !isPlayingWalkSound)
            {
                // Önceki sesi durdur (eğer çalıyorsa)
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
                
                // Yeni sesi çal
                audioSource.clip = walkSound;
                audioSource.Play();
                isPlayingWalkSound = true;
                walkSoundTimer = walkSoundInterval;
                
                // Ses bittiğinde flag'i sıfırla (timer ile)
                walkSoundTimer = walkSound.length;
                
                Debug.Log("🔊 Walking sound started");
            }
            // Hareket durduğunda sesi durdur
            else if (Mathf.Abs(moveInput.x) <= 0.1f && isPlayingWalkSound)
            {
                audioSource.Stop();
                isPlayingWalkSound = false;
                Debug.Log("🔇 Walking sound stopped");
            }
        }
        // Yerde değilken sesi durdur
        else if (!isGrounded && isPlayingWalkSound)
        {
            audioSource.Stop();
            isPlayingWalkSound = false;
            Debug.Log("🔇 Walking sound stopped (not grounded)");
        }
    }
    
    /// <summary>
    /// Yürüme sesi timer'ını güncelle
    /// </summary>
    private void UpdateWalkSoundTimer()
    {
        if (walkSoundTimer > 0f)
        {
            walkSoundTimer -= Time.deltaTime;
            
            // Timer bittiğinde flag'i sıfırla
            if (walkSoundTimer <= 0f && isPlayingWalkSound)
            {
                isPlayingWalkSound = false;
                Debug.Log("🔇 Walking sound flag reset (timer)");
            }
        }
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
        
        // Walking sound logic
        HandleWalkingSound();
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
        animator.SetBool("IsRobotGo", currentState == PlayerState.RobotGo);
        animator.SetBool("IsRobotBack", currentState == PlayerState.RobotBack);
        animator.SetBool("IsShooting", currentState == PlayerState.ShootGun);
        
        // Animasyon trigger'ları
        switch (currentState)
        {
            case PlayerState.RobotGo:
                animator.SetTrigger("RobotGo");
                break;
            case PlayerState.RobotBack:
                animator.SetTrigger("RobotBack");
                break;
            case PlayerState.ShootGun:
                animator.SetTrigger("Shoot");
                break;
        }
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
    
    /// <summary>
    /// Restart UI'ını göster
    /// </summary>
    public void ShowRestartUI()
    {
        if (restartUI != null)
        {
            restartUI.SetActive(true);
            Debug.Log("💀 Restart UI shown - Press R to restart");
        }
        else
        {
            Debug.LogError("❌ Restart UI GameObject not assigned!");
            // Fallback: Direkt scene restart
            RestartScene();
        }
    }
    
    /// <summary>
    /// Restart UI'ını gizle
    /// </summary>
    public void HideRestartUI()
    {
        if (restartUI != null)
        {
            restartUI.SetActive(false);
        }
    }
    
    /// <summary>
    /// Scene'i yeniden başlat (UI Button'dan çağrılabilir)
    /// </summary>
    public void RestartScene()
    {
        Debug.Log("🔄 Restarting scene...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    #endregion
}
