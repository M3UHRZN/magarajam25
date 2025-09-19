using UnityEngine;

/// <summary>
/// Chip türleri enum'u
/// </summary>
public enum ChipType
{
    DoubleJump,
    SpeedBoost,
    HealthBoost,
    RobotCount,
    PlatformActivation,
    // Daha fazla chip türü eklenebilir
}

/// <summary>
/// Chip data ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "New Chip", menuName = "Puzzle Platformer/Chip Data")]
public class ChipData : ScriptableObject
{
    [Header("Basic Info")]
    public string chipName;
    public string description;
    public Sprite icon;
    
    [Header("Chip Icons")]
    public Sprite doubleJumpIcon;
    public Sprite speedBoostIcon;
    public Sprite healthBoostIcon;
    public Sprite robotCountIcon;
    public Sprite platformActivationIcon;
    
    [Header("Functionality")]
    public ChipType chipType;
    public int requiredRobots = 1;
    public bool isUnlocked = false;
    
    [Header("Visual")]
    public Color chipColor = Color.white;
    
    // Double Jump Properties
    [Header("Double Jump Properties")]
    public float doubleJumpForce = 15f;
    public bool allowDoubleJump = true;
    
    // Speed Boost Properties
    [Header("Speed Boost Properties")]
    public float speedMultiplier = 1.5f;
    public float duration = 10f;
    
    // Health Boost Properties
    [Header("Health Boost Properties")]
    public int healthIncrease = 50;
    public float healthRegenRate = 5f;
    
    // Robot Count Properties
    [Header("Robot Count Properties")]
    public int additionalRobotCount = 1;
    public int maxRobotCount = 6;
    
    // Platform Activation Properties
    [Header("Platform Activation Properties")]
    public float platformActivationRange = 5f;
    public bool canActivateFromDistance = true;
    
    /// <summary>
    /// Chip'in özelliklerini string olarak döndürür
    /// </summary>
    public string GetPropertiesDescription()
    {
        switch (chipType)
        {
            case ChipType.DoubleJump:
                return $"Double Jump Force: {doubleJumpForce}\nAllow Double Jump: {allowDoubleJump}";
            
            case ChipType.SpeedBoost:
                return $"Speed Multiplier: {speedMultiplier}x\nDuration: {duration}s";
            
            case ChipType.HealthBoost:
                return $"Health Increase: +{healthIncrease}\nRegen Rate: {healthRegenRate}/s";
            
            case ChipType.RobotCount:
                return $"Additional Robots: +{additionalRobotCount}\nMax Robots: {maxRobotCount}";
            
            case ChipType.PlatformActivation:
                return $"Activation Range: {platformActivationRange}m\nRemote Activation: {canActivateFromDistance}";
            
            default:
                return "No properties available";
        }
    }
    
    /// <summary>
    /// Chip'i kilidini açar
    /// </summary>
    public void UnlockChip()
    {
        isUnlocked = true;
        Debug.Log($"🔓 Chip '{chipName}' unlocked!");
    }
    
    /// <summary>
    /// Chip'in kilitli olup olmadığını kontrol eder
    /// </summary>
    public bool CanUnlock(int currentRobotCount)
    {
        return !isUnlocked && currentRobotCount >= requiredRobots;
    }
    
    /// <summary>
    /// Chip türüne göre icon al
    /// </summary>
    public Sprite GetChipIcon()
    {
        switch (chipType)
        {
            case ChipType.DoubleJump:
                return doubleJumpIcon != null ? doubleJumpIcon : icon;
            case ChipType.SpeedBoost:
                return speedBoostIcon != null ? speedBoostIcon : icon;
            case ChipType.HealthBoost:
                return healthBoostIcon != null ? healthBoostIcon : icon;
            case ChipType.RobotCount:
                return robotCountIcon != null ? robotCountIcon : icon;
            case ChipType.PlatformActivation:
                return platformActivationIcon != null ? platformActivationIcon : icon;
            default:
                return icon;
        }
    }
}
