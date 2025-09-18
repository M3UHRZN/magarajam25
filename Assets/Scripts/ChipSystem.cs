using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Manages the chip-based ability system tied to robot count.
/// Handles chip slots, ability validation, and effect execution.
/// 
/// Features:
/// - 3 chip slots unlocked based on robot count (2/4/6 robots)
/// - Character chips (affect player) vs Robot chips (affect robots)
/// - Automatic validation of chip requirements
/// - Expandable ability system
/// </summary>
public class ChipSystem : MonoBehaviour
{
    [Header("Chip Slot Configuration")]
    [SerializeField] private int robotsForFirstSlot = 2;
    [SerializeField] private int robotsForSecondSlot = 4;
    [SerializeField] private int robotsForThirdSlot = 6;
    
    [Header("Available Chips")]
    [SerializeField] private List<ChipData> availableChips = new List<ChipData>();
    
    [Header("Current Setup")]
    [SerializeField] private ChipSlot[] chipSlots = new ChipSlot[3];
    [SerializeField] private int currentRobotCount = 0;
    
    // Components
    private PlayerController playerController;
    private RobotManager robotManager;
    
    // Events
    public System.Action<int> OnChipSlotsChanged;
    public System.Action<ChipData, int> OnChipEquipped;
    public System.Action<ChipData, int> OnChipUnequipped;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        // Initialize chip slots
        for (int i = 0; i < chipSlots.Length; i++)
        {
            chipSlots[i] = new ChipSlot();
        }
        
        // Find components
        playerController = FindFirstObjectByType<PlayerController>();
        robotManager = FindFirstObjectByType<RobotManager>();
        
