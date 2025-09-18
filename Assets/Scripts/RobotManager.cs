using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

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
    [SerializeField] private GameObject robotPrefab;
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
    private Mouse mouse;
    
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
        
        // Setup mouse input
        mouse = Mouse.current;
        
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
        
        // Create new robot
        GameObject robotObj = Instantiate(robotPrefab, robotSpawnPoint.position, Quaternion.identity);
        Robot robot = robotObj.GetComponent<Robot>();
        
        if (robot == null)
        {
            robot = robotObj.AddComponent<Robot>();
        }
        
        // Initialize robot
        robot.Initialize(this, collectedRobots.Count);
        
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
        if (!focusModeActive || mouse == null || playerCamera == null) return;
        
        // Get click position in world space
        Vector2 mousePosition = mouse.position.ReadValue();
        Vector3 worldPosition = playerCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, playerCamera.nearClipPlane));
        worldPosition.z = 0;
        
        // Check if position is in range
        if (playerController != null)
        {
            float distance = Vector3.Distance(playerController.transform.position, worldPosition);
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
        if (playerController != null && !playerController.IsFacingRight())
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
        // Check if position is walkable
        if (!IsPositionWalkable(targetPosition))
        {
            Debug.Log("Target position is not walkable!");
            return;
        }
        
        // Deploy robots if they're not already deployed
        if (deployedRobots.Count == 0 && collectedRobots.Count > 0)
        {
            DeployAllRobots();
        }
        
        // Command all deployed robots
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null)
            {
                robot.MoveTo(targetPosition);
            }
        }
    }
    
    #endregion
    
    #region Robot Deployment
    
    private void DeployAllRobots()
    {
        // Move all collected robots to deployed list
        deployedRobots.AddRange(collectedRobots);
        collectedRobots.Clear();
        
        // Position robots around player
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Position robots in a line behind the player
                Vector3 spawnPos = transform.position + Vector3.left * (i + 1) * 0.5f;
                robot.transform.position = spawnPos;
                robot.SetDeployed(true);
            }
        }
        
        Debug.Log($"Deployed {deployedRobots.Count} robots");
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
        // Move deployed robots back to collected
        collectedRobots.AddRange(deployedRobots);
        
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null)
            {
                robot.SetDeployed(false);
                robot.transform.position = robotSpawnPoint.position;
            }
        }
        
        deployedRobots.Clear();
        Debug.Log("All robots recalled");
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