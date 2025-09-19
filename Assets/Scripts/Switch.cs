using UnityEngine;

/// <summary>
/// Simple switch that can be activated by robots.
/// Can trigger events, open doors, activate platforms, etc.
/// </summary>
public class Switch : MonoBehaviour, IInteractable
{
    [Header("Switch Settings")]
    [SerializeField] private bool isActivated = false;
    [SerializeField] private bool canDeactivate = true;
    [SerializeField] private float activationDuration = 0f; // 0 = permanent
    
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activatedSprite;
    [SerializeField] private Sprite deactivatedSprite;
    [SerializeField] private Color activatedColor = Color.green;
    [SerializeField] private Color deactivatedColor = Color.red;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip deactivationSound;
    
    // Events
    public System.Action<bool> OnSwitchToggled;
    
    private float deactivationTimer = 0f;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        UpdateVisuals();
    }
    
    private void Update()
    {
        HandleAutoDeactivation();
    }
    
    #endregion
    
    #region Activation
    
    /// <summary>
    /// Activate switch (called by robot interaction)
    /// </summary>
    public void Activate(Robot robot)
    {
        if (isActivated && !canDeactivate)
            return;
        
        SetActivated(!isActivated);
        
        Debug.Log($"Switch {gameObject.name} {(isActivated ? "activated" : "deactivated")} by Robot {robot.GetRobotId()}");
    }
    
    /// <summary>
    /// Interface implementation for IInteractable
    /// </summary>
    public void Interact(Robot robot)
    {
        Activate(robot);
    }
    
    /// <summary>
    /// Set activation state directly
    /// </summary>
    public void SetActivated(bool activated)
    {
        if (isActivated == activated)
            return;
        
        isActivated = activated;
        
        if (activated && activationDuration > 0f)
        {
            deactivationTimer = activationDuration;
        }
        
        UpdateVisuals();
        PlayAudio();
        
        OnSwitchToggled?.Invoke(isActivated);
    }
    
    private void HandleAutoDeactivation()
    {
        if (!isActivated || activationDuration <= 0f)
            return;
        
        deactivationTimer -= Time.deltaTime;
        
        if (deactivationTimer <= 0f)
        {
            SetActivated(false);
        }
    }
    
    #endregion
    
    #region Visual & Audio
    
    private void UpdateVisuals()
    {
        if (spriteRenderer == null)
            return;
        
        // Update sprite
        if (isActivated && activatedSprite != null)
            spriteRenderer.sprite = activatedSprite;
        else if (!isActivated && deactivatedSprite != null)
            spriteRenderer.sprite = deactivatedSprite;
        
        // Update color
        spriteRenderer.color = isActivated ? activatedColor : deactivatedColor;
    }
    
    private void PlayAudio()
    {
        if (audioSource == null)
            return;
        
        AudioClip clipToPlay = isActivated ? activationSound : deactivationSound;
        
        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Check if switch is currently activated
    /// </summary>
    public bool IsActivated() => isActivated;
    
    /// <summary>
    /// Get remaining activation time (if auto-deactivating)
    /// </summary>
    public float GetRemainingTime() => deactivationTimer;
    
    #endregion
}

