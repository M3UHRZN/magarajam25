using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Main UI controller for the puzzle platformer game.
/// Displays robot count, chip slots, and other game information.
/// 
/// Features:
/// - Robot count display
/// - Chip slot visualization
/// - Focus mode indicator
/// - Player state information
/// </summary>
public class GameUI : MonoBehaviour
{
    [Header("Robot Display")]
    [SerializeField] private TextMeshProUGUI robotCountText;
    [SerializeField] private Image[] robotIcons = new Image[6];
    [SerializeField] private Color collectedRobotColor = Color.green;
    [SerializeField] private Color deployedRobotColor = Color.blue;
    [SerializeField] private Color missingRobotColor = Color.gray;
    
    [Header("Chip Slots")]
    [SerializeField] private ChipSlotData[] chipSlotUIs = new ChipSlotData[3];
    [SerializeField] private Color unlockedSlotColor = Color.white;
    [SerializeField] private Color lockedSlotColor = Color.gray;
    
    [Header("Focus Mode")]
    [SerializeField] private GameObject focusModeIndicator;
    [SerializeField] private TextMeshProUGUI focusModeText;
    
    [Header("Player Info")]
    [SerializeField] private TextMeshProUGUI playerStateText;
    [SerializeField] private Image playerStateIcon;
    [SerializeField] private Sprite[] stateSprites = new Sprite[7]; // For each PlayerState
    
    [Header("Instructions")]
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private TextMeshProUGUI instructionText;
    
    // Component references
    private RobotManager robotManager;
    private ChipSystem chipSystem;
    private PlayerController playerController;
    
    // State
    private int currentRobotCount = 0;
    private bool focusModeActive = false;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Find game systems
        robotManager = FindFirstObjectByType<RobotManager>();
        chipSystem = FindFirstObjectByType<ChipSystem>();
        playerController = FindFirstObjectByType<PlayerController>();
        
