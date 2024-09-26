using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System.IO;

namespace Noys.Save
{
    public class SaveVariableWindow : EditorWindow
    {
        private string[] _collectionEnumTypes;
        private int _selectedCollectionEnumTypeIndex = 0;
        private Type[] _types;
        private string[] _typesAsString;
        private int _selectedTypeIndex = 0;
        private string _name;

        // Variable to hold the DefaultValue entered by the user
        private object _defaultValue;
        private Type _previousSelectedType;

        [MenuItem("Noys/NoysSave/SaveVariable/Create New")]
        public static void ShowWindow()
        {
            GetWindow(typeof(SaveVariableWindow));
        }

        private void OnEnable()
        {
            _collectionEnumTypes = GetAllCollectionEnumTypes().ToArray();
            _types = GetAllAvailableTypes().ToArray();
            _typesAsString = _types.Select(t => t.Name).ToArray();
            // Initialize the previous type to the first one
            _previousSelectedType = _types[0];
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Select a Collection");
            _selectedCollectionEnumTypeIndex = EditorGUILayout.Popup(_selectedCollectionEnumTypeIndex,
                _collectionEnumTypes);
            EditorGUILayout.LabelField("Choose a Name"); // TODO Make sure the name doesn't exist yet
            _name = EditorGUILayout.TextField(_name);
            EditorGUILayout.LabelField("Select a Type");
            _selectedTypeIndex = EditorGUILayout.Popup(_selectedTypeIndex, _typesAsString);

            // Display appropriate field for entering DefaultValue based on the selected type
            Type selectedType = _types[_selectedTypeIndex];

            if (selectedType != _previousSelectedType)
            {
                _defaultValue = GetDefaultForType(selectedType);
                _previousSelectedType = selectedType; // Update the previous type
            }

            EditorGUILayout.LabelField("Set Default Value");
            _defaultValue = GetInputFieldForType(selectedType, _defaultValue); // TODO Default Value cannot be null

            // Optionally, a button to create the SaveVariable (not fully implemented here)
            if (GUILayout.Button("Create SaveVariable"))
            {
                CreateAndSaveSaveVariable(_name, _collectionEnumTypes[_selectedCollectionEnumTypeIndex],
                    selectedType, _defaultValue);
            }
        }

        private List<string> GetAllCollectionEnumTypes()
        {
            // Load all CollectionEnumType ScriptableObjects from the Resources folder
            var allScriptableObjects = Resources.LoadAll<CollectionEnumType>("");

            Debug.Log($"Found {allScriptableObjects.Length} CollectionEnumType objects in Resources.");

            List<string> collectionEnumTypes = new();

            foreach (var scriptableObject in allScriptableObjects)
            {
                collectionEnumTypes.Add(scriptableObject.name); // Use 'name' instead of 'Name' for the actual object name
            }

            return collectionEnumTypes;
        }

        private List<Type> GetAllAvailableTypes()
        {
                return new List<Type>
            {
                // Primitive types
                typeof(int), typeof(float), typeof(double), typeof(bool), typeof(string),

                // Compound types
                typeof(List<int>),

                // System types for save-related data
                typeof(DateTime)
            };
        }

        // Method to provide a default value when the type changes
        private object GetDefaultForType(Type type)
        {
            if (type == typeof(int))
                return 0;
            if (type == typeof(float))
                return 0f;
            if (type == typeof(double))
                return 0.0;
            if (type == typeof(bool))
                return false;
            if (type == typeof(string))
                return string.Empty;
            if (type == typeof(List<int>))
                return new List<int>();
            if (type == typeof(DateTime))
                return DateTime.Now;

            return null; // Default to null if no specific match
        }

        // Method to dynamically render the correct input field based on the selected type
        private object GetInputFieldForType(Type type, object currentValue)
        {
            if (type == typeof(int))
            {
                return EditorGUILayout.IntField(currentValue != null ? (int)currentValue : 0);
            }
            else if (type == typeof(float))
            {
                return EditorGUILayout.FloatField(currentValue != null ? (float)currentValue : 0f);
            }
            else if (type == typeof(double))
            {
                return EditorGUILayout.DoubleField(currentValue != null ? (double)currentValue : 0.0);
            }
            else if (type == typeof(string))
            {
                return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
            }
            else if (type == typeof(bool))
            {
                return EditorGUILayout.Toggle(currentValue != null ? (bool)currentValue : false);
            }
            else if (type == typeof(List<int>))
            {
                return DisplayListOfInts(currentValue as List<int>);
            }
            else if (type == typeof(DateTime))
            {
                string dateTimeStr = currentValue != null ? ((DateTime)currentValue).ToString("o") : DateTime.Now.ToString("o");
                string newDateTimeStr = EditorGUILayout.TextField(dateTimeStr);
                return DateTime.TryParse(newDateTimeStr, out DateTime result) ? result : DateTime.Now;
            }

            EditorGUILayout.LabelField($"No input field for type {type}");
            return currentValue;
        }

        private List<int> DisplayListOfInts(List<int> list)
        {
            if (list == null)
            {
                list = new List<int>();
            }

            // Display each element in the list
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = EditorGUILayout.IntField($"Element {i}", list[i]);
            }

            // Buttons to add or remove elements
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Element"))
            {
                list.Add(0); // Add a default int (0)
            }
            if (GUILayout.Button("Remove Element"))
            {
                if (list.Count > 0)
                {
                    list.RemoveAt(list.Count - 1); // Remove the last element
                }
            }
            EditorGUILayout.EndHorizontal();

            return list;
        }

        private void CreateAndSaveSaveVariable(string name, string collection, Type selectedType, object defaultValue)
        {
            ScriptableObject saveVariable = null;

            if (selectedType == typeof(int))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableInt>();
                variable.Value = (int)defaultValue;
                variable.DefaultValue = (int)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(float))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableFloat>();
                variable.Value = (float)defaultValue;
                variable.DefaultValue = (float)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(double))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableDouble>();
                variable.Value = (double)defaultValue;
                variable.DefaultValue = (double)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(bool))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableBool>();
                variable.Value = (bool)defaultValue;
                variable.DefaultValue = (bool)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(string))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableString>();
                variable.Value = (string)defaultValue;
                variable.DefaultValue = (string)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(DateTime))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableDateTime>();
                variable.Value = (DateTime)defaultValue;
                variable.DefaultValue = (DateTime)defaultValue;
                saveVariable = variable;
            }
            else if (selectedType == typeof(List<int>))
            {
                var variable = ScriptableObject.CreateInstance<SaveVariableListInt>();
                variable.Value = (List<int>)defaultValue;
                variable.DefaultValue = (List<int>)defaultValue;
                saveVariable = variable;
            }
            else
            {
                Debug.LogError($"Unsupported type: {selectedType}");
            }


            // Set common properties
            dynamic var = saveVariable;
            var.GenerateGuid();
            var.Collection = collection;
            var.Name = name;
            var.Type = selectedType.ToString();

            // Save the new SaveVariable as a .asset file
            string assetPath = $"Assets/Resources/NoysSave/SaveVariables/{name}.asset";
            string directoryPath = Path.GetDirectoryName(assetPath);

            // Check if the directory exists, if not, create it
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Debug.Log($"Directory created: {directoryPath}");
            }

            AssetDatabase.CreateAsset(saveVariable, assetPath);
            AssetDatabase.SaveAssets();

            // Refresh the AssetDatabase to ensure it shows up in the project window
            AssetDatabase.Refresh();

            Debug.Log($"SaveVariable '{name}' of type {selectedType.Name} created and saved at {assetPath}");
        }
    }
}
