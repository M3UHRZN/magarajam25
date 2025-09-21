using UnityEngine;

/// <summary>
/// Kutu düştüğünde tetiklenen basınç plakası
/// </summary>
public class PressurePlate : MonoBehaviour
{
    [Header("Pressure Plate Settings")]
    [SerializeField] private float detectionRadius = 0.5f;
    [SerializeField] private LayerMask boxLayerMask = 1;
    [SerializeField] private string boxTag = "Box";
    
    [Header("Visual Settings")]
    [SerializeField] private SpriteRenderer plateRenderer;
    [SerializeField] private Sprite inactiveSprite; // Pasif hal sprite'ı
    [SerializeField] private Sprite activeSprite; // Aktif hal sprite'ı
    [SerializeField] private Transform detectionPoint;
    
    [Header("Events")]
    [SerializeField] private PressurePlateEvent[] events;
    
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveThreshold = 0.1f;
    
    // State
    private bool isActivated = false;
    private Box currentBox;
    
    // Moving objects
    private System.Collections.Generic.List<MovingObject> movingObjects = new System.Collections.Generic.List<MovingObject>();
    
    // Events
    public System.Action<PressurePlate> OnPlateActivated;
    public System.Action<PressurePlate> OnPlateDeactivated;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Auto-assign sprite renderer
        if (plateRenderer == null)
            plateRenderer = GetComponent<SpriteRenderer>();
        
        // Setup detection point
        if (detectionPoint == null)
        {
            GameObject detectionObj = new GameObject("DetectionPoint");
            detectionObj.transform.SetParent(transform);
            detectionObj.transform.localPosition = Vector3.zero;
            detectionPoint = detectionObj.transform;
        }
        