        // Setup default chips if none assigned
        if (availableChips.Count == 0)
        {
            CreateDefaultChips();
        }
    }
    
    private void Start()
    {
        UpdateChipSlots();
    }
    
    #endregion
    
    #region Robot Count Management
    
    /// <summary>
    /// Called when robot count changes (by RobotManager)
    /// </summary>
    public void OnRobotCountChanged(int newCount)
    {
        currentRobotCount = newCount;
        UpdateChipSlots();
        ValidateEquippedChips();
        
        Debug.Log($"Robot count updated: {newCount}. Available slots: {GetUnlockedSlotCount()}");
    }
    
    private void UpdateChipSlots()
    {
        int unlockedSlots = GetUnlockedSlotCount();
        
        // Update slot availability
        for (int i = 0; i < chipSlots.Length; i++)
        {
            bool wasUnlocked = chipSlots[i].isUnlocked;
            chipSlots[i].isUnlocked = i < unlockedSlots;
            
            // If slot became locked, unequip chip
            if (wasUnlocked && !chipSlots[i].isUnlocked && chipSlots[i].equippedChip != null)
            {
                UnequipChip(i);
            }
        }
        
        OnChipSlotsChanged?.Invoke(unlockedSlots);
    }
    
    private int GetUnlockedSlotCount()
    {
        if (currentRobotCount >= robotsForThirdSlot) return 3;
        if (currentRobotCount >= robotsForSecondSlot) return 2;
        if (currentRobotCount >= robotsForFirstSlot) return 1;
        return 0;
    }
    
    #endregion
    
    #region Chip Management
    
    /// <summary>
    /// Try to equip a chip to a specific slot
    /// </summary>
    public bool EquipChip(ChipData chip, int slotIndex)
    {
        if (!CanEquipChip(chip, slotIndex))
        {
            Debug.Log($"Cannot equip {chip.chipName} to slot {slotIndex}");
            return false;
        }
        
        // Unequip current chip if any
        if (chipSlots[slotIndex].equippedChip != null)
        {
            UnequipChip(slotIndex);
        }
        
        // Equip new chip
        chipSlots[slotIndex].equippedChip = chip;
        
        // Apply chip effects
        ApplyChipEffects(chip, true);
        
        OnChipEquipped?.Invoke(chip, slotIndex);
        
        Debug.Log($"Equipped {chip.chipName} to slot {slotIndex}");
        return true;
    }
    
    /// <summary>
    /// Unequip chip from specific slot
    /// </summary>
    public bool UnequipChip(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= chipSlots.Length)
            return false;
            
        ChipData chip = chipSlots[slotIndex].equippedChip;
        if (chip == null)
            return false;
        
        // Remove chip effects
        ApplyChipEffects(chip, false);
        
        // Clear slot
        chipSlots[slotIndex].equippedChip = null;
        
        OnChipUnequipped?.Invoke(chip, slotIndex);
        
        Debug.Log($"Unequipped {chip.chipName} from slot {slotIndex}");
        return true;
    }
    
    /// <summary>
    /// Check if a chip can be equipped to a slot
    /// </summary>
    public bool CanEquipChip(ChipData chip, int slotIndex)
    {
        // Check slot validity
        if (slotIndex < 0 || slotIndex >= chipSlots.Length)
            return false;
        
        // Check if slot is unlocked
        if (!chipSlots[slotIndex].isUnlocked)
            return false;
        
        // Check robot count requirement
        if (currentRobotCount < chip.requiredRobots)
        {
            Debug.Log($"{chip.chipName} requires {chip.requiredRobots} robots, but only have {currentRobotCount}");
            return false;
        }
        
        // Check if already equipped elsewhere
        for (int i = 0; i < chipSlots.Length; i++)
        {
            if (chipSlots[i].equippedChip == chip)
            {
                Debug.Log($"{chip.chipName} is already equipped in slot {i}");
                return false;
            }
        }
        
        return true;
    }
    
    /// <summary>
    /// Validate all equipped chips against current robot count
    /// </summary>
    private void ValidateEquippedChips()
    {
        for (int i = 0; i < chipSlots.Length; i++)
        {
            ChipData chip = chipSlots[i].equippedChip;
            if (chip != null && currentRobotCount < chip.requiredRobots)
            {
                Debug.Log($"Unequipping {chip.chipName} - insufficient robots");
                UnequipChip(i);
            }
        }
    }
    
    #endregion
    
    #region Chip Effects
    
    private void ApplyChipEffects(ChipData chip, bool apply)
    {
        switch (chip.chipType)
        {
            case ChipType.Character:
                ApplyCharacterChipEffects(chip, apply);
                break;
            case ChipType.Robot:
                ApplyRobotChipEffects(chip, apply);
                break;
        }
    }
    
    private void ApplyCharacterChipEffects(ChipData chip, bool apply)
    {
        if (playerController == null) return;
        
        switch (chip.abilityName)
        {
            case "DoubleJump":
                playerController.SetDoubleJumpAvailable(apply);
                break;
            case "SpeedBoost":
                // Would modify player speed - implement as needed
                break;
            case "HighJump":
                // Would modify jump force - implement as needed
                break;
            default:
                Debug.Log($"Unknown character ability: {chip.abilityName}");
                break;
        }
    }
    
    private void ApplyRobotChipEffects(ChipData chip, bool apply)
    {
        if (robotManager == null) return;
        
        // Robot chip effects are handled when robots execute abilities
        // This just validates they can use the ability
        
        switch (chip.abilityName)
        {
            case "Wind":
            case "Electric":
            case "Shield":
                // These are executed on-demand by robots
                break;
            default:
                Debug.Log($"Unknown robot ability: {chip.abilityName}");
                break;
        }
    }
    
    #endregion
    
    #region Ability Queries
    
    /// <summary>
    /// Check if player has double jump ability
    /// </summary>
    public bool HasDoubleJumpAbility()
    {
        return HasCharacterAbility("DoubleJump");
    }
    
    /// <summary>
    /// Check if player has a specific character ability
    /// </summary>
    public bool HasCharacterAbility(string abilityName)
    {
        return chipSlots.Any(slot => 
            slot.equippedChip != null && 
            slot.equippedChip.chipType == ChipType.Character && 
            slot.equippedChip.abilityName == abilityName);
    }
    
    /// <summary>
    /// Check if robots have a specific ability
    /// </summary>
    public bool HasRobotAbility(string abilityName)
    {
        return chipSlots.Any(slot => 
            slot.equippedChip != null && 
            slot.equippedChip.chipType == ChipType.Robot && 
            slot.equippedChip.abilityName == abilityName);
    }
    
    /// <summary>
    /// Get all equipped character abilities
    /// </summary>
    public List<string> GetEquippedCharacterAbilities()
    {
        return chipSlots
            .Where(slot => slot.equippedChip != null && slot.equippedChip.chipType == ChipType.Character)
            .Select(slot => slot.equippedChip.abilityName)
            .ToList();
    }
    
    /// <summary>
    /// Get all equipped robot abilities
    /// </summary>
    public List<string> GetEquippedRobotAbilities()
    {
        return chipSlots
            .Where(slot => slot.equippedChip != null && slot.equippedChip.chipType == ChipType.Robot)
            .Select(slot => slot.equippedChip.abilityName)
            .ToList();
    }
    
    #endregion
    
    #region Default Chips
    
    private void CreateDefaultChips()
    {
        // Character Chips
        availableChips.Add(CreateChip("Double Jump", "DoubleJump", ChipType.Character, 2, 
            "Allows the player to jump twice in the air."));
        
        availableChips.Add(CreateChip("Speed Boost", "SpeedBoost", ChipType.Character, 4, 
            "Increases player movement speed."));
        
        availableChips.Add(CreateChip("High Jump", "HighJump", ChipType.Character, 6, 
            "Increases player jump height."));
        
        // Robot Chips
        availableChips.Add(CreateChip("Wind Generator", "Wind", ChipType.Robot, 2, 
            "Robots can create wind currents to move objects."));
        
        availableChips.Add(CreateChip("Electric Circuit", "Electric", ChipType.Robot, 4, 
            "Robots can activate electrical devices."));
        
        availableChips.Add(CreateChip("Energy Shield", "Shield", ChipType.Robot, 6, 
            "Robots can create protective barriers."));
    }
    
    private ChipData CreateChip(string name, string ability, ChipType type, int requiredRobots, string description)
    {
        ChipData chip = ScriptableObject.CreateInstance<ChipData>();
        chip.chipName = name;
        chip.abilityName = ability;
        chip.chipType = type;
        chip.requiredRobots = requiredRobots;
        chip.description = description;
        return chip;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Get all available chips
    /// </summary>
    public List<ChipData> GetAvailableChips() => new List<ChipData>(availableChips);
    
    /// <summary>
    /// Get equipped chip in specific slot
    /// </summary>
    public ChipData GetEquippedChip(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= chipSlots.Length)
            return null;
        return chipSlots[slotIndex].equippedChip;
    }
    
    /// <summary>
    /// Check if slot is unlocked
    /// </summary>
    public bool IsSlotUnlocked(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= chipSlots.Length)
            return false;
        return chipSlots[slotIndex].isUnlocked;
    }
    
    /// <summary>
    /// Get current robot count
    /// </summary>
    public int GetCurrentRobotCount() => currentRobotCount;
    
    /// <summary>
    /// Get chip slots for UI display
    /// </summary>
    public ChipSlot[] GetChipSlots() => chipSlots;
    
    #endregion
}

// Chip slot data structure
[System.Serializable]
public class ChipSlot
{
    public bool isUnlocked = false;
    public ChipData equippedChip = null;
}

// Chip data ScriptableObject
[CreateAssetMenu(fileName = "New Chip", menuName = "Puzzle Platformer/Chip Data")]
public class ChipData : ScriptableObject
{
    [Header("Basic Info")]
    public string chipName;
    public string description;
    public Sprite icon;
    
    [Header("Functionality")]
    public ChipType chipType;
    public string abilityName;
    public int requiredRobots = 1;
    
    [Header("Visual")]
    public Color chipColor = Color.white;
}

// Chip types
public enum ChipType
{
    Character,  // Affects the player
    Robot       // Affects robots
}