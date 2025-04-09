using Noys.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Noys.Save
{
    public class NoysSave
    {
        // Static instance to hold the singleton
        private static NoysSave _instance;
        private static SaveVariableController _saveVariableController;
        private static NoysSaveSettings _noysSaveSettings;
        private static FileDataHandler _fileDataHandler;

        // Public accessor for the instance
        public static NoysSave Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new NoysSave();
                }
                return _instance;
            }
        }

        public SaveVariableController SaveVariableController => _saveVariableController;

        // Private constructor to prevent external instantiation
        private NoysSave()
        {
            _saveVariableController =
                Resources.Load<SaveVariableController>("NoysSave/SaveVariableController");
            if (_saveVariableController == null)
            {
                _saveVariableController = ScriptableObject.CreateInstance<SaveVariableController>();

                string savePath = "Assets/Resources/NoysSave/SaveVariableController.asset";
                string directoryPath = Path.GetDirectoryName(savePath);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    Debug.Log($"Directory created: {directoryPath}");
                }

                AssetDatabase.CreateAsset(_saveVariableController, savePath);
            }

            _noysSaveSettings = Resources.Load<NoysSaveSettings>("NoysSave/NoysSaveSettings");
            if (_noysSaveSettings == null)
            {
                _noysSaveSettings = ScriptableObject.CreateInstance<NoysSaveSettings>();

                string savePath = "Assets/Resources/NoysSave/NoysSaveSettings.asset";
                string directoryPath = Path.GetDirectoryName(savePath);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    Debug.Log($"Directory created: {directoryPath}");
                }

                AssetDatabase.CreateAsset(_saveVariableController, savePath);
            }

            string selectedSaveFile = "";

            // Initialize if null
            if (_noysSaveSettings.SaveFiles == null)
            {
                _noysSaveSettings.SaveFiles = new List<string>();
            }

            // If empty, add default
            if (_noysSaveSettings.SaveFiles.Count == 0)
            {
                _noysSaveSettings.SaveFiles.Add("default");
            }

            // Set selected file (either existing or first item)
            if (_noysSaveSettings.SelectedSaveFile != null)
            {
                selectedSaveFile = _noysSaveSettings.SelectedSaveFile;
            }
            else
            {
                _noysSaveSettings.SelectedSaveFile = _noysSaveSettings.SaveFiles[0];
                selectedSaveFile = _noysSaveSettings.SelectedSaveFile;
            }

            _fileDataHandler = CreateFileDataHandler(selectedSaveFile);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            _saveVariableController.Initialize();
        }

        private FileDataHandler CreateFileDataHandler(string fileName)
        {
            string fullFileName = fileName + ".ns";
            return new FileDataHandler(Application.persistentDataPath, fullFileName, _noysSaveSettings.UseEncryption);
        }

        public void ChangeSaveFile(string fileName)
        {
            CreateFileDataHandler(fileName);
        }

        public T GetValue<T>(string name)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return default;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return default;
            }

            Type savedType = DataTypeHandler.GetTypeFromEnum(saveVariable.DataType);
            Debug.Log(savedType);
            if (savedType == typeof(T))
            {
                if (String.IsNullOrEmpty(saveVariableUser.Value))
                {
                    Debug.LogWarning($"You are trying to access SaveVariableUser {name}, " +
                        $"but the Value is empty");
                    return default;
                }
                return DataTypeHandler.ConvertStringToType<T>(saveVariableUser.Value);
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name}" +
                    $"is not of type {typeof(T)}.");
            } 
        }

        public List<T> GetValueAsGenericList<T>(string name)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return default;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return default;
            }

            if (String.IsNullOrEmpty(saveVariableUser.Value))
            {
                Debug.LogWarning($"You are trying to access SaveVariableUser {name}, " +
                    $"but the Value is empty");
                return default;
            }

            try
            {
                List<string> strings = DataTypeHandler.ConvertStringToType<List<string>>(saveVariableUser.Value);
                return DataTypeHandler.ConvertJsonStringListToGenericList<T>(strings);
            }
            catch
            {
                throw new InvalidOperationException($"Could not deserialize SaveVariable {saveVariable.Name}" +
                    $"to List of {typeof(T)}.");
            }
        }

        public void SetValue<T>(string name, T value)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return;
            }

            Type savedType = DataTypeHandler.GetTypeFromEnum(saveVariable.DataType);
            if (savedType == typeof(T))
            {
                saveVariableUser.Value = DataTypeHandler.ConvertObjectToString(value, saveVariable.DataType);
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name} " +
                    $"is not of type {typeof(T)}.");
            }
        }

        public void SetValueFromGenericList<T>(string name, List<T> value)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return;
            }

            try
            {
                List<string> listAsStrings = DataTypeHandler.ConvertGenericListToJsonStringList(value);
                saveVariableUser.Value = DataTypeHandler.ConvertObjectToString(listAsStrings, DataTypeHandler.DataType.ListString);
            }
            catch
            {
                throw new InvalidOperationException($"Could not serialize {saveVariable.Name}. Something went wrong.");
            }
        }

        public SaveVariable GetSaveVariable(string name)
        {
            return _saveVariableController.GetSaveVariable(name);
        }

        public List<SaveVariableUser> GetDeserializedData()
        {
            SaveVariableUserContainer container = _fileDataHandler.Deserialize();
            if (container != null)
            {
                return container.SaveVariablesUser;
            }

            return null;
        }

        public void Load()
        {
            SaveVariableUserContainer container = _fileDataHandler.Deserialize();
            if (container != null)
            {
                _saveVariableController.SaveVariablesUser = container.SaveVariablesUser;
                Debug.Log("Data loaded from disk");
            }
        }

        public void Save()
        {
            Save(_saveVariableController.SaveVariablesUser);
            Debug.Log("Data saved to disk");
        }

        public void Save(List<SaveVariableUser> data)
        {
            _fileDataHandler.Serialize(data);
        }

        public async void SaveAsync(List<SaveVariableUser> data)
        {
            await _fileDataHandler.SerializeAsync(data);
        }

        public void ResetSaveFile()
        {
            _fileDataHandler.DeleteFileFromPersistentDataPath();
        }
    }
}
