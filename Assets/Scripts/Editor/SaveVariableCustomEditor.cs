/*using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Noys.Save
{
    [CustomEditor(typeof(SaveVariable))]
    public class SaveVariableCustomEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // Get reference to the SaveVariable instance
            SaveVariable saveVariable = (SaveVariable)target;

            // Display default fields (GUID, Collection, Name, etc.)
            EditorGUI.BeginDisabledGroup(true);
            saveVariable.Guid = EditorGUILayout.TextField("GUID", saveVariable.Guid);
            saveVariable.Collection = EditorGUILayout.TextField("Collection", saveVariable.Collection);
            saveVariable.Name = EditorGUILayout.TextField("Name", saveVariable.Name);

            // Display Type
            EditorGUILayout.LabelField("Type", saveVariable.Type ?? "None");

            // Show DefaultValue based on the actual type stored in DefaultValue
            if (saveVariable.DefaultValue != null)
            {
                DrawDefaultValueField(saveVariable);
            }
            EditorGUI.EndDisabledGroup();
        }

        private void DrawDefaultValueField(SaveVariable saveVariable)
        {
            Type valueType = saveVariable.DefaultValue.GetType();

            // Handle different types for DefaultValue
            if (valueType == typeof(int))
            {
                saveVariable.DefaultValue = EditorGUILayout.IntField("Default Value", (int)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(float))
            {
                saveVariable.DefaultValue = EditorGUILayout.FloatField("Default Value", (float)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(double))
            {
                saveVariable.DefaultValue = EditorGUILayout.DoubleField("Default Value", (double)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(string))
            {
                saveVariable.DefaultValue = EditorGUILayout.TextField("Default Value", (string)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(bool))
            {
                saveVariable.DefaultValue = EditorGUILayout.Toggle("Default Value", (bool)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Vector2))
            {
                saveVariable.DefaultValue = EditorGUILayout.Vector2Field("Default Value", (Vector2)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Vector3))
            {
                saveVariable.DefaultValue = EditorGUILayout.Vector3Field("Default Value", (Vector3)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Vector4))
            {
                saveVariable.DefaultValue = EditorGUILayout.Vector4Field("Default Value", (Vector4)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Color))
            {
                saveVariable.DefaultValue = EditorGUILayout.ColorField("Default Value", (Color)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Rect))
            {
                saveVariable.DefaultValue = EditorGUILayout.RectField("Default Value", (Rect)saveVariable.DefaultValue);
            }
            else if (valueType == typeof(Bounds))
            {
                saveVariable.DefaultValue = EditorGUILayout.BoundsField("Default Value", (Bounds)saveVariable.DefaultValue);
            }
            else
            {
                EditorGUILayout.LabelField("Unsupported type", valueType.Name);
            }
        }
    }
}
*/