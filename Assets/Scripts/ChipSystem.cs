using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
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
    
    public void ApplyChipEffects(ChipData chip, bool apply)
    {
        Debug.Log($"🔧 ApplyChipEffects called for chip: {chip.chipName}, Type: {chip.chipType}, Apply: {apply}");
        
        switch (chip.chipType)
        {
            case ChipType.DoubleJump:
                Debug.Log($"🔧 Applying DoubleJump effect");
                ApplyDoubleJumpEffect(chip, apply);
                break;
            case ChipType.GunEnhancement:
                Debug.Log($"🔧 Applying GunEnhancement effect");
                ApplyGunEnhancementEffect(chip, apply);
                break;
            case ChipType.RobotJumpBoost:
                Debug.Log($"🔧 Applying RobotJumpBoost effect");
                ApplyRobotJumpBoostEffect(chip, apply);
                break;
            case ChipType.RobotSpeedBoost:
                Debug.Log($"🔧 Applying RobotSpeedBoost effect");
                ApplyRobotSpeedBoostEffect(chip, apply);
                break;
            case ChipType.AccessiblePlatform:
                Debug.Log($"🔧 Applying AccessiblePlatform effect");
                ApplyAccessiblePlatformEffect(chip, apply);
                break;
            default:
                Debug.LogWarning($"⚠️ Unknown chip type: {chip.chipType}");
                break;
        }
    }
    
    private void ApplyDoubleJumpEffect(ChipData chip, bool apply)
    {
        if (playerController == null) return;
        
        if (apply)
        {
            playerController.SetDoubleJumpAvailable(chip.allowDoubleJump);
            Debug.Log($"🔧 Double Jump chip applied! Force: {chip.doubleJumpForce}");
        }
        else
        {
            playerController.SetDoubleJumpAvailable(false);
            Debug.Log($"🔧 Double Jump chip removed!");
        }
    }
    
    private void ApplyGunEnhancementEffect(ChipData chip, bool apply)
    {
        GunController gunController = FindFirstObjectByType<GunController>();
        if (gunController == null) return;
        
        if (apply)
        {
            // Gun force ve range'i artır
            float originalPushForce = gunController.pushForce;
            float originalPullForce = gunController.pullForce;
            float originalRange = gunController.gunRange;
            float originalEffectRadius = gunController.effectRadius;
            
            // Multiplier'ları uygula
            gunController.SetPushForce(originalPushForce * chip.forceMultiplier);
            gunController.SetPullForce(originalPullForce * chip.forceMultiplier);
            gunController.SetGunRange(originalRange * chip.rangeMultiplier);
            gunController.SetEffectRadius(originalEffectRadius * chip.rangeMultiplier);
            
            Debug.Log($"🔧 Gun Enhancement chip applied! Force: {chip.forceMultiplier}x, Range: {chip.rangeMultiplier}x");
        }
        else
        {
            // Orijinal değerlere geri döndür
            gunController.SetPushForce(gunController.pushForce / chip.forceMultiplier);
            gunController.SetPullForce(gunController.pullForce / chip.forceMultiplier);
            gunController.SetGunRange(gunController.gunRange / chip.rangeMultiplier);
            gunController.SetEffectRadius(gunController.effectRadius / chip.rangeMultiplier);
            
            Debug.Log($"🔧 Gun Enhancement chip removed!");
        }
    }
    
    private void ApplyRobotJumpBoostEffect(ChipData chip, bool apply)
    {
        // Tüm robotları bul ve kendi collider'larını kontrol et
        var robots = FindObjectsByType<Robot>(FindObjectsSortMode.None);
        
        foreach (var robot in robots)
        {
            robot.SetJumpBoostEnabled(apply);
            if (apply)
            {
                robot.SetJumpBoostSettings(chip.jumpForceMultiplier, chip.jumpColliderRadius);
            }
        }
        
        Debug.Log($"🔧 Robot Jump Boost chip {(apply ? "applied" : "removed")} on {robots.Length} robots! Multiplier: {chip.jumpForceMultiplier}x");
    }
    
    private void ApplyRobotSpeedBoostEffect(ChipData chip, bool apply)
    {
        // Tüm robotları bul ve kendi collider'larını kontrol et
        var robots = FindObjectsByType<Robot>(FindObjectsSortMode.None);
        
        foreach (var robot in robots)
        {
            robot.SetSpeedBoostEnabled(apply);
            if (apply)
            {
                robot.SetSpeedBoostSettings(chip.speedMultiplier, chip.speedColliderRadius);
            }
        }
        
        Debug.Log($"🔧 Robot Speed Boost chip {(apply ? "applied" : "removed")} on {robots.Length} robots! Multiplier: {chip.speedMultiplier}x");
    }
    
    private void ApplyAccessiblePlatformEffect(ChipData chip, bool apply)
    {
        Debug.Log($"🔧 ApplyAccessiblePlatformEffect called: apply={apply}");
        
        // Tüm AccessiblePlatform objelerini bul ve aktif/pasif yap
        var platforms = FindObjectsByType<AccessiblePlatform>(FindObjectsSortMode.None);
        
        Debug.Log($"🔧 Found {platforms.Length} AccessiblePlatform objects in scene");
        
        foreach (var platform in platforms)
        {
            Debug.Log($"🔧 Processing platform: {platform.name}");
            platform.SetEnabled(apply);
            if (apply)
            {
                platform.SetSettings(chip.platformOpenTime, chip.platformCloseDelay, chip.requiredRobotCount);
                Debug.Log($"🔧 Settings applied to {platform.name}");
            }
        }
        
        Debug.Log($"🔧 Accessible Platform chip {(apply ? "applied" : "removed")} on {platforms.Length} platforms! Open Time: {chip.platformOpenTime}s, Required Robots: {chip.requiredRobotCount}");
    }
    
    #endregion
    
    #region Ability Queries
    
    /// <summary>
    /// Check if player has double jump ability
    /// </summary>
    public bool HasDoubleJumpAbility()
    {
        return HasChipType(ChipType.DoubleJump);
    }
    
    /// <summary>
    /// Check if player has a specific chip type
    /// </summary>
    public bool HasChipType(ChipType chipType)
    {
        return chipSlots.Any(slot => 
            slot.equippedChip != null && 
            slot.equippedChip.chipType == chipType);
    }
    
    /// <summary>
    /// Get all equipped chip types
    /// </summary>
    public List<ChipType> GetEquippedChipTypes()
    {
        return chipSlots
            .Where(slot => slot.equippedChip != null)
            .Select(slot => slot.equippedChip.chipType)
            .ToList();
    }
    
    #endregion
    
    #region Default Chips
    
    private void CreateDefaultChips()
    {
        // Double Jump Chip
        availableChips.Add(CreateChip("Double Jump", ChipType.DoubleJump, 2, 
            "Allows the player to jump twice in the air."));
        
        // Gun Enhancement Chip
        availableChips.Add(CreateChip("Gun Enhancement", ChipType.GunEnhancement, 3, 
            "Doubles gun push/pull force and range."));
        
        // Robot Jump Boost Chip
        availableChips.Add(CreateChip("Robot Jump Boost", ChipType.RobotJumpBoost, 4, 
            "Doubles jump force when near robots."));
        
        // Robot Speed Boost Chip
        availableChips.Add(CreateChip("Robot Speed Boost", ChipType.RobotSpeedBoost, 4, 
            "Doubles movement speed when near robots."));
        
        // Accessible Platform Chip
        availableChips.Add(CreateChip("Robot Accesible", ChipType.AccessiblePlatform, 2, 
            "Opens platforms when robots are nearby. Requires 2 robots to activate."));
    }
    
    private ChipData CreateChip(string name, ChipType type, int requiredRobots, string description)
    {
        ChipData chip = ScriptableObject.CreateInstance<ChipData>();
        chip.chipName = name;
        chip.chipType = type;
        chip.requiredRobots = requiredRobots;
        chip.description = description;
        
        // Set default icon based on chip type
        switch (type)
        {
            case ChipType.DoubleJump:
                chip.icon = chip.doubleJumpIcon; // Use the specific icon field
                break;
            case ChipType.GunEnhancement:
                chip.icon = chip.gunEnhancementIcon;
                break;
            case ChipType.RobotJumpBoost:
                chip.icon = chip.robotJumpBoostIcon;
                break;
            case ChipType.RobotSpeedBoost:
                chip.icon = chip.robotSpeedBoostIcon;
                break;
            case ChipType.AccessiblePlatform:
                chip.icon = chip.accessiblePlatformIcon;
                break;
        }
        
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
    /// Chip topla
    /// </summary>
    public bool CollectChip(ChipData chipData)
    {
        if (chipData == null)
        {
            Debug.LogWarning("Cannot collect null chip!");
            return false;
        }
        
        // Chip zaten var mı kontrol et
        if (availableChips.Contains(chipData))
        {
            Debug.LogWarning($"Chip already collected: {chipData.chipName}");
            return false;
        }
        
        // Robot sayısı yeterli mi kontrol et
        if (currentRobotCount < chipData.requiredRobots)
        {
            Debug.LogWarning($"Not enough robots to collect chip: {chipData.chipName} (Required: {chipData.requiredRobots}, Current: {currentRobotCount})");
            return false;
        }
        
        // Chip'i ekle
        availableChips.Add(chipData);
        chipData.UnlockChip();
        
        Debug.Log($"🔧 Chip collected: {chipData.chipName}");
        return true;
    }
    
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