        // Setup collider
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider2D>();
        }
        col.isTrigger = true;
    }
    
    private void Start()
    {
        UpdateVisuals();
    }
    
    private void Update()
    {
        CheckForBox();
        UpdateMovingObjects();
    }
    
    #endregion
    
    #region Detection
    
    private void CheckForBox()
    {
        // OverlapCircle ile kutu kontrolü
        Collider2D detectedBox = Physics2D.OverlapCircle(detectionPoint.position, detectionRadius, boxLayerMask);
        
        if (detectedBox != null && detectedBox.CompareTag(boxTag))
        {
            Box box = detectedBox.GetComponent<Box>();
            if (box != null && !isActivated)
            {
                ActivatePlate(box);
            }
        }
        else if (isActivated)
        {
            DeactivatePlate();
        }
    }
    
    #endregion
    
    #region Activation
    
    private void ActivatePlate(Box box)
    {
        if (isActivated) return;
        
        isActivated = true;
        currentBox = box;
        
        // Kutuya bilgi ver
        box.OnPlacedOnPressurePlate(this);
        
        Debug.Log($"🔴 Pressure plate activated by box: {box.name}");
        
        // Eventleri tetikle
        TriggerEvents();
        
        // Visual feedback
        UpdateVisuals();
        
        // Event
        OnPlateActivated?.Invoke(this);
    }
    
    private void DeactivatePlate()
    {
        if (!isActivated) return;
        
        isActivated = false;
        
        // Kutudan bilgi al
        if (currentBox != null)
        {
            currentBox.OnRemovedFromPressurePlate();
            currentBox = null;
        }
        
        Debug.Log("🔴 Pressure plate deactivated");
        
        // Eventleri tetikle
        TriggerEvents();
        
        // Visual feedback
        UpdateVisuals();
        
        // Event
        OnPlateDeactivated?.Invoke(this);
    }
    
    #endregion
    
    #region Events
    
    private void TriggerEvents()
    {
        if (events == null || events.Length == 0) return;
        
        foreach (var plateEvent in events)
        {
            if (plateEvent == null) continue;
            
            switch (plateEvent.eventType)
            {
                case PressurePlateEventType.SetActiveTrue:
                    SetObjectActive(plateEvent.targetObject, true);
                    break;
                    
                case PressurePlateEventType.SetActiveFalse:
                    SetObjectActive(plateEvent.targetObject, false);
                    break;
                    
                case PressurePlateEventType.MoveToPosition:
                    MoveObjectToPosition(plateEvent.targetObject, plateEvent.targetPosition);
                    break;
            }
        }
    }
    
    private void SetObjectActive(GameObject obj, bool active)
    {
        if (obj == null) return;
        
        obj.SetActive(active);
        Debug.Log($"🔴 Set {obj.name} active: {active}");
    }
    
    private void MoveObjectToPosition(GameObject obj, Transform targetPosition)
    {
        if (obj == null || targetPosition == null) return;
        
        // Instant move yerine lerp ile hareket
        MovingObject movingObj = new MovingObject
        {
            obj = obj,
            startPosition = obj.transform.position,
            targetPosition = targetPosition.position,
            moveTime = 0f,
            totalMoveTime = Vector3.Distance(obj.transform.position, targetPosition.position) / moveSpeed
        };
        
        movingObjects.Add(movingObj);
        Debug.Log($"🔴 Started moving {obj.name} to position: {targetPosition.name}");
    }
    
    private void UpdateMovingObjects()
    {
        for (int i = movingObjects.Count - 1; i >= 0; i--)
        {
            MovingObject movingObj = movingObjects[i];
            
            if (movingObj.obj == null)
            {
                movingObjects.RemoveAt(i);
                continue;
            }
            
            movingObj.moveTime += Time.deltaTime;
            
            if (movingObj.moveTime >= movingObj.totalMoveTime)
            {
                // Hareket tamamlandı
                movingObj.obj.transform.position = movingObj.targetPosition;
                movingObjects.RemoveAt(i);
                Debug.Log($"🔴 Finished moving {movingObj.obj.name}");
            }
            else
            {
                // Lerp ile hareket
                float t = movingObj.moveTime / movingObj.totalMoveTime;
                movingObj.obj.transform.position = Vector3.Lerp(movingObj.startPosition, movingObj.targetPosition, t);
                movingObjects[i] = movingObj; // Update the struct
            }
        }
    }
    
    #endregion
    
    #region Visual Feedback
    
    private void UpdateVisuals()
    {
        if (plateRenderer == null) return;
        
        // Sprite değişimi
        if (isActivated)
        {
            // Aktif sprite
            if (activeSprite != null)
            {
                plateRenderer.sprite = activeSprite;
                Debug.Log($"🟢 PressurePlate {name}: Sprite changed to ACTIVE");
            }
        }
        else
        {
            // Pasif sprite
            if (inactiveSprite != null)
            {
                plateRenderer.sprite = inactiveSprite;
                Debug.Log($"🔴 PressurePlate {name}: Sprite changed to INACTIVE");
            }
        }
    }
    
    #endregion
    
    #region Public Interface
    
    public bool IsActivated => isActivated;
    public Box CurrentBox => currentBox;
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Detection radius
        Gizmos.color = isActivated ? Color.green : Color.red;
        Vector3 center = detectionPoint != null ? detectionPoint.position : transform.position;
        Gizmos.DrawWireSphere(center, detectionRadius);
        
        // Event connections
        if (events != null)
        {
            foreach (var plateEvent in events)
            {
                if (plateEvent == null || plateEvent.targetObject == null) continue;
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, plateEvent.targetObject.transform.position);
            }
        }
    }
    
    #endregion
}

/// <summary>
/// Basınç plakası event türleri
/// </summary>
public enum PressurePlateEventType
{
    SetActiveTrue,
    SetActiveFalse,
    MoveToPosition
}

/// <summary>
/// Basınç plakası event verisi
/// </summary>
[System.Serializable]
public class PressurePlateEvent
{
    [Header("Event Settings")]
    public PressurePlateEventType eventType;
    
    [Header("Target Objects")]
    public GameObject targetObject;
    public Transform targetPosition;
    
    [Header("Event Description")]
    public string description = "Pressure plate event";
}

/// <summary>
/// Hareket eden obje verisi
/// </summary>
public struct MovingObject
{
    public GameObject obj;
    public Vector3 startPosition;
    public Vector3 targetPosition;
    public float moveTime;
    public float totalMoveTime;
}
