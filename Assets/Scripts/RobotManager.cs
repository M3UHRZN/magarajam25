using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Manages the robot companion system for the player.
/// Handles robot collection, deployment, pathfinding, and command execution.
/// 
/// Features:
/// - Collect up to 6 robots per level
/// - Focus mode for robot control
/// - Click-to-move robot commands
/// - Robot pathfinding and state management
/// - Integration with ChipSystem for ability unlocks
/// </summary>
public class RobotManager : MonoBehaviour
{
    [Header("Robot Settings")]
    [SerializeField] private int maxRobots = 6;
    [SerializeField] public GameObject robotPrefab; // Made public so Robot class can access it
    [SerializeField] private Transform robotSpawnPoint;
    [SerializeField] private float robotMoveSpeed = 3f; // Used by Robot instances when created
    [SerializeField] private float commandRange = 10f;
    
    [Header("Focus Mode")]
    [SerializeField] private GameObject focusCursor;
    [SerializeField] private LayerMask walkableLayer = 1;
    [SerializeField] private Camera playerCamera;
    
    [Header("Pathfinding")]
    [SerializeField] private Tilemap walkableTilemap;
    [SerializeField] private LayerMask obstacleLayer = 0;
    
    // Robot Management
    private List<Robot> collectedRobots = new List<Robot>();
    private List<Robot> deployedRobots = new List<Robot>();
    private bool focusModeActive = false;
    
    // Input
    private PlayerInput playerInput;
    private InputAction clickAction;
    private InputAction robotFocusAction;
    private Mouse mouse;
    private Keyboard keyboard;
    
    // Components
    private ChipSystem chipSystem;
    private PlayerController playerController;
    
    // Events
    public System.Action<int> OnRobotCountChanged;
    public System.Action<bool> OnFocusModeChanged;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Find components
        playerInput = FindFirstObjectByType<PlayerInput>();
        chipSystem = FindFirstObjectByType<ChipSystem>();
        playerController = FindFirstObjectByType<PlayerController>();
        
        // Setup mouse and keyboard input
        mouse = Mouse.current;
        keyboard = Keyboard.current;
        
        // Setup camera
        if (playerCamera == null)
            playerCamera = Camera.main;
            
        // Setup focus cursor
        if (focusCursor != null)
            focusCursor.SetActive(false);
            
