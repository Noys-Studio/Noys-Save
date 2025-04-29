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
        private static string _selectedSaveFile;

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

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            _saveVariableController.Initialize();
        }

        public void PrepareSaveFile(string fileName = null)
        {
            _selectedSaveFile = fileName;
            _fileDataHandler = CreateFileDataHandler(_selectedSaveFile);
        }

        private FileDataHandler CreateFileDataHandler(string fileName)
        {
            string fullFileName = fileName + ".ns";
            return new FileDataHandler(Application.persistentDataPath, fullFileName, _noysSaveSettings.UseEncryption);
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

        public string GetPlayerPrefString(string name)
        {
            return PlayerPrefs.GetString(name);
        }

        public float GetPlayerPrefFloat(string name)
        {
            return PlayerPrefs.GetFloat(name);
        }

        public int GetPlayerPrefInt(string name)
        {
            return PlayerPrefs.GetInt(name);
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

        public void SetPlayerPref(string name, float value)
        {
            PlayerPrefs.SetFloat(name, value);
        }

        public void SetPlayerPref(string name, int value)
        {
            PlayerPrefs.SetInt(name, value);
        }

        public void SetPlayerPref(string name, string value)
        {
            PlayerPrefs.SetString(name, value);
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
