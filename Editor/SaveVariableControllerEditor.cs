using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.Build;

namespace Noys.Save
{
    /// <summary>
    /// Inspector for the SaveVariableController asset. Shows every variable (read-only) and adds tools to
    /// delete a variable, change a variable's default value, and delete the current save file.
    /// </summary>
    [CustomEditor(typeof(SaveVariableController))]
    public class SaveVariableControllerEditor : UnityEditor.Editor
    {
        private bool _showRemoveVariable = false;
        private string _nameOfVariableToDelete;

        private bool _showChangeDefaultValue = false;
        private string _nameOfVariableToUpdate;
        private SaveVariable _variableToUpdate;
        private object _defaultValue;
        private string _defaultValueAsString;

        public override void OnInspectorGUI()
        {
            // Get the target ScriptableObject
            SaveVariableController saveVariableController = (SaveVariableController)target;

            // Disable the GUI so that no list modifications can be made
            GUI.enabled = false;
            SerializedProperty saveVariablesList = serializedObject.FindProperty("_saveVariables");
            EditorGUILayout.PropertyField(saveVariablesList, true);
            GUI.enabled = true;

            // Add custom GUI elements here
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Custom Actions", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _showRemoveVariable = EditorGUILayout.Foldout(_showRemoveVariable, "Delete Variable");

            if (_showRemoveVariable)
            {
                EditorGUILayout.LabelField("Write the Name of the variable to delete");
                _nameOfVariableToDelete = EditorGUILayout.TextField(_nameOfVariableToDelete);
                if (GUILayout.Button("Delete Variable"))
                {
                    if (NoysSave.Instance.GetSaveVariable(_nameOfVariableToDelete) == null)
                    {
                        Debug.LogWarning($"SaveVariable with name {_nameOfVariableToDelete} not found.");
                    }
                    else if (EditorUtility.DisplayDialog("Delete Save Variable",
                        $"Delete '{_nameOfVariableToDelete}'? This deletes its backup asset and can't be undone.",
                        "Delete", "Cancel"))
                    {
                        saveVariableController.DeleteVariable(_nameOfVariableToDelete);
                        EditorUtility.SetDirty(saveVariableController); // Mark as dirty to save changes
                    }
                }
            }
            EditorGUILayout.Space();

            _showChangeDefaultValue = EditorGUILayout.Foldout(_showChangeDefaultValue,
                "Update a Variable's Default Value");

            if (_showChangeDefaultValue)
            {
                EditorGUILayout.LabelField("Write the Name of the variable to update");
                _nameOfVariableToUpdate = EditorGUILayout.TextField(_nameOfVariableToUpdate);
                if (GUILayout.Button("Look for the Variable"))
                {
                    _variableToUpdate = NoysSave.Instance.GetSaveVariable(_nameOfVariableToUpdate);
                }

                if (_variableToUpdate != null)
                {
                    EditorGUILayout.LabelField("Define a new Default Value");
                    EditorGUI.BeginChangeCheck();
                    _defaultValue = HelpersEditor.GetInputFieldForDataType(
                        _variableToUpdate.DataType, _defaultValue);
                    if (EditorGUI.EndChangeCheck())
                    {
                        _defaultValueAsString = DataTypeHandler.ConvertObjectToString(_defaultValue, _variableToUpdate.DataType);
                    }

                    if (GUILayout.Button("Update Variable"))
                    {
                        UpdateSaveVariable(_variableToUpdate, _defaultValueAsString); 
                    }
                }
            }
            EditorGUILayout.Space();
            EditorGUILayout.Space();

            if (GUILayout.Button("Delete Save File"))
            {
                NoysSave.Instance.DeleteSaveFile();
            }
        }

        public void UpdateSaveVariable(SaveVariable saveVariable, string defaultValueAsString)
        {
            // Get the target ScriptableObject
            SaveVariableController saveVariableController = (SaveVariableController)target;

            saveVariable.DefaultValue = defaultValueAsString;

            // We also need to update the corresponding SaveVariableBackup
            SaveVariableBackup saveVariableBackup = saveVariableController.GetSaveVariableBackup(saveVariable.GuidAsString);

            if (saveVariableBackup != null)
            {
                saveVariableBackup.DefaultValue = defaultValueAsString;
                Debug.Log($"Updated SaveVariableBackup '{name}' (GUID: {saveVariable.GuidAsString})");
            }

            EditorUtility.SetDirty(saveVariableBackup);
            EditorUtility.SetDirty(NoysSave.Instance.SaveVariableController);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
