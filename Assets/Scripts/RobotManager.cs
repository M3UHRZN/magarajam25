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
    
    [Header("Robot Spawn Points")]
    [SerializeField] private Transform[] robotSpawnPoints = new Transform[6]; // 6 spesifik spawn point
    
    [Header("Click to Move")]
    [SerializeField] private LayerMask walkableLayer = -1; // Tüm layer'ları kabul et
    [SerializeField] private Camera playerCamera;
    
    [Header("Pathfinding")]
    [SerializeField] private Tilemap walkableTilemap;
    [SerializeField] private LayerMask obstacleLayer = 0;
    
    // Robot Management
    private List<Robot> collectedRobots = new List<Robot>();
    private List<Robot> deployedRobots = new List<Robot>();
    private bool canSpawnRobots = false; // R tuşu ile toplandıktan sonra spawn edilebilir
    private int totalCollectedRobots = 0; // Toplam toplanan robot sayısı (slot hesabı için)
    
    // Input
    private PlayerInput playerInput;
    private Mouse mouse;
    private Keyboard keyboard;
    
    // Components
    private ChipSystem chipSystem;
    private PlayerController playerController;
    
    // Events
    public System.Action<int> OnRobotCountChanged;
    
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
            
            
        // Setup robot spawn point
        if (robotSpawnPoint == null)
            robotSpawnPoint = transform;
            
        // Setup robot spawn points if not assigned
        SetupRobotSpawnPoints();
    }
    
    private void Start()
    {
        // Initialize with no robots (level start)
        ResetRobots();
    }
    
    private void Update()
    {
        UpdateRobots();
        HandleRobotCollection();
        HandleClickToMove();
    }
    
    /// <summary>
    /// R tuşu ile robot toplama
    /// </summary>
    private void HandleRobotCollection()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            CollectDeployedRobots();
        }
    }
    
    /// <summary>
    /// Sahada aktif olan robotları topla
    /// </summary>
    private void CollectDeployedRobots()
    {
        if (deployedRobots.Count == 0)
        {
            return;
        }
        
        
        // Deployed robotları collected'a taşı
        collectedRobots.AddRange(deployedRobots);
        
        // Sahada aktif olan robotları gizle
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null && robot.gameObject != null)
            {
                robot.gameObject.SetActive(false);
            }
        }
        
        deployedRobots.Clear();
        
        // Artık Z tuşu ile spawn edilebilir
        canSpawnRobots = true;
        
        
        // Robot sayısını güncelle
        OnRobotCountChanged?.Invoke(collectedRobots.Count);
    }
    
    private void OnEnable()
    {
        // Input handling is now done directly in Update() with mouse input
    }
    
    private void OnDisable()
    {
        // Input handling is now done directly in Update() with mouse input
    }
    
    #endregion
    
    #region Spawn Point Setup
    
    /// <summary>
    /// Setup robot spawn points if not manually assigned
    /// </summary>
    private void SetupRobotSpawnPoints()
    {
        // Eğer spawn point'ler manuel olarak atanmamışsa otomatik oluştur
        bool needsSetup = false;
        for (int i = 0; i < robotSpawnPoints.Length; i++)
        {
            if (robotSpawnPoints[i] == null)
            {
                needsSetup = true;
                break;
            }
        }
        
        if (needsSetup)
        {
            
            Vector3 basePos = robotSpawnPoint != null ? robotSpawnPoint.position : transform.position;
            
            // 6 robot için optimize edilmiş pozisyonlar
            Vector3[] positions = new Vector3[]
            {
                basePos + new Vector3(-1.5f, 0f, 0f),     // Robot 0: Sol
                basePos + new Vector3(1.5f, 0f, 0f),      // Robot 1: Sağ  
                basePos + new Vector3(-3f, 0f, 0f),       // Robot 2: Sol-2
                basePos + new Vector3(3f, 0f, 0f),        // Robot 3: Sağ-2
                basePos + new Vector3(-1.5f, 1.5f, 0f),   // Robot 4: Sol-Üst
                basePos + new Vector3(1.5f, 1.5f, 0f)     // Robot 5: Sağ-Üst
            };
            
            for (int i = 0; i < robotSpawnPoints.Length && i < positions.Length; i++)
            {
                if (robotSpawnPoints[i] == null)
                {
                    GameObject spawnPointObj = new GameObject($"RobotSpawnPoint_{i}");
                    spawnPointObj.transform.SetParent(transform);
                    spawnPointObj.transform.position = positions[i];
                    robotSpawnPoints[i] = spawnPointObj.transform;
                    
                }
            }
        }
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
            
        }
        
        Robot robot = robotObj.GetComponent<Robot>();
        
        if (robot == null)
        {
            robot = robotObj.AddComponent<Robot>();
        }
        
        // Initialize robot
        robot.Initialize(this, collectedRobots.Count);
        
        // Force scale to be set correctly after initialization
        if (robotPrefab != null)
        {
            robotObj.transform.localScale = robotPrefab.transform.localScale;
        }
        
        // Add to collection
        collectedRobots.Add(robot);
        
        // Toplam toplanan robot sayısını artır (slot hesabı için)
        totalCollectedRobots++;
        
        // Robot pickup ile toplandığında spawn edilebilir hale getir
        canSpawnRobots = true;
        
        // Notify systems
        OnRobotCountChanged?.Invoke(collectedRobots.Count);
        
        // Update chip system
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(collectedRobots.Count);
        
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
        
    }
    
    #endregion
    
    #region Focus Mode & Commands
    
    
    
    
    /// <summary>
    /// Sol tıkla robotları hareket ettir
    /// </summary>
    private void HandleClickToMove()
    {
        if (mouse == null || playerCamera == null)
        {
            Debug.Log("❌ Mouse or camera not found!");
            return;
        }
        
        if (!canSpawnRobots)
        {
            Debug.Log("❌ Can't move robots - canSpawnRobots is false!");
            return;
        }
        
        if (deployedRobots.Count == 0)
        {
            Debug.Log("❌ No deployed robots to move!");
            return;
        }
        
        // Sol tık kontrolü
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Debug.Log("🖱️ Left click detected!");
            
            // Mouse pozisyonunu world space'e çevir
            Vector2 mousePosition = mouse.position.ReadValue();
            Vector3 worldPosition = playerCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, playerCamera.nearClipPlane));
            worldPosition.z = 0;
            
            Debug.Log($"🎯 Click position: {worldPosition}");
            
            // Tıklanan pozisyonu kontrol et
            if (IsValidMovePosition(worldPosition))
            {
                Debug.Log("✅ Valid position, sending robots!");
                // Tüm deployed robotları o pozisyona gönder
                SendRobotsToPosition(worldPosition);
            }
            else
            {
                Debug.Log("❌ Invalid position - not walkable or too far!");
            }
        }
    }
    
    /// <summary>
    /// Pozisyonun geçerli olup olmadığını kontrol et
    /// </summary>
    private bool IsValidMovePosition(Vector3 position)
    {
        // Walkable layer kontrolü (eğer ayarlanmışsa)
        if (walkableLayer != 0) // 0 = Nothing layer
        {
            Collider2D hit = Physics2D.OverlapPoint(position, walkableLayer);
            if (hit == null)
            {
                Debug.Log($"❌ Position not walkable: {position} (Layer: {walkableLayer.value})");
                return false;
            }
            Debug.Log($"✅ Position is walkable: {position}");
        }
        else
        {
            Debug.Log($"✅ No walkable layer check - accepting all positions");
        }
        
        // Player'dan çok uzak değilse
        if (playerController != null)
        {
            float distance = Vector3.Distance(playerController.transform.position, position);
            if (distance > commandRange)
            {
                Debug.Log($"❌ Position too far: {distance:F1}m (max: {commandRange}m)");
                return false;
            }
            Debug.Log($"✅ Position in range: {distance:F1}m");
        }
        
        return true;
    }
    
    /// <summary>
    /// Robotları belirli pozisyona gönder
    /// </summary>
    private void SendRobotsToPosition(Vector3 position)
    {
        foreach (Robot robot in deployedRobots)
        {
            if (robot != null && robot.gameObject.activeInHierarchy)
            {
                robot.MoveToPosition(position);
            }
        }
        
        Debug.Log($"🤖 Sent {deployedRobots.Count} robots to position: {position}");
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
    }
    
    /// <summary>
    /// Call robots back (R key command)
    /// </summary>
    public void CallRobotsBack()
    {
        if (deployedRobots.Count == 0) return;
        
        Vector3 backPosition = transform.position;
        CommandRobotsToPosition(backPosition);
    }
    
    /// <summary>
    /// Send robots up (Y key command) - for wall climbing
    /// </summary>
    public void SendRobotsUp()
    {
        if (deployedRobots.Count == 0) return;
        
        Vector3 upPosition = transform.position + Vector3.up * 3f;
        CommandRobotsToPosition(upPosition);
    }
    
    private void CommandRobotsToPosition(Vector3 targetPosition)
    {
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
        
        // Command all deployed robots with spacing
        for (int i = 0; i < deployedRobots.Count; i++)
        {
            Robot robot = deployedRobots[i];
            if (robot != null)
            {
                // Calculate individual target position for each robot
                Vector3 individualTarget = CalculateRobotTargetPosition(targetPosition, i, deployedRobots.Count);
                robot.MoveToPosition(individualTarget);
            }
        }
        
        Debug.Log($"Commanded {deployedRobots.Count} robots to move to {targetPosition}");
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
                
            }
        }
        
        
        // Notify UI system about deployment
        OnRobotCountChanged?.Invoke(GetTotalRobotCount());
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(GetTotalRobotCount());
    }
    
    /// <summary>
    /// Calculate formation position for robot deployment
    /// </summary>
    private Vector3 CalculateRobotFormationPosition(Vector3 basePos, int robotIndex, int totalRobots)
    {
        // Eğer spesifik spawn point'ler ayarlanmışsa onları kullan
        if (robotSpawnPoints != null && robotIndex < robotSpawnPoints.Length && robotSpawnPoints[robotIndex] != null)
        {
            return robotSpawnPoints[robotIndex].position;
        }
        
        // Fallback: Manuel pozisyonlar (6 robot için optimize edilmiş)
        Vector3[] manualPositions = new Vector3[]
        {
            basePos + new Vector3(-1.5f, 0f, 0f),     // Robot 0: Sol
            basePos + new Vector3(1.5f, 0f, 0f),      // Robot 1: Sağ
            basePos + new Vector3(-3f, 0f, 0f),       // Robot 2: Sol-2
            basePos + new Vector3(3f, 0f, 0f),        // Robot 3: Sağ-2
            basePos + new Vector3(-1.5f, 1.5f, 0f),   // Robot 4: Sol-Üst
            basePos + new Vector3(1.5f, 1.5f, 0f)     // Robot 5: Sağ-Üst
        };
        
        if (robotIndex < manualPositions.Length)
        {
            return manualPositions[robotIndex];
        }
        
        // Son çare: eski sistem
        float spacing = 1.5f;
        return basePos + new Vector3((robotIndex % 2 == 0 ? -1 : 1) * spacing * (robotIndex / 2 + 1), 0f, 0f);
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
            {
                // If no ground tile, position is not walkable
                return false;
            }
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
    /// Get total collected robots count (for slot unlock logic)
    /// </summary>
    public int GetTotalCollectedRobotCount()
    {
        return totalCollectedRobots;
    }
    
    /// <summary>
    /// Get deployed robots count (robots currently on the field)
    /// </summary>
    public int GetDeployedRobotCount()
    {
        return deployedRobots.Count;
    }
    
    /// <summary>
    /// Robot ölümü (gelecekte kullanılacak)
    /// </summary>
    public void OnRobotDeath(Robot robot)
    {
        // Deployed listeden çıkar
        if (deployedRobots.Contains(robot))
        {
            deployedRobots.Remove(robot);
        }
        
        // Collected listeden çıkar
        if (collectedRobots.Contains(robot))
        {
            collectedRobots.Remove(robot);
        }
        
        // Toplam sayıyı azalt (slot'lar tekrar kilitlenecek)
        totalCollectedRobots = Mathf.Max(0, totalCollectedRobots - 1);
        
        
        // Chip slot'larını güncelle
        OnRobotCountChanged?.Invoke(GetTotalRobotCount());
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(GetTotalRobotCount());
        
        // Robot objesini yok et
        if (robot != null && robot.gameObject != null)
        {
            Destroy(robot.gameObject);
        }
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
        
        // Start recall for each deployed robot
        foreach (Robot robot in deployedRobots.ToList()) // ToList to avoid modification during iteration
        {
            if (robot != null)
            {
                robot.StartRecall(playerController.transform);
            }
        }
        
    }
    
    /// <summary>
    /// Spawn all collected robots at spawn point (Z key command)
    /// After spawning, robots can be controlled with left click
    /// </summary>
    public void RespawnRobots()
    {
        // Z tuşu kontrolü - sadece R tuşu ile toplandıktan sonra spawn edilebilir
        if (!canSpawnRobots)
        {
            Debug.Log("❌ Cannot spawn robots! Press R to collect robots first, then use Z to spawn.");
            return;
        }
        
        // If no collected robots, try to respawn deployed robots at spawn point
        if (collectedRobots.Count == 0 && deployedRobots.Count > 0)
        {
            RespawnDeployedRobotsAtSpawnPoint();
            return;
        }
        
        if (collectedRobots.Count == 0)
        {
            Debug.Log("❌ No robots to spawn! Collect robots first with R key.");
            return;
        }
        
        // Get spawn point position
        Vector3 spawnPos = robotSpawnPoint != null ? robotSpawnPoint.position : transform.position;
        
        // Store collected robots count before moving them
        int robotsToSpawn = collectedRobots.Count;
        
        // Move all collected robots to deployed list
        deployedRobots.AddRange(collectedRobots);
        collectedRobots.Clear();
        
        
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
                    
                }
                
            }
            else
            {
            }
        }
        
        
        // Notify UI system about deployment
        OnRobotCountChanged?.Invoke(GetTotalRobotCount());
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(GetTotalRobotCount());
            
        // Spawn edildikten sonra click to move aktif olur
        // canSpawnRobots = false; // Bu satırı kaldırdık, click to move için true kalmalı
    }
    
    /// <summary>
    /// Move deployed robots to spawn point (when Z is pressed but no collected robots)
    /// </summary>
    private void RespawnDeployedRobotsAtSpawnPoint()
    {
        if (deployedRobots.Count == 0)
        {
            return;
        }
        
        
        // Get spawn point position
        Vector3 spawnPos = robotSpawnPoint != null ? robotSpawnPoint.position : transform.position;
        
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
                
            }
        }
        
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
            
            
            // Notify systems about robot count change
            OnRobotCountChanged?.Invoke(GetTotalRobotCount());
            if (chipSystem != null)
                chipSystem.OnRobotCountChanged(GetTotalRobotCount());
                
            // Check if all robots are recalled
            if (deployedRobots.Count == 0)
            {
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
        
        // Draw robot spawn points
        if (robotSpawnPoints != null)
        {
            for (int i = 0; i < robotSpawnPoints.Length; i++)
            {
                if (robotSpawnPoints[i] != null)
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireCube(robotSpawnPoints[i].position, Vector3.one * 0.5f);
                    Gizmos.color = Color.white;
                    
                    // Sayı yazması için Unity Editor'da görünür olacak
                    #if UNITY_EDITOR
                    UnityEditor.Handles.Label(robotSpawnPoints[i].position + Vector3.up * 0.5f, $"Robot {i}");
                    #endif
                }
            }
        }
    }
    
    /// <summary>
    /// Robot'u envanterden sil (robot öldüğünde çağrılır)
    /// </summary>
    public void RemoveRobotFromInventory(Robot robotToRemove)
    {
        if (robotToRemove == null)
        {
            Debug.LogError("❌ RobotManager: Cannot remove null robot from inventory!");
            return;
        }
        
        int robotId = robotToRemove.GetRobotId();
        Debug.Log($"💀 RobotManager: Removing Robot {robotId} from inventory (robot died)");
        
        // Deployed robots listesinden çıkar
        if (deployedRobots.Contains(robotToRemove))
        {
            deployedRobots.Remove(robotToRemove);
            Debug.Log($"💀 Robot {robotId} removed from deployed robots list");
        }
        
        // Robot SetActive(false) yapıldı, deployed listesinden çıkarıldı
        // Robot'u collectedRobots listesine ekle (R tuşu ile çekme mantığı)
        if (!collectedRobots.Contains(robotToRemove))
        {
            collectedRobots.Add(robotToRemove);
            Debug.Log($"🤖 RobotManager: Robot {robotId} added to collected robots (died)");
        }
        
        // Robot öldüğünde spawn edilebilir hale getir
        canSpawnRobots = true;
        Debug.Log($"🤖 RobotManager: canSpawnRobots set to true (robot died)");
        
        // Robot count'u güncelle
        OnRobotCountChanged?.Invoke(GetTotalRobotCount());
        if (chipSystem != null)
            chipSystem.OnRobotCountChanged(GetTotalRobotCount());
        
        Debug.Log($"💀 Robot {robotId} successfully returned to inventory. Total robots: {GetTotalRobotCount()}");
    }
    
    #endregion
}