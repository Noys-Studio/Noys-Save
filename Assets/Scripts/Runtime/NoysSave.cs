using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
#if UNITY_EDITOR
using UnityEditor;
#endif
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
#if UNITY_EDITOR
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
#endif

            _noysSaveSettings = Resources.Load<NoysSaveSettings>("NoysSave/NoysSaveSettings");

#if UNITY_EDITOR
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

                AssetDatabase.CreateAsset(_noysSaveSettings, savePath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
#endif
        }

        public void InitializeSaveVariablesDictionaries()
        {
            _saveVariableController.InitializeSaveVariablesDictionaries();
        }

        /// <summary>
        /// Resets ALL of the player's values to their defaults, in memory. Use it to start a new game.
        /// To load an existing save, use Load() instead.
        /// Careful: if Save() is called afterwards, the save file is overwritten with these defaults.
        /// </summary>
        public void InitializeSaveVariablesUser()
        {
            _saveVariableController.InitializeSaveVariablesUser();
        }

        public void InitializeSaveVariablesUserDictionary()
        {
            _saveVariableController.InitializeSaveVariablesUserDictionary();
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
            if (savedType == typeof(T))
            {
                if (String.IsNullOrEmpty(saveVariableUser.Value))
                {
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

        public string GetPlayerPrefString(string key, string defaultValue = "")
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }

        public float GetPlayerPrefFloat(string key, float defaultValue = 0)
        {
            return PlayerPrefs.GetFloat(key, defaultValue);
        }

        public int GetPlayerPrefInt(string key, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        public bool GetPlayerPrefBool(string key, bool defaultValue = false)
        {
            return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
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

        public void SetPlayerPref(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
        }

        public void SetPlayerPref(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
        }

        public void SetPlayerPref(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
        }

        public void SetPlayerPref(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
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
            _saveVariableController.InitializeSaveVariablesDictionaries();
            return _saveVariableController.GetSaveVariable(name);
        }

        public List<SaveVariableUser> GetDeserializedData()
        {
            if (_fileDataHandler != null)
            {
                SaveVariableUserContainer container = _fileDataHandler.Deserialize();
                if (container != null)
                {
                    return container.SaveVariablesUser;
                }
            }
            else
            {
                Debug.LogWarning("File Handler is not loaded. Delete save file manually.");
            }

                return null;
        }

        /// <summary>
        /// Loads the selected save file and merges it with the current variable definitions.
        /// Variables missing from the file get their default value. If there is no file,
        /// every variable gets its default value. Call PrepareSaveFile first.
        /// </summary>
        public void Load()
        {
            _saveVariableController.InitializeSaveVariablesDictionaries();

            List<SaveVariableUser> loaded = null;
            if (_fileDataHandler != null)
            {
                loaded = _fileDataHandler.Deserialize()?.SaveVariablesUser;
            }
            else
            {
                Debug.LogWarning("No save file selected. Call PrepareSaveFile before Load. Using default values.");
            }

            _saveVariableController.MergeLoadedValues(loaded);
            Debug.Log(loaded != null ? "Data loaded from disk" : "No save data loaded. Using default values.");
        }

        public void Save()
        {
            Save(_saveVariableController.SaveVariablesUser);
        }

        public void Save(List<SaveVariableUser> data)
        {
            if (_fileDataHandler == null) return;

            if (_fileDataHandler.Serialize(data))
            {
                Debug.Log("Data saved to disk");
            }
        }

        public async Task SaveAsync()
        {
            await SaveAsync(_saveVariableController.SaveVariablesUser);
        }

        public async Task SaveAsync(List<SaveVariableUser> data)
        {
            if (_fileDataHandler == null) return;

            if (await _fileDataHandler.SerializeAsync(data))
            {
                Debug.Log("Data saved to disk");
            }
        }

        public void DeleteSaveFile()
        {
            _fileDataHandler.DeleteFileFromPersistentDataPath();
        }
    }
}
