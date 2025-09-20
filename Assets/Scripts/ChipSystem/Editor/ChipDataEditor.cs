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
    private SerializedProperty forceMultiplierProp;
    private SerializedProperty rangeMultiplierProp;
    private SerializedProperty jumpForceMultiplierProp;
    private SerializedProperty jumpColliderRadiusProp;
    private SerializedProperty speedMultiplierProp;
    private SerializedProperty speedColliderRadiusProp;
    
    private void OnEnable()
    {
        chipTypeProp = serializedObject.FindProperty("chipType");
        doubleJumpForceProp = serializedObject.FindProperty("doubleJumpForce");
        allowDoubleJumpProp = serializedObject.FindProperty("allowDoubleJump");
        forceMultiplierProp = serializedObject.FindProperty("forceMultiplier");
        rangeMultiplierProp = serializedObject.FindProperty("rangeMultiplier");
        jumpForceMultiplierProp = serializedObject.FindProperty("jumpForceMultiplier");
        jumpColliderRadiusProp = serializedObject.FindProperty("jumpColliderRadius");
        speedMultiplierProp = serializedObject.FindProperty("speedMultiplier");
        speedColliderRadiusProp = serializedObject.FindProperty("speedColliderRadius");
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
                
            case ChipType.GunEnhancement:
                EditorGUILayout.PropertyField(forceMultiplierProp, new GUIContent("Force Multiplier"));
                EditorGUILayout.PropertyField(rangeMultiplierProp, new GUIContent("Range Multiplier"));
                break;
                
            case ChipType.RobotJumpBoost:
                EditorGUILayout.PropertyField(jumpForceMultiplierProp, new GUIContent("Jump Force Multiplier"));
                EditorGUILayout.PropertyField(jumpColliderRadiusProp, new GUIContent("Jump Collider Radius"));
                break;
                
            case ChipType.RobotSpeedBoost:
                EditorGUILayout.PropertyField(speedMultiplierProp, new GUIContent("Speed Multiplier"));
                EditorGUILayout.PropertyField(speedColliderRadiusProp, new GUIContent("Speed Collider Radius"));
                break;
        }
        
        serializedObject.ApplyModifiedProperties();
    }
}
