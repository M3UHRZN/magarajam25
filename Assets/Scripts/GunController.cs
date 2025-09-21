using UnityEngine;

/// <summary>
/// Controls the player's sound-based gun abilities.
/// Handles push and pull effects using physics and raycasting.
/// 
/// Features:
/// - Push effect (pushes objects away from player)
/// - Pull effect (draws objects toward player)
/// - Raycast-based targeting
/// - Physics-based force application
/// - Visual and audio feedback
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class GunController : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] public float gunRange = 8f; // Made public for ChipSystem access
    [SerializeField] public float pushForce = 15f; // Made public for ChipSystem access
    [SerializeField] public float pullForce = 10f; // Made public for ChipSystem access
    [SerializeField] public float effectRadius = 2f; // Made public for ChipSystem access
    [SerializeField] private Transform gunPoint; // Silahın ateşlendiği nokta
    
    // Orijinal değerler (chip efektleri için)
    [Header("Original Values (Don't Modify)")]
    [SerializeField] private float originalGunRange;
    [SerializeField] private float originalPushForce;
    [SerializeField] private float originalPullForce;
    [SerializeField] private float originalEffectRadius;
    [SerializeField] private LayerMask affectableLayer = -1;
    
    [Header("Targeting")]
    [SerializeField] private LayerMask obstacleLayer = 1;
    [SerializeField] private bool requireLineOfSight = true;
    [SerializeField] private float minObjectMass = 0.1f;
    [SerializeField] private float maxObjectMass = 50f;
    
    [Header("Visual Effects")]
    [SerializeField] private LineRenderer beamRenderer;
    [SerializeField] private ParticleSystem pushEffect;
    [SerializeField] private ParticleSystem pullEffect;
    [SerializeField] private float beamDuration = 0.3f;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pushSound;
    [SerializeField] private AudioClip pullSound;
    
    // Components
    private PlayerController playerController;
    private Camera playerCamera;
    
    // State
    private bool isActiveShot = false;
    private float beamTimer = 0f;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerCamera = Camera.main;
        
        // Orijinal değerleri sakla (chip efektleri için)
        originalGunRange = gunRange;
        originalPushForce = pushForce;
        originalPullForce = pullForce;
        originalEffectRadius = effectRadius;
        
        // Setup audio source
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Setup line renderer for beam effect
        if (beamRenderer == null)
        {
            GameObject beamObj = new GameObject("GunBeam");
            beamObj.transform.SetParent(transform);
            beamRenderer = beamObj.AddComponent<LineRenderer>();
            SetupBeamRenderer();
        }
        
        // Disable beam initially
        if (beamRenderer != null)
            beamRenderer.enabled = false;
    }
    
    private void Update()
    {
        UpdateBeamEffect();
    }
    
    #endregion
    
    #region Gun Actions
    
    /// <summary>
    /// Fire push effect (called by PlayerController)
    /// </summary>
    public void FirePush()
    {
        Vector3 fireDirection = GetFireDirection();
        ExecuteGunEffect(fireDirection, GunEffectType.Push);
    }
    
    /// <summary>
    /// Fire pull effect (called by PlayerController)
    /// </summary>
    public void FirePull()
    {
        Vector3 fireDirection = GetFireDirection();
        ExecuteGunEffect(fireDirection, GunEffectType.Pull);
    }
    
    private void ExecuteGunEffect(Vector3 direction, GunEffectType effectType)
    {
        // Perform raycast to find target point
        Vector3 startPos = gunPoint != null ? gunPoint.position : transform.position;
        RaycastHit2D hit = Physics2D.Raycast(startPos, direction, gunRange, obstacleLayer);
        
        Vector3 targetPoint = hit.collider != null ? hit.point : startPos + direction * gunRange;
        
        // Find all objects in effect area
        Collider2D[] affectedObjects = Physics2D.OverlapCircleAll(targetPoint, effectRadius, affectableLayer);
        
        // Apply forces to objects
        foreach (Collider2D col in affectedObjects)
        {
            ApplyForceToObject(col, startPos, targetPoint, effectType);
        }
        
        // Visual and audio feedback
        PlayEffects(startPos, targetPoint, effectType);
        
        Debug.Log($"Gun {effectType} fired! Affected {affectedObjects.Length} objects.");
    }
    
    private void ApplyForceToObject(Collider2D target, Vector3 playerPos, Vector3 effectCenter, GunEffectType effectType)
    {
        // Skip the player
        if (target.GetComponent<PlayerController>() != null)
        {
            Debug.Log("Skipping player");
            return;
        }
        
        // Check line of sight if required
        if (requireLineOfSight && !HasLineOfSight(playerPos, target.transform.position))
            return;
        
        Vector3 forceDirection;
        float forceStrength;
        
        switch (effectType)
        {
            case GunEffectType.Push:
                forceDirection = (target.transform.position - playerPos).normalized;
                forceStrength = pushForce;
                break;
                
            case GunEffectType.Pull:
                forceDirection = (playerPos - target.transform.position).normalized;
                forceStrength = pullForce;
                break;
                
            default:
                return;
        }
        
        // Try to apply force to Rigidbody2D first
        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
        if (targetRb != null)
        {
            // Check if Rigidbody is kinematic (can't be moved)
            if (targetRb.bodyType == RigidbodyType2D.Kinematic)
            {
                Debug.Log($"{target.name} is kinematic - trying transform movement");
                ApplyTransformMovement(target, forceDirection, forceStrength, effectType);
                return;
            }
            
            // Check mass constraints
            if (targetRb.mass < minObjectMass || targetRb.mass > maxObjectMass)
            {
                Debug.Log($"{target.name} mass {targetRb.mass} outside range - trying transform movement");
                ApplyTransformMovement(target, forceDirection, forceStrength, effectType);
                return;
            }
            
            // Calculate distance-based force multiplier
            float distance = Vector3.Distance(playerPos, target.transform.position);
            float distanceMultiplier = Mathf.Clamp01(1f - (distance / gunRange));
            
            // Calculate mass-based force multiplier
            float massMultiplier = Mathf.Clamp01(maxObjectMass / targetRb.mass);
            
            // Apply force to Rigidbody
            Vector2 finalForce = forceDirection * forceStrength * distanceMultiplier * massMultiplier;
            targetRb.AddForce(finalForce, ForceMode2D.Impulse);
            
            Debug.Log($"Applied {effectType} force {finalForce.magnitude:F1} to Rigidbody {target.name}");
        }
        else
        {
            // No Rigidbody - try to move transform directly
            Debug.Log($"No Rigidbody2D found on {target.name} - trying transform movement");
            ApplyTransformMovement(target, forceDirection, forceStrength, effectType);
        }
    }
    
    /// <summary>
    /// Transform'u doğrudan hareket ettir (Rigidbody olmayan objeler için)
    /// </summary>
    private void ApplyTransformMovement(Collider2D target, Vector3 forceDirection, float forceStrength, GunEffectType effectType)
    {
        // Calculate distance-based force multiplier
        float distance = Vector3.Distance(transform.position, target.transform.position);
        float distanceMultiplier = Mathf.Clamp01(1f - (distance / gunRange));
        
        // Calculate movement amount
        float movementAmount = forceStrength * distanceMultiplier * Time.fixedDeltaTime * 0.1f; // Scale down for transform movement
        
        // Apply movement to transform
        Vector3 movement = forceDirection * movementAmount;
        target.transform.position += movement;
        
        Debug.Log($"Applied {effectType} transform movement {movementAmount:F3} to {target.name}");
    }
    
    private bool HasLineOfSight(Vector3 from, Vector3 to)
    {
        Vector3 direction = (to - from).normalized;
        float distance = Vector3.Distance(from, to);
        
        RaycastHit2D hit = Physics2D.Raycast(from, direction, distance, obstacleLayer);
        return hit.collider == null;
    }
    
    #endregion
    
    #region Direction Calculation
    
    private Vector3 GetFireDirection()
    {
        // Fire in the direction the player is facing
        if (playerController != null)
        {
            return playerController.FacingRight ? Vector3.right : Vector3.left;
        }
        
        return Vector3.right; // Default direction
    }
    
    #endregion
    
    #region Visual Effects
    
    private void PlayEffects(Vector3 startPos, Vector3 targetPos, GunEffectType effectType)
    {
        // Beam effect
        ShowBeamEffect(startPos, targetPos);
        
        // Particle effects
        PlayParticleEffect(targetPos, effectType);
        
        // Audio
        PlayAudioEffect(effectType);
    }
    
    private void ShowBeamEffect(Vector3 startPos, Vector3 endPos)
    {
        if (beamRenderer == null) return;
        
        beamRenderer.enabled = true;
        beamRenderer.SetPosition(0, startPos);
        beamRenderer.SetPosition(1, endPos);
        
        isActiveShot = true;
        beamTimer = beamDuration;
    }
    
    private void UpdateBeamEffect()
    {
        if (!isActiveShot || beamRenderer == null) return;
        
        beamTimer -= Time.deltaTime;
        
        if (beamTimer <= 0f)
        {
            beamRenderer.enabled = false;
            isActiveShot = false;
        }
        else
        {
            // Fade out the beam
            float alpha = beamTimer / beamDuration;
            Color beamColor = beamRenderer.material.color;
            beamColor.a = alpha;
            beamRenderer.material.color = beamColor;
        }
    }
    
    private void PlayParticleEffect(Vector3 position, GunEffectType effectType)
    {
        ParticleSystem effect = null;
        
        switch (effectType)
        {
            case GunEffectType.Push:
                effect = pushEffect;
                break;
            case GunEffectType.Pull:
                effect = pullEffect;
                break;
        }
        
        if (effect != null)
        {
            effect.transform.position = position;
            effect.Play();
        }
    }
    
    private void PlayAudioEffect(GunEffectType effectType)
    {
        if (audioSource == null) return;
        
        AudioClip clipToPlay = null;
        
        switch (effectType)
        {
            case GunEffectType.Push:
                clipToPlay = pushSound;
                break;
            case GunEffectType.Pull:
                clipToPlay = pullSound;
                break;
        }
        
        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }
    
    private void SetupBeamRenderer()
    {
        if (beamRenderer == null) return;
        
        beamRenderer.material = new Material(Shader.Find("Sprites/Default"));
        beamRenderer.startColor = Color.cyan;
        beamRenderer.endColor = Color.cyan;
        beamRenderer.startWidth = 0.1f;
        beamRenderer.endWidth = 0.05f;
        beamRenderer.positionCount = 2;
        beamRenderer.useWorldSpace = true;
        beamRenderer.enabled = false;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Check if gun is currently firing
    /// </summary>
    public bool IsActiveShot() => isActiveShot;
    
    /// <summary>
    /// Set gun range
    /// </summary>
    public void SetGunRange(float range)
    {
        gunRange = Mathf.Max(0f, range);
    }
    
    /// <summary>
    /// Set push force strength
    /// </summary>
    public void SetPushForce(float force)
    {
        pushForce = Mathf.Max(0f, force);
    }
    
    /// <summary>
    /// Set pull force strength
    /// </summary>
    public void SetPullForce(float force)
    {
        pullForce = Mathf.Max(0f, force);
    }
    
    /// <summary>
    /// Set effect radius
    /// </summary>
    public void SetEffectRadius(float radius)
    {
        effectRadius = Mathf.Max(0f, radius);
    }
    
    /// <summary>
    /// Orijinal değerlere dön
    /// </summary>
    public void ResetToOriginalValues()
    {
        gunRange = originalGunRange;
        pushForce = originalPushForce;
        pullForce = originalPullForce;
        effectRadius = originalEffectRadius;
    }
    
    /// <summary>
    /// Orijinal değerleri al
    /// </summary>
    public (float gunRange, float pushForce, float pullForce, float effectRadius) GetOriginalValues()
    {
        return (originalGunRange, originalPushForce, originalPullForce, originalEffectRadius);
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        Vector3 fireDirection = GetFireDirection();
        Vector3 startPos = gunPoint != null ? gunPoint.position : transform.position;
        
        // Draw gun point
        if (gunPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(gunPoint.position, 0.2f);
        }
        
        // Draw gun range
        Gizmos.color = Color.red;
        Gizmos.DrawRay(startPos, fireDirection * gunRange);
        
        // Draw effect radius at max range
        Vector3 maxRangePos = startPos + fireDirection * gunRange;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(maxRangePos, effectRadius);
        
        // Draw gun range arc
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(startPos, gunRange);
    }
    
    
    #endregion
}

// Gun effect types
public enum GunEffectType
{
    Push,
    Pull
}