        // Initialize UI elements
        SetupUI();
    }
    
    private void Start()
    {
        // Subscribe to events
        SubscribeToEvents();
        
        // Initial UI update
        UpdateAllUI();
        
        // Show initial instructions
        ShowInstructions("Collect robots to unlock chip abilities!\nUse TAB for robot focus mode.");
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        UnsubscribeFromEvents();
    }
    
    #endregion
    
    #region Event Subscription
    
    private void SubscribeToEvents()
    {
        if (robotManager != null)
        {
            robotManager.OnRobotCountChanged += UpdateRobotDisplay;
            robotManager.OnFocusModeChanged += UpdateFocusModeDisplay;
        }
        
        if (chipSystem != null)
        {
            chipSystem.OnChipSlotsChanged += UpdateChipSlots;
            chipSystem.OnChipEquipped += OnChipEquipped;
            chipSystem.OnChipUnequipped += OnChipUnequipped;
        }
        
        if (playerController != null)
        {
            playerController.OnStateChanged += UpdatePlayerStateDisplay;
        }
    }
    
    private void UnsubscribeFromEvents()
    {
        if (robotManager != null)
        {
            robotManager.OnRobotCountChanged -= UpdateRobotDisplay;
            robotManager.OnFocusModeChanged -= UpdateFocusModeDisplay;
        }
        
        if (chipSystem != null)
        {
            chipSystem.OnChipSlotsChanged -= UpdateChipSlots;
            chipSystem.OnChipEquipped -= OnChipEquipped;
            chipSystem.OnChipUnequipped -= OnChipUnequipped;
        }
        
        if (playerController != null)
        {
            playerController.OnStateChanged -= UpdatePlayerStateDisplay;
        }
    }
    
    #endregion
    
    #region UI Setup
    
    private void SetupUI()
    {
        // Setup robot icons
        for (int i = 0; i < robotIcons.Length; i++)
        {
            if (robotIcons[i] != null)
            {
                robotIcons[i].color = missingRobotColor;
            }
        }
        
        // Setup chip slots
        for (int i = 0; i < chipSlotUIs.Length; i++)
        {
            if (chipSlotUIs[i] != null)
            {
                chipSlotUIs[i].SetLocked(true);
            }
        }
        
        // Setup focus mode indicator
        if (focusModeIndicator != null)
            focusModeIndicator.SetActive(false);
        
        // Setup instruction panel
        if (instructionPanel != null)
            instructionPanel.SetActive(false);
    }
    
    #endregion
    
    #region Robot Display
    
    private void UpdateRobotDisplay(int robotCount)
    {
        currentRobotCount = robotCount;
        
        // Update robot count text
        if (robotCountText != null)
        {
            int totalCount = robotManager != null ? robotManager.GetTotalRobotCount() : robotCount;
            robotCountText.text = $"Robots: {totalCount}/6";
        }
        
        // Update robot icons
        int totalRobotCount = robotManager != null ? robotManager.GetTotalRobotCount() : robotCount;
        int deployedCount = robotManager != null ? robotManager.GetDeployedRobotCount() : 0;
        
        for (int i = 0; i < robotIcons.Length; i++)
        {
            if (robotIcons[i] == null) continue;
            
            if (i < totalRobotCount)
            {
                // Check if this specific robot is deployed
                bool isDeployed = i < deployedCount;
                robotIcons[i].color = isDeployed ? deployedRobotColor : collectedRobotColor;
            }
            else
            {
                robotIcons[i].color = missingRobotColor;
            }
        }
        
        // Update chip slot availability display
        UpdateChipSlotAvailability();
    }
    
    #endregion
    
    #region Chip System Display
    
    private void UpdateChipSlots(int unlockedSlots)
    {
        for (int i = 0; i < chipSlotUIs.Length; i++)
        {
            if (chipSlotUIs[i] != null)
            {
                bool isUnlocked = i < unlockedSlots;
                chipSlotUIs[i].SetLocked(!isUnlocked);
                
                // Update equipped chip display
                if (chipSystem != null)
                {
                    ChipData equippedChip = chipSystem.GetEquippedChip(i);
                    chipSlotUIs[i].SetEquippedChip(equippedChip);
                }
            }
        }
    }
    
    private void UpdateChipSlotAvailability()
    {
        if (chipSystem == null) return;
        
        for (int i = 0; i < chipSlotUIs.Length; i++)
        {
            if (chipSlotUIs[i] != null)
            {
                bool isUnlocked = chipSystem.IsSlotUnlocked(i);
                chipSlotUIs[i].SetLocked(!isUnlocked);
            }
        }
    }
    
    private void OnChipEquipped(ChipData chip, int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < chipSlotUIs.Length && chipSlotUIs[slotIndex] != null)
        {
            chipSlotUIs[slotIndex].SetEquippedChip(chip);
        }
        
        ShowInstructions($"Equipped {chip.chipName}!");
    }
    
    private void OnChipUnequipped(ChipData chip, int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < chipSlotUIs.Length && chipSlotUIs[slotIndex] != null)
        {
            chipSlotUIs[slotIndex].SetEquippedChip(null);
        }
        
        ShowInstructions($"Unequipped {chip.chipName}");
    }
    
    #endregion
    
    #region Focus Mode Display
    
    private void UpdateFocusModeDisplay(bool isActive)
    {
        focusModeActive = isActive;
        
        if (focusModeIndicator != null)
            focusModeIndicator.SetActive(isActive);
        
        if (focusModeText != null)
        {
            focusModeText.text = isActive ? "FOCUS MODE" : "";
            focusModeText.color = isActive ? Color.cyan : Color.white;
        }
    }
    
    #endregion
    
    #region Player State Display
    
    private void UpdatePlayerStateDisplay(PlayerController.PlayerState state)
    {
        if (playerStateText != null)
        {
            playerStateText.text = $"State: {state}";
        }
        
        if (playerStateIcon != null && stateSprites.Length > (int)state)
        {
            playerStateIcon.sprite = stateSprites[(int)state];
        }
    }
    
    #endregion
    
    #region Instructions
    
    public void ShowInstructions(string text, float duration = 3f)
    {
        if (instructionPanel == null || instructionText == null) return;
        
        instructionText.text = text;
        instructionPanel.SetActive(true);
        
        // Hide after duration
        if (duration > 0f)
        {
            CancelInvoke(nameof(HideInstructions));
            Invoke(nameof(HideInstructions), duration);
        }
    }
    
    public void HideInstructions()
    {
        if (instructionPanel != null)
            instructionPanel.SetActive(false);
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Update all UI elements
    /// </summary>
    public void UpdateAllUI()
    {
        if (robotManager != null)
        {
            UpdateRobotDisplay(robotManager.GetTotalRobotCount());
            UpdateFocusModeDisplay(false); // Will be updated by events
        }
        
        if (chipSystem != null)
        {
            UpdateChipSlots(0); // Will be updated by events
        }
        
        if (playerController != null)
        {
            UpdatePlayerStateDisplay(playerController.GetCurrentState());
        }
    }
    
    /// <summary>
    /// Show control hints
    /// </summary>
    public void ShowControlHints()
    {
        string controls = "Controls:\n" +
                         "WASD/Arrows - Move\n" +
                         "Space - Jump\n" +
                         "Tab - Robot Focus\n" +
                         "Q - Send Robots Forward\n" +
                         "R - Call Robots Back\n" +
                         "Right Click - Gun Push\n" +
                         "F - Gun Pull";
        
        ShowInstructions(controls, 8f);
    }
    
    #endregion
}

// Chip slot UI component
[System.Serializable]
public class ChipSlotData
{
    [SerializeField] private Image slotBackground;
    [SerializeField] private Image chipIcon;
    [SerializeField] private TextMeshProUGUI chipNameText;
    [SerializeField] private Image lockIcon;
    
    public void SetLocked(bool locked)
    {
        if (lockIcon != null)
            lockIcon.gameObject.SetActive(locked);
        
        if (slotBackground != null)
        {
            Color bgColor = slotBackground.color;
            bgColor.a = locked ? 0.5f : 1f;
            slotBackground.color = bgColor;
        }
    }
    
    public void SetEquippedChip(ChipData chip)
    {
        bool hasChip = chip != null;
        
        if (chipIcon != null)
        {
            chipIcon.gameObject.SetActive(hasChip);
            if (hasChip)
            {
                chipIcon.sprite = chip.icon;
                chipIcon.color = chip.chipColor;
            }
        }
        
        if (chipNameText != null)
        {
            chipNameText.gameObject.SetActive(hasChip);
            if (hasChip)
            {
                chipNameText.text = chip.chipName;
            }
        }
    }
}