        // Setup robot spawn point
        if (robotSpawnPoint == null)
            robotSpawnPoint = transform;
    }
    
    private void Start()
    {
        // Initialize with no robots (level start)
        ResetRobots();
    }
    
    private void Update()
    {
        HandleFocusMode();
        UpdateRobots();
    }
    
    private void OnEnable()
    {
        if (playerInput != null)
        {
            clickAction = playerInput.actions["Attack"]; // Using Attack action for clicks
            robotFocusAction = playerInput.actions["RobotFocus"]; // Tab key
            
            if (clickAction != null)
                clickAction.performed += OnClickPerformed;
        }
    }
    
    private void OnDisable()
    {
        if (clickAction != null)
            clickAction.performed -= OnClickPerformed;
    }
    
    #endregion
    
    #region Robot Collection
    
    /// <summary>
    /// Collect a robot (called by robot pickup triggers)
    /// </summary>
    public bool CollectRobot()
    {
        if (collectedRobots.Count >= maxRobots)
        {
            Debug.Log("Cannot collect more robots - at maximum capacity!");
            return false;
        }
        
        // Create new robot with proper scale inheritance
        GameObject robotObj = Instantiate(robotPrefab, robotSpawnPoint.position, Quaternion.identity);
        
        // CRITICAL: Ensure the instantiated robot inherits ALL prefab properties
        if (robotPrefab != null)
        {
            // Force scale inheritance from prefab
            Vector3 prefabScale = robotPrefab.transform.localScale;
            robotObj.transform.localScale = prefabScale;
            
            Debug.Log($"🤖 Robot instantiated with prefab scale: {prefabScale}");
        }
        
        Robot robot = robotObj.GetComponent<Robot>();
        
        if (robot == null)
        {
            robot = robotObj.AddComponent<Robot>();
            Debug.LogWarning("⚠️ Robot component was null, added new one");
        }
        
        // Initialize robot
        robot.Initialize(this, collectedRobots.Count);
        
        // Force scale to be set correctly after initialization
        if (robotPrefab != null)
        {
            robotObj.transform.localScale = robotPrefab.transform.localScale;
            Debug.Log($"🤖 Robot scale forced after initialization: {robotObj.transform.localScale}");
        }
        
        // Add to collection
        collectedRobots.Add(robot);
        
        // Notify systems
        OnRobotCountChanged?.Invoke(collectedRobots.Count);
        
        // Update chip system
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(collectedRobots.Count);
        
        Debug.Log($"Robot collected! Total: {collectedRobots.Count}/{maxRobots}");
        return true;
    }
    
    /// <summary>
    /// Reset all robots (called at level end/start)
    /// </summary>
    public void ResetRobots()
    {
        // Destroy all robot GameObjects
        foreach (Robot robot in collectedRobots)
        {
            if (robot != null && robot.gameObject != null)
                Destroy(robot.gameObject);
        }
        
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null && robot.gameObject != null)
                Destroy(robot.gameObject);
        }
        
        // Clear lists
        collectedRobots.Clear();
        deployedRobots.Clear();
        
        // Notify systems
        OnRobotCountChanged?.Invoke(0);
        
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(0);
        
        Debug.Log("All robots reset for new level");
    }
    
    #endregion
    
    #region Focus Mode & Commands
    
    /// <summary>
    /// Get current focus mode state
    /// </summary>
    public bool GetFocusModeActive() => focusModeActive;
    
    
    /// <summary>
    /// Set focus mode state (called by PlayerController)
    /// </summary>
    public void SetFocusMode(bool active)
    {
        if (focusModeActive == active) return;
        
        focusModeActive = active;
        
        // Update cursor visibility
        if (focusCursor != null)
            focusCursor.SetActive(active);
        
        OnFocusModeChanged?.Invoke(active);
        
        Debug.Log($"Focus mode: {(active ? "ON" : "OFF")}");
    }
    
    private void HandleFocusMode()
    {
        if (!focusModeActive || mouse == null || playerCamera == null) return;
        
        // Update cursor position
        Vector2 mousePosition = mouse.position.ReadValue();
        Vector3 worldPosition = playerCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, playerCamera.nearClipPlane));
        worldPosition.z = 0;
        
        if (focusCursor != null)
        {
            focusCursor.transform.position = worldPosition;
        }
    }
    
    private void OnClickPerformed(InputAction.CallbackContext context)
    {
        // Check if Tab is held for robot command mode
        bool isTabHeld = keyboard != null && keyboard.tabKey.isPressed;
        
        Debug.Log($"Click performed! Tab held: {isTabHeld}, Focus mode: {focusModeActive}, Mouse: {mouse != null}, Camera: {playerCamera != null}");
        
        // Only process robot commands if Tab is held OR focus mode is active
        if (!isTabHeld && !focusModeActive)
        {
            Debug.Log("Tab not held and focus mode not active - ignoring click for robot commands");
            return;
        }
        
        if (mouse == null || playerCamera == null) 
        {
            Debug.Log("Cannot process click - missing requirements");
            return;
        }
        
        // Get click position in world space
        Vector2 mousePosition = mouse.position.ReadValue();
        Vector3 worldPosition = playerCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, playerCamera.nearClipPlane));
        worldPosition.z = 0;
        
        Debug.Log($"Click at world position: {worldPosition}");
        
        // Check if position is in range
        if (playerController != null)
        {
            float distance = Vector3.Distance(playerController.transform.position, worldPosition);
            Debug.Log($"Distance from player: {distance}, Max range: {commandRange}");
            
            if (distance > commandRange)
            {
                Debug.Log("Target position too far from player!");
                return;
            }
        }
        
        // Command available robots to move to position
        CommandRobotsToPosition(worldPosition);
    }
    
    /// <summary>
    /// Send robots forward (Q key command)
    /// </summary>
    public void SendRobotsForward()
    {
        if (deployedRobots.Count == 0) return;
        
        Vector3 forwardPosition = transform.position + Vector3.right * 3f;
        if (playerController != null && !playerController.FacingRight)
            forwardPosition = transform.position + Vector3.left * 3f;
        
        CommandRobotsToPosition(forwardPosition);
        Debug.Log("Robots sent forward!");
    }
    
    /// <summary>
    /// Call robots back (R key command)
    /// </summary>
    public void CallRobotsBack()
    {
        if (deployedRobots.Count == 0) return;
        
        Vector3 backPosition = transform.position;
        CommandRobotsToPosition(backPosition);
        Debug.Log("Robots called back!");
    }
    
    private void CommandRobotsToPosition(Vector3 targetPosition)
    {
        Debug.Log($"Commanding robots to position: {targetPosition}");
        Debug.Log($"Collected robots: {collectedRobots.Count}, Deployed robots: {deployedRobots.Count}");
        
        // Check if position is walkable
        if (!IsPositionWalkable(targetPosition))
        {
            Debug.Log("Target position is not walkable!");
            return;
        }
        
        // Only command if there are deployed robots
        if (deployedRobots.Count == 0)
        {
            Debug.Log("No deployed robots to command!");
            return;
        }
        
        Debug.Log($"About to command robots. Deployed count: {deployedRobots.Count}");
        
        // Command all deployed robots with spacing
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Calculate individual target position for each robot
                Vector3 individualTarget = CalculateRobotTargetPosition(targetPosition, i, deployedRobots.Count);
                
                Debug.Log($"Commanding robot {robot.GetRobotId()} to move to {individualTarget}");
                robot.MoveTo(individualTarget);
            }
        }
        
        Debug.Log($"Commanded {deployedRobots.Count} robots to move");
    }
    
    #endregion
    
    #region Robot Deployment
    
    private void DeployAllRobots()
    {
        // Move all collected robots to deployed list
        deployedRobots.AddRange(collectedRobots);
        collectedRobots.Clear();
        
        // Get player position for spawning
        Vector3 playerPos = playerController != null ? playerController.transform.position : transform.position;
        
        // Position robots around player with better spacing
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Create a formation around the player
                Vector3 spawnPos = CalculateRobotFormationPosition(playerPos, i, deployedRobots.Count);
                robot.transform.position = spawnPos;
                robot.SetDeployed(true);
                
                // Activate robot GameObject
                robot.gameObject.SetActive(true);
                
                Debug.Log($"Robot {i} deployed at position: {spawnPos} (player pos: {playerPos})");
            }
        }
        
        Debug.Log($"Deployed {deployedRobots.Count} robots around player at {playerPos}");
        
        // Notify UI system about deployment
        OnRobotCountChanged?.Invoke(collectedRobots.Count);
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(collectedRobots.Count);
    }
    
    /// <summary>
    /// Calculate formation position for robot deployment
    /// </summary>
    private Vector3 CalculateRobotFormationPosition(Vector3 playerPos, int robotIndex, int totalRobots)
    {
        float spacing = 1.5f; // Robotlar arası mesafe
        float rowSpacing = 1.2f; // Satırlar arası mesafe
        
        // İlk robot player'ın arkasında
        if (robotIndex == 0)
        {
            return playerPos + Vector3.left * spacing;
        }
        
        // Diğer robotlar için formation hesapla
        int robotsPerRow = 3; // Her satırda maksimum 3 robot
        int row = robotIndex / robotsPerRow;
        int col = robotIndex % robotsPerRow;
        
        // Pozisyon hesapla
        float xOffset = (col - 1) * spacing; // -1, 0, 1 pozisyonları
        float yOffset = -row * rowSpacing; // Arkaya doğru
        
        Vector3 formationPos = playerPos + new Vector3(xOffset, yOffset, 0);
        
        return formationPos;
    }
    
    /// <summary>
    /// Calculate individual target position for robot movement
    /// </summary>
    private Vector3 CalculateRobotTargetPosition(Vector3 baseTarget, int robotIndex, int totalRobots)
    {
        float spacing = 1.2f; // Robotlar arası mesafe
        
        // Tek robot varsa direkt hedefe git
        if (totalRobots == 1)
        {
            return baseTarget;
        }
        
        // Çoklu robot için formation hesapla
        int robotsPerRow = 3; // Her satırda maksimum 3 robot
        int row = robotIndex / robotsPerRow;
        int col = robotIndex % robotsPerRow;
        
        // Pozisyon hesapla (hedef noktanın etrafında)
        float xOffset = (col - 1) * spacing; // -1, 0, 1 pozisyonları
        float yOffset = row * spacing * 0.8f; // Öne doğru (satırlar)
        
        Vector3 individualTarget = baseTarget + new Vector3(xOffset, yOffset, 0);
        
        return individualTarget;
    }
    
    #endregion
    
    #region Pathfinding & Validation
    
    private bool IsPositionWalkable(Vector3 position)
    {
        // Check if there's a walkable tile at this position
        if (walkableTilemap != null)
        {
            Vector3Int cellPosition = walkableTilemap.WorldToCell(position);
            TileBase tile = walkableTilemap.GetTile(cellPosition);
            
            if (tile == null)
                return false;
        }
        
        // Check for obstacles
        Collider2D obstacle = Physics2D.OverlapCircle(position, 0.2f, obstacleLayer);
        return obstacle == null;
    }
    
    #endregion
    
    #region Robot Management
    
    private void UpdateRobots()
    {
        // Update all deployed robots
        for (int i = deployedRobots.Count - 1; i >= 0; i--)
        {
            Robot robot = deployedRobots[i];
            
            if (robot == null)
            {
                deployedRobots.RemoveAt(i);
                continue;
            }
            
            // Robot update logic is handled by the Robot class itself
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Check if player has any robots
    /// </summary>
    public bool HasRobots()
    {
        return (collectedRobots.Count + deployedRobots.Count) > 0;
    }
    
    /// <summary>
    /// Get total robot count
    /// </summary>
    public int GetTotalRobotCount()
    {
        return collectedRobots.Count + deployedRobots.Count;
    }
    
    /// <summary>
    /// Get collected robot count
    /// </summary>
    public int GetCollectedRobotCount()
    {
        return collectedRobots.Count;
    }
    
    /// <summary>
    /// Get deployed robot count
    /// </summary>
    public int GetDeployedRobotCount()
    {
        return deployedRobots.Count;
    }
    
    /// <summary>
    /// Get all deployed robots
    /// </summary>
    public List<Robot> GetDeployedRobots()
    {
        return new List<Robot>(deployedRobots);
    }
    
    /// <summary>
    /// Force recall all robots
    /// </summary>
    public void RecallAllRobots()
    {
        Debug.Log($"Starting recall for {deployedRobots.Count} robots...");
        
        // Start recall for each deployed robot
        foreach (Robot robot in deployedRobots.ToList()) // ToList to avoid modification during iteration
        {
            if (robot != null)
            {
                robot.StartRecall(playerController.transform);
            }
        }
        
        Debug.Log($"Recall command sent to {deployedRobots.Count} robots");
    }
    
    /// <summary>
    /// Respawn all collected robots at spawn point (Z key command)
    /// If no collected robots, respawn deployed robots at spawn point
    /// </summary>
    public void RespawnRobots()
    {
        Debug.Log($"🔄 RespawnRobots called! Collected: {collectedRobots.Count}, Deployed: {deployedRobots.Count}");
        
        // If no collected robots, try to respawn deployed robots at spawn point
        if (collectedRobots.Count == 0 && deployedRobots.Count > 0)
        {
            Debug.Log("🔄 No collected robots, but found deployed robots. Moving them to spawn point...");
            RespawnDeployedRobotsAtSpawnPoint();
            return;
        }
        
        if (collectedRobots.Count == 0)
        {
            Debug.Log("❌ No robots to respawn! (Neither collected nor deployed)");
            Debug.Log($"📊 Robot status - Collected: {collectedRobots.Count}, Deployed: {deployedRobots.Count}");
            return;
        }
        
        Debug.Log($"✅ Respawning {collectedRobots.Count} robots at spawn point");
        
        // Get spawn point position
        Vector3 spawnPos = robotSpawnPoint != null ? robotSpawnPoint.position : transform.position;
        Debug.Log($"📍 Spawn position: {spawnPos}");
        
        // Store collected robots count before moving them
        int robotsToSpawn = collectedRobots.Count;
        
        // Move all collected robots to deployed list
        deployedRobots.AddRange(collectedRobots);
        collectedRobots.Clear();
        
        Debug.Log($"📋 Moved {robotsToSpawn} robots from collected to deployed list");
        
        // Position robots around spawn point with better spacing
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Create a formation around the spawn point
                Vector3 robotSpawnPos = CalculateRobotFormationPosition(spawnPos, i, deployedRobots.Count);
                robot.transform.position = robotSpawnPos;
                
                // Activate robot GameObject FIRST
                robot.gameObject.SetActive(true);
                
                robot.SetDeployed(true); // This will enable recall capability
                
                // Re-initialize robot after SetActive to ensure everything works
                if (robot != null)
                {
                    // OnEnable will automatically call SetupPhysics
                    var spriteRenderer = robot.GetComponentInChildren<SpriteRenderer>();
                    if (spriteRenderer != null)
                    {
                        spriteRenderer.enabled = true;
                    }
                    
                    Debug.Log($"🔧 Robot {i} re-initialized after SetActive");
                }
                
                // Force refresh renderer visibility to fix visible=False issue
                var renderers = robot.GetComponentsInChildren<Renderer>();
                foreach (var renderer in renderers)
                {
                    // Completely reset the renderer
                    renderer.enabled = false;
                    renderer.enabled = true;
                    
                    // Force Unity to refresh the renderer by toggling its GameObject
                    GameObject rendererObj = renderer.gameObject;
                    if (rendererObj != robot.gameObject)
                    {
                        rendererObj.SetActive(false);
                        rendererObj.SetActive(true);
                    }
                    
                    // Force material refresh
                    if (renderer.material != null)
                    {
                        Material mat = renderer.material;
                        renderer.material = null;
                        renderer.material = mat;
                    }
                    
                    // Ensure the renderer is in the correct layer
                    rendererObj.layer = robot.gameObject.layer;
                    
                    Debug.Log($"🔧 Renderer {renderer.name} reset - enabled: {renderer.enabled}, visible: {renderer.isVisible}");
                }
                
                // Debug robot state after activation
                Debug.Log($"🤖 Robot {i} ({robot.name}) respawned at position: {robotSpawnPos}");
                Debug.Log($"  - GameObject.activeSelf: {robot.gameObject.activeSelf}");
                Debug.Log($"  - GameObject.activeInHierarchy: {robot.gameObject.activeInHierarchy}");
                Debug.Log($"  - Transform.position: {robot.transform.position}");
                Debug.Log($"  - IsDeployed: {robot.IsDeployed()}");
                Debug.Log($"  - Renderer count: {renderers.Length}");
                foreach (var renderer in renderers)
                {
                    Debug.Log($"    * {renderer.name}: enabled={renderer.enabled}, visible={renderer.isVisible}");
                    
                    // Check if camera can see this renderer
                    if (playerCamera != null)
                    {
                        bool isInCameraView = GeometryUtility.TestPlanesAABB(
                            GeometryUtility.CalculateFrustumPlanes(playerCamera), 
                            renderer.bounds
                        );
                        Debug.Log($"      Camera can see: {isInCameraView}, Bounds: {renderer.bounds}");
                    }
                }
            }
            else
            {
                Debug.LogError($"❌ Robot {i} is NULL in deployed list!");
            }
        }
        
        Debug.Log($"✅ Successfully respawned {deployedRobots.Count} robots around spawn point at {spawnPos}");
        
        // Notify UI system about deployment
        OnRobotCountChanged?.Invoke(collectedRobots.Count);
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(collectedRobots.Count);
    }
    
    /// <summary>
    /// Move deployed robots to spawn point (when Z is pressed but no collected robots)
    /// </summary>
    private void RespawnDeployedRobotsAtSpawnPoint()
    {
        if (deployedRobots.Count == 0)
        {
            Debug.Log("❌ No deployed robots to move to spawn point!");
            return;
        }
        
        Debug.Log($"🔄 Moving {deployedRobots.Count} deployed robots to spawn point");
        
        // Get spawn point position
        Vector3 spawnPos = robotSpawnPoint != null ? robotSpawnPoint.position : transform.position;
        Debug.Log($"📍 Spawn position: {spawnPos}");
        
        // Move all deployed robots to spawn point
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Create a formation around the spawn point
                Vector3 robotSpawnPos = CalculateRobotFormationPosition(spawnPos, i, deployedRobots.Count);
                robot.transform.position = robotSpawnPos;
                
                // Ensure robot is active and visible FIRST
                robot.gameObject.SetActive(true);
                
                // IMPORTANT: Set deployed to true to enable robot functionality
                robot.SetDeployed(true);
                
                // Re-initialize robot after SetActive to ensure everything works
                if (robot != null)
                {
                    // OnEnable will automatically call SetupPhysics
                    var spriteRenderer = robot.GetComponentInChildren<SpriteRenderer>();
                    if (spriteRenderer != null)
                    {
                        spriteRenderer.enabled = true;
                    }
                    
                    Debug.Log($"🔧 Robot {i} re-initialized after SetActive (RespawnDeployed)");
                }
                
                // Force refresh renderer visibility
                var renderers = robot.GetComponentsInChildren<Renderer>();
                foreach (var renderer in renderers)
                {
                    // Completely reset the renderer
                    renderer.enabled = false;
                    renderer.enabled = true;
                    
                    // Force Unity to refresh the renderer by toggling its GameObject
                    GameObject rendererObj = renderer.gameObject;
                    if (rendererObj != robot.gameObject)
                    {
                        rendererObj.SetActive(false);
                        rendererObj.SetActive(true);
                    }
                    
                    // Force material refresh
                    if (renderer.material != null)
                    {
                        Material mat = renderer.material;
                        renderer.material = null;
                        renderer.material = mat;
                    }
                    
                    // Ensure the renderer is in the correct layer
                    rendererObj.layer = robot.gameObject.layer;
                }
                
                Debug.Log($"🤖 Robot {i} ({robot.name}) moved to spawn point: {robotSpawnPos}");
                Debug.Log($"  - GameObject.activeSelf: {robot.gameObject.activeSelf}");
                Debug.Log($"  - GameObject.activeInHierarchy: {robot.gameObject.activeInHierarchy}");
                Debug.Log($"  - Renderer count: {renderers.Length}");
                foreach (var renderer in renderers)
                {
                    Debug.Log($"    * {renderer.name}: enabled={renderer.enabled}, visible={renderer.isVisible}");
                }
            }
        }
        
        Debug.Log($"✅ Successfully moved {deployedRobots.Count} robots to spawn point at {spawnPos}");
    }
    
    /// <summary>
    /// Called when a robot completes its recall
    /// </summary>
    public void OnRobotRecalled(Robot robot)
    {
        if (deployedRobots.Contains(robot))
        {
            deployedRobots.Remove(robot);
            collectedRobots.Add(robot);
            
            robot.SetDeployed(false);
            robot.transform.position = robotSpawnPoint.position;
            
            // Deactivate robot when collected (robots should be hidden when collected)
            robot.gameObject.SetActive(false);
            
            Debug.Log($"Robot {robot.GetInstanceID()} recalled successfully! Collected robots count: {collectedRobots.Count}");
            
            // Notify systems about robot count change
            OnRobotCountChanged?.Invoke(collectedRobots.Count);
            if (chipSystem != null)
                chipSystem.OnRobotCountChanged(collectedRobots.Count);
                
            // Check if all robots are recalled
            if (deployedRobots.Count == 0)
            {
                Debug.Log($"All robots recalled successfully! Total collected: {collectedRobots.Count}");
            }
        }
    }
    
    #endregion
    
    #region Debug
    
    private void OnDrawGizmosSelected()
    {
        // Draw command range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, commandRange);
        
        // Draw robot positions
        Gizmos.color = Color.green;
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null)
            {
                Gizmos.DrawWireSphere(robot.transform.position, 0.3f);
            }
        }
    }
    
    #endregion
}