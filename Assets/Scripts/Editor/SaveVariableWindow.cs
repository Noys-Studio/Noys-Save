using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.IO;

namespace Noys.Save
{
    public class SaveVariableWindow : EditorWindow
    {
        private string[] _collectionEnumTypes;
        private int _selectedCollectionEnumTypeIndex = 0;
        private DataTypeHandler.DataType _dataType;
        private string _name;
        private string _description;
        private string _defaultValueAsString;

        // Variable to hold the DefaultValue entered by the user
        private object _defaultValue;

        [MenuItem("Noys/NoysSave/SaveVariable/Create New")]
        public static void ShowWindow()
        {
            GetWindow(typeof(SaveVariableWindow));
        }

        private void OnEnable()
        {
            _collectionEnumTypes = GetAllCollectionEnumTypes().ToArray();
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
            _dataType = (DataTypeHandler.DataType)EditorGUILayout.EnumPopup("Type", _dataType);
            if (EditorGUI.EndChangeCheck())
            {
                _defaultValue = DataTypeHandler.GetDefaultValueForDataType(_dataType);
                _defaultValueAsString = DataTypeHandler.ConvertObjectToString(_defaultValue, _dataType);
            }

            EditorGUILayout.LabelField("Set Default Value");
            EditorGUI.BeginChangeCheck();
            _defaultValue = HelpersEditor.GetInputFieldForDataType(_dataType, _defaultValue);
            if (EditorGUI.EndChangeCheck())
            {
                _defaultValueAsString = DataTypeHandler.ConvertObjectToString(_defaultValue, _dataType);
                
            }

            // Optionally, a button to create the SaveVariable (not fully implemented here)
            if (GUILayout.Button("Create SaveVariable"))
            {
                if (NoysSave.Instance.SaveVariableController.GetSaveVariable(_name) != null)
                {
                    Debug.LogError($"A SaveVariable with name {_name} already exists. Please choose a different name");
                    return;
                }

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

        private void CreateSaveVariable(string collection, string name, string description,
            DataTypeHandler.DataType dataType, string defaultValueAsString)
        {
            SaveVariableBackup saveVariableBackup = CreateInstance<SaveVariableBackup>();
            saveVariableBackup.GuidAsString = Guid.NewGuid().ToString();
            saveVariableBackup.Collection = collection;
            saveVariableBackup.Name = name;
            saveVariableBackup.Description = description;
            saveVariableBackup.DataType = dataType;
            saveVariableBackup.DefaultValue = defaultValueAsString;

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
                DefaultValue = defaultValueAsString,
            };

            NoysSave.Instance.SaveVariableController.AddSaveVariable(saveVariable);
            EditorUtility.SetDirty(NoysSave.Instance.SaveVariableController);

            AssetDatabase.SaveAssets();
            // Refresh the AssetDatabase to ensure it shows up in the project window
            AssetDatabase.Refresh();
        }
    }
}
