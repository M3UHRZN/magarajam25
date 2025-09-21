using UnityEngine;

/// <summary>
/// Yerdeki chip pickup objesi
/// </summary>
public class ChipPickup : MonoBehaviour
{
    [Header("Chip Data")]
    [SerializeField] private ChipData chipData;
    [SerializeField] private bool isRobotPickup = false;
    [SerializeField] private int robotId = -1;
    
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject glowEffect;
    
    [Header("Animation")]
    [SerializeField] private float floatHeight = 0.5f;
    [SerializeField] private float floatSpeed = 2f;
    
    private Vector3 startPosition;
    private bool canCollect = true;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        startPosition = transform.position;
        
        // SpriteRenderer'ı otomatik bul
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Collider2D ekle (trigger)
        if (GetComponent<Collider2D>() == null)
        {
            CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.5f;
        }
        
        // Layer'ı ayarla
        gameObject.layer = LayerMask.NameToLayer("Chip");
        
        UpdateVisuals();
    }
    
    private void Update()
    {
        // Floating animation
        if (canCollect)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
    
    #endregion
    
    #region Chip Management
    
    /// <summary>
    /// Chip verisini ayarla
    /// </summary>
    public void SetChipData(ChipData data)
    {
        chipData = data;
        UpdateVisuals();
    }
    
    /// <summary>
    /// Chip verisini al
    /// </summary>
    public ChipData GetChipData()
    {
        return chipData;
    }
    
    /// <summary>
    /// Chip toplanabilir mi?
    /// </summary>
    public bool CanCollect()
    {
        return canCollect && chipData != null;
    }
    
    /// <summary>
    /// Chip'i topla (artık toplanamaz)
    /// </summary>
    public void MarkAsCollected()
    {
        canCollect = false;
    }
    
    #endregion
    
    #region Visual Updates
    
    private void UpdateVisuals()
    {
        if (chipData == null) return;
        
        // Sprite'i güncelle
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = chipData.icon;
            spriteRenderer.color = chipData.chipColor;
        }
        
        // Glow effect'i güncelle
        if (glowEffect != null)
        {
            glowEffect.SetActive(canCollect);
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Chip türü
    /// </summary>
    public ChipType ChipType => chipData?.chipType ?? ChipType.DoubleJump;
    
    /// <summary>
    /// Chip adı
    /// </summary>
    public string ChipName => chipData?.chipName ?? "Unknown";
    
    /// <summary>
    /// Bu pickup robot pickup'ı mı?
    /// </summary>
    public bool IsRobotPickup() => isRobotPickup;
    
    /// <summary>
    /// Robot ID'sini al
    /// </summary>
    public int GetRobotId() => robotId;
    
    /// <summary>
    /// Robot pickup'ını ayarla
    /// </summary>
    public void SetRobotPickup(int id)
    {
        isRobotPickup = true;
        robotId = id;
        Debug.Log($"🤖 ChipPickup {name}: Set as robot pickup for Robot {id}");
    }
    
    /// <summary>
    /// Robot pickup'ını temizle
    /// </summary>
    public void ClearRobotPickup()
    {
        isRobotPickup = false;
        robotId = -1;
        Debug.Log($"🤖 ChipPickup {name}: Cleared robot pickup status");
    }
    
    #endregion
}
