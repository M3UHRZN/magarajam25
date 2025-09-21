using UnityEngine;

/// <summary>
/// Chip türleri enum'u
/// </summary>
public enum ChipType
{
    DoubleJump,
    GunEnhancement,
    RobotJumpBoost,
    RobotSpeedBoost,
    AccessiblePlatform,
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
    public Sprite gunEnhancementIcon;
    public Sprite robotJumpBoostIcon;
    public Sprite robotSpeedBoostIcon;
    public Sprite accessiblePlatformIcon;
    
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
    
    // Gun Enhancement Properties
    [Header("Gun Enhancement Properties")]
    public float forceMultiplier = 2f;
    public float rangeMultiplier = 2f;
    
    // Robot Jump Boost Properties
    [Header("Robot Jump Boost Properties")]
    public float jumpForceMultiplier = 2f;
    public float jumpColliderRadius = 1.5f;
    
    // Robot Speed Boost Properties
    [Header("Robot Speed Boost Properties")]
    public float speedMultiplier = 2f;
    public float speedColliderRadius = 1.5f;
    
    // Accessible Platform Properties
    [Header("Accessible Platform Properties")]
    public float platformOpenTime = 5f;
    public float platformCloseDelay = 2f;
    public int requiredRobotCount = 2;
    
    /// <summary>
    /// Chip'in özelliklerini string olarak döndürür
    /// </summary>
    public string GetPropertiesDescription()
    {
        switch (chipType)
        {
            case ChipType.DoubleJump:
                return $"Double Jump Force: {doubleJumpForce}\nAllow Double Jump: {allowDoubleJump}";
            
            case ChipType.GunEnhancement:
                return $"Force Multiplier: {forceMultiplier}x\nRange Multiplier: {rangeMultiplier}x";
            
            case ChipType.RobotJumpBoost:
                return $"Jump Force Multiplier: {jumpForceMultiplier}x\nCollider Radius: {jumpColliderRadius}";
            
            case ChipType.RobotSpeedBoost:
                return $"Speed Multiplier: {speedMultiplier}x\nCollider Radius: {speedColliderRadius}";
            
            case ChipType.AccessiblePlatform:
                return $"Open Time: {platformOpenTime}s\nClose Delay: {platformCloseDelay}s\nRequired Robots: {requiredRobotCount}";
            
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
            case ChipType.GunEnhancement:
                return gunEnhancementIcon != null ? gunEnhancementIcon : icon;
            case ChipType.RobotJumpBoost:
                return robotJumpBoostIcon != null ? robotJumpBoostIcon : icon;
            case ChipType.RobotSpeedBoost:
                return robotSpeedBoostIcon != null ? robotSpeedBoostIcon : icon;
            case ChipType.AccessiblePlatform:
                return accessiblePlatformIcon != null ? accessiblePlatformIcon : icon;
            default:
                return icon;
        }
    }
}
