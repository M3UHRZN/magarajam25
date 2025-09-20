using UnityEngine;

/// <summary>
/// Basınç plakasına düşebilen kutu
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Box : MonoBehaviour
{
    [Header("Box Settings")]
    [SerializeField] private float weight = 1f;
    [SerializeField] private bool canBePushed = true;
    [SerializeField] private bool canBePulled = true;
    
    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightedColor = Color.yellow;
    
    // Components
    private Rigidbody2D rb;
    private Collider2D col;
    
    // State
    private bool isOnPressurePlate = false;
    private PressurePlate currentPressurePlate;
    
    // Events
    public System.Action<Box> OnBoxPlacedOnPlate;
    public System.Action<Box> OnBoxRemovedFromPlate;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
        // Auto-assign sprite renderer
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Setup rigidbody
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true; // Kutu dönmesin
        
        // Setup collider
        col.isTrigger = false;
        
        // Set tag
        gameObject.tag = "Box";
    }
    
    private void Start()
    {
        UpdateVisuals();
    }
    
    #endregion
    
    #region Pressure Plate Interaction
    
    /// <summary>
    /// Basınç plakasına yerleştirildiğinde çağrılır
    /// </summary>
    public void OnPlacedOnPressurePlate(PressurePlate plate)
    {
        if (isOnPressurePlate) return;
        
        isOnPressurePlate = true;
        currentPressurePlate = plate;
        
        Debug.Log($"📦 Box placed on pressure plate: {plate.name}");
        
        OnBoxPlacedOnPlate?.Invoke(this);
        UpdateVisuals();
    }
    
    /// <summary>
    /// Basınç plakasından kaldırıldığında çağrılır
    /// </summary>
    public void OnRemovedFromPressurePlate()
    {
        if (!isOnPressurePlate) return;
        
        isOnPressurePlate = false;
        currentPressurePlate = null;
        
        Debug.Log("📦 Box removed from pressure plate");
        
        OnBoxRemovedFromPlate?.Invoke(this);
        UpdateVisuals();
    }
    
    #endregion
    
    #region Push/Pull System
    
    /// <summary>
    /// Kutuyu it
    /// </summary>
    public void Push(Vector2 direction, float force)
    {
        if (!canBePushed) return;
        
        rb.AddForce(direction * force, ForceMode2D.Force);
        Debug.Log($"📦 Box pushed with force: {force}");
    }
    
    /// <summary>
    /// Kutuyu çek
    /// </summary>
    public void Pull(Vector2 direction, float force)
    {
        if (!canBePulled) return;
        
        rb.AddForce(direction * force, ForceMode2D.Force);
        Debug.Log($"📦 Box pulled with force: {force}");
    }
    
    #endregion
    
    #region Visual Feedback
    
    private void UpdateVisuals()
    {
        if (spriteRenderer == null) return;
        
        spriteRenderer.color = isOnPressurePlate ? highlightedColor : normalColor;
    }
    
    #endregion
    
    #region Public Interface
    
    public bool IsOnPressurePlate => isOnPressurePlate;
    public PressurePlate CurrentPressurePlate => currentPressurePlate;
    public float Weight => weight;
    public bool CanBePushed => canBePushed;
    public bool CanBePulled => canBePulled;
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Weight indicator
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
        
        // Push/Pull indicators
        if (canBePushed)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, Vector2.right * 0.3f);
        }
        
        if (canBePulled)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, Vector2.left * 0.3f);
        }
    }
    
    #endregion
}
