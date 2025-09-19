using UnityEngine;
using UnityEditor;

/// <summary>
/// ChipData için custom editor - conditional fields gösterir
/// </summary>
[CustomEditor(typeof(ChipData))]
[CanEditMultipleObjects]
public class ChipDataEditor : Editor
{
    private SerializedProperty chipTypeProp;
    private SerializedProperty doubleJumpForceProp;
    private SerializedProperty allowDoubleJumpProp;
    private SerializedProperty speedMultiplierProp;
    private SerializedProperty durationProp;
    private SerializedProperty healthIncreaseProp;
    private SerializedProperty healthRegenRateProp;
    private SerializedProperty additionalRobotCountProp;
    private SerializedProperty maxRobotCountProp;
    private SerializedProperty platformActivationRangeProp;
    private SerializedProperty canActivateFromDistanceProp;
    
    private void OnEnable()
    {
        chipTypeProp = serializedObject.FindProperty("chipType");
        doubleJumpForceProp = serializedObject.FindProperty("doubleJumpForce");
        allowDoubleJumpProp = serializedObject.FindProperty("allowDoubleJump");
        speedMultiplierProp = serializedObject.FindProperty("speedMultiplier");
        durationProp = serializedObject.FindProperty("duration");
        healthIncreaseProp = serializedObject.FindProperty("healthIncrease");
        healthRegenRateProp = serializedObject.FindProperty("healthRegenRate");
        additionalRobotCountProp = serializedObject.FindProperty("additionalRobotCount");
        maxRobotCountProp = serializedObject.FindProperty("maxRobotCount");
        platformActivationRangeProp = serializedObject.FindProperty("platformActivationRange");
        canActivateFromDistanceProp = serializedObject.FindProperty("canActivateFromDistance");
    }
    
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        
        // Script field'ını gizle
        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.ObjectField("Script", MonoScript.FromScriptableObject((ChipData)target), typeof(MonoScript), false);
        EditorGUI.EndDisabledGroup();
        
        // Sadece temel property'leri çiz (diğerlerini gizle)
        EditorGUILayout.PropertyField(serializedObject.FindProperty("chipName"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("icon"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("chipType"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("requiredRobots"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("isUnlocked"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("chipColor"));
        
        // Diğer tüm property'leri gizle
        EditorGUILayout.Space();
        
        // Chip type'a göre conditional fields
        ChipType chipType = (ChipType)chipTypeProp.enumValueIndex;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Chip Properties", EditorStyles.boldLabel);
        
        switch (chipType)
        {
            case ChipType.DoubleJump:
                EditorGUILayout.PropertyField(doubleJumpForceProp, new GUIContent("Double Jump Force"));
                EditorGUILayout.PropertyField(allowDoubleJumpProp, new GUIContent("Allow Double Jump"));
                break;
                
            case ChipType.SpeedBoost:
                EditorGUILayout.PropertyField(speedMultiplierProp, new GUIContent("Speed Multiplier"));
                EditorGUILayout.PropertyField(durationProp, new GUIContent("Duration"));
                break;
                
            case ChipType.HealthBoost:
                EditorGUILayout.PropertyField(healthIncreaseProp, new GUIContent("Health Increase"));
                EditorGUILayout.PropertyField(healthRegenRateProp, new GUIContent("Health Regen Rate"));
                break;
                
            case ChipType.RobotCount:
                EditorGUILayout.PropertyField(additionalRobotCountProp, new GUIContent("Additional Robot Count"));
                EditorGUILayout.PropertyField(maxRobotCountProp, new GUIContent("Max Robot Count"));
                break;
                
            case ChipType.PlatformActivation:
                EditorGUILayout.PropertyField(platformActivationRangeProp, new GUIContent("Platform Activation Range"));
                EditorGUILayout.PropertyField(canActivateFromDistanceProp, new GUIContent("Can Activate From Distance"));
                break;
        }
        
        serializedObject.ApplyModifiedProperties();
    }
}
