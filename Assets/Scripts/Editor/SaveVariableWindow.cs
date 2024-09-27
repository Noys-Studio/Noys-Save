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
        private EnumDataType.DataType _dataType;
        private int _selectedTypeIndex = 0;
        private string _name;
        private string _description;
        private string _defaultValueAsString;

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

            EditorGUILayout.LabelField("Choose a Description");
            _description = EditorGUILayout.TextField(_description);

            EditorGUILayout.LabelField("Select a Type");
            EditorGUI.BeginChangeCheck();
            _dataType = (EnumDataType.DataType)EditorGUILayout.EnumPopup("Type", _dataType);
            if (EditorGUI.EndChangeCheck())
            {
                _defaultValue = GetDefaultValueForDataType(_dataType);
                _defaultValueAsString = _defaultValue.ToString();
            }

            EditorGUILayout.LabelField("Set Default Value");
            EditorGUI.BeginChangeCheck();
            _defaultValue = GetInputFieldForDataType(_dataType, _defaultValue); // TODO Default Value cannot be null
            if (EditorGUI.EndChangeCheck())
            {
                _defaultValueAsString = _defaultValue.ToString();
                
            }

            // Optionally, a button to create the SaveVariable (not fully implemented here)
            if (GUILayout.Button("Create SaveVariable"))
            {
                CreateSaveVariable(_collectionEnumTypes[_selectedCollectionEnumTypeIndex],
                    _name, _description, _dataType, _defaultValueAsString);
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
        private object GetDefaultValueForDataType(EnumDataType.DataType dataType)
        {
            switch (dataType)
            {
                case EnumDataType.DataType.Int:
                    return new int();
                case EnumDataType.DataType.Float:
                    return new float();
                case EnumDataType.DataType.Double:
                    return new double();
                case EnumDataType.DataType.Bool:
                    return new bool();
                case EnumDataType.DataType.String:
                    return string.Empty;
                case EnumDataType.DataType.DateTime:
                    return DateTime.Now;
                case EnumDataType.DataType.ListInt:
                    return new List<int>();  
                case EnumDataType.DataType.Null:
                    return string.Empty;
                default:
                    return null;
            }
        }

        // Method to dynamically render the correct input field based on the selected type
        private object GetInputFieldForDataType(EnumDataType.DataType dataType, object currentValue)
        {
            switch (dataType)
            {
                case EnumDataType.DataType.Int:
                    return EditorGUILayout.IntField(currentValue != null ? (int)currentValue : 0);
                case EnumDataType.DataType.Float:
                    return EditorGUILayout.FloatField(currentValue != null ? (float)currentValue : 0f);
                case EnumDataType.DataType.Double:
                    return EditorGUILayout.DoubleField(currentValue != null ? (double)currentValue : 0.0);
                case EnumDataType.DataType.Bool:
                    return EditorGUILayout.Toggle(currentValue != null ? (bool)currentValue : false);
                case EnumDataType.DataType.String:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                case EnumDataType.DataType.DateTime:
                    string dateTimeStr = currentValue != null ? ((DateTime)currentValue).ToString("o") : DateTime.Now.ToString("o");
                    string newDateTimeStr = EditorGUILayout.TextField(dateTimeStr);
                    return DateTime.TryParse(newDateTimeStr, out DateTime result) ? result : DateTime.Now;
                case EnumDataType.DataType.ListInt:
                    return DisplayListOfInts(currentValue as List<int>);
                case EnumDataType.DataType.Null:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                default:
                    return null;
            }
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

        private void CreateSaveVariable(string collection, string name, string description,
            EnumDataType.DataType dataType, string defaultValue)
        {
            SaveVariableBackup saveVariableBackup = CreateInstance<SaveVariableBackup>();
            saveVariableBackup.GuidAsString = Guid.NewGuid().ToString();
            saveVariableBackup.Collection = collection;
            saveVariableBackup.Name = name;
            saveVariableBackup.Description = description;
            saveVariableBackup.DataType = dataType;
            saveVariableBackup.DefaultValue = defaultValue;

            // Save the new SaveVariable as a .asset file
            string assetPath = $"Assets/SaveVariableBackups/{saveVariableBackup.GuidAsString}.asset";
            string directoryPath = Path.GetDirectoryName(assetPath);

            // Check if the directory exists, if not, create it
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Debug.Log($"Directory created: {directoryPath}");
            }

            AssetDatabase.CreateAsset(saveVariableBackup, assetPath);

            Debug.Log($"SaveVariableBackup '{name}' of type {saveVariableBackup.DataType}" +
                $" created and saved at {assetPath}");

            SaveVariable saveVariable = new()
            {
                GuidAsString = saveVariableBackup.GuidAsString,
                Collection = collection,
                Name = name,
                Description = description,
                DataType = dataType,
                DefaultValue = defaultValue,
            };

            NoysSave.Instance.SaveVariableController.AddSaveVariable(saveVariable);
            EditorUtility.SetDirty(NoysSave.Instance.SaveVariableController);

            AssetDatabase.SaveAssets();
            // Refresh the AssetDatabase to ensure it shows up in the project window
            AssetDatabase.Refresh();
        }
    }
